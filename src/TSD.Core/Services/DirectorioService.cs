using Microsoft.Extensions.Logging;
using TSD.Core.Entities;
using TSD.Core.Interfaces;

namespace TSD.Core.Services;

/// <summary>
/// Servicio de negocio para gestionar la información de personas.
/// El borrado de una persona elimina todos sus datos incluyendo su facturación.
/// </summary>
public class DirectorioService : IDirectorioService
{
    private readonly IPersonaRepository _personaRepository;
    private readonly IFacturaRepository _facturaRepository;
    private readonly ILogger<DirectorioService> _logger;

    public DirectorioService(
        IPersonaRepository personaRepository,
        IFacturaRepository facturaRepository,
        ILogger<DirectorioService> logger)
    {
        _personaRepository = personaRepository ?? throw new ArgumentNullException(nameof(personaRepository));
        _facturaRepository = facturaRepository ?? throw new ArgumentNullException(nameof(facturaRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Persona?> FindPersonaByIdentificationAsync(string identification, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Buscando persona con identificación: {Identification}", identification);
        var persona = await _personaRepository.FindByIdentificationAsync(identification, cancellationToken);
        
        if (persona == null)
            _logger.LogWarning("No se encontró persona con identificación: {Identification}", identification);
        else
            _logger.LogInformation("Persona encontrada: {NombreCompleto}", persona.NombreCompleto);

        return persona;
    }

    public async Task<IEnumerable<Persona>> FindAllPersonasAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Obteniendo todas las personas");
        var personas = await _personaRepository.GetAllAsync(cancellationToken);
        _logger.LogInformation("Se encontraron {Count} personas", personas.Count());
        return personas;
    }

    public async Task<Persona?> GetPersonaByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Buscando persona con ID: {Id}", id);
        return await _personaRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeletePersonaByIdentificationAsync(string identification, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Eliminando persona con identificación: {Identification}", identification);
        
        var persona = await _personaRepository.FindByIdentificationAsync(identification, cancellationToken);
        if (persona == null)
        {
            _logger.LogWarning("No se encontró persona para eliminar con identificación: {Identification}", identification);
            return false;
        }

        return await DeletePersonaByIdAsync(persona.Id, cancellationToken);
    }

    public async Task<bool> DeletePersonaByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Eliminando persona con ID: {Id} y todas sus facturas", id);

        var persona = await _personaRepository.GetByIdAsync(id, cancellationToken);
        if (persona == null)
        {
            _logger.LogWarning("No se encontró persona para eliminar con ID: {Id}", id);
            return false;
        }

        // Eliminar primero las facturas (aunque EF Core lo hace en cascada, lo hacemos explícito para logging)
        var facturasEliminadas = await _facturaRepository.DeleteByPersonaIdAsync(id, cancellationToken);
        _logger.LogInformation("Se eliminaron {Count} facturas de la persona {NombreCompleto}", facturasEliminadas, persona.NombreCompleto);

        // Eliminar la persona
        var result = await _personaRepository.DeleteAsync(id, cancellationToken);
        
        if (result)
            _logger.LogInformation("Persona eliminada exitosamente: {NombreCompleto}", persona.NombreCompleto);
        else
            _logger.LogError("Error al eliminar persona: {NombreCompleto}", persona.NombreCompleto);

        return result;
    }

    public async Task<Persona> StorePersonaAsync(Persona persona, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Almacenando nueva persona: {NombreCompleto}", persona.NombreCompleto);

        var (isValid, errors) = await ValidatePersonaAsync(persona, cancellationToken);
        if (!isValid)
        {
            var errorMessage = string.Join("; ", errors);
            _logger.LogError("Validación fallida al almacenar persona: {Errors}", errorMessage);
            throw new InvalidOperationException($"Validación fallida: {errorMessage}");
        }

        var result = await _personaRepository.AddAsync(persona, cancellationToken);
        _logger.LogInformation("Persona almacenada exitosamente con ID: {Id}", result.Id);
        return result;
    }

    public async Task<Persona> UpdatePersonaAsync(Persona persona, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Actualizando persona con ID: {Id}", persona.Id);

        var (isValid, errors) = await ValidatePersonaAsync(persona, cancellationToken);
        if (!isValid)
        {
            var errorMessage = string.Join("; ", errors);
            _logger.LogError("Validación fallida al actualizar persona: {Errors}", errorMessage);
            throw new InvalidOperationException($"Validación fallida: {errorMessage}");
        }

        var result = await _personaRepository.UpdateAsync(persona, cancellationToken);
        _logger.LogInformation("Persona actualizada exitosamente: {NombreCompleto}", result.NombreCompleto);
        return result;
    }

    public async Task<(bool IsValid, IEnumerable<string> Errors)> ValidatePersonaAsync(Persona persona, CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();

        // Validar campos obligatorios
        if (string.IsNullOrWhiteSpace(persona.Nombre))
            errors.Add("El nombre es obligatorio");
        else if (persona.Nombre.Length < 2 || persona.Nombre.Length > 100)
            errors.Add("El nombre debe tener entre 2 y 100 caracteres");

        if (string.IsNullOrWhiteSpace(persona.ApellidoPaterno))
            errors.Add("El apellido paterno es obligatorio");
        else if (persona.ApellidoPaterno.Length < 2 || persona.ApellidoPaterno.Length > 100)
            errors.Add("El apellido paterno debe tener entre 2 y 100 caracteres");

        if (string.IsNullOrWhiteSpace(persona.Identificacion))
            errors.Add("La identificación es obligatoria");
        else if (persona.Identificacion.Length > 50)
            errors.Add("La identificación debe tener máximo 50 caracteres");

        // Validar apellido materno si se proporciona
        if (!string.IsNullOrWhiteSpace(persona.ApellidoMaterno) && persona.ApellidoMaterno.Length > 100)
            errors.Add("El apellido materno debe tener máximo 100 caracteres");

        // Validar identificación única (solo para nuevas personas o si cambió la identificación)
        if (!string.IsNullOrWhiteSpace(persona.Identificacion))
        {
            var existingPersona = await _personaRepository.FindByIdentificationAsync(persona.Identificacion, cancellationToken);
            if (existingPersona != null && existingPersona.Id != persona.Id)
            {
                errors.Add($"Ya existe una persona con la identificación: {persona.Identificacion}");
            }
        }

        return (errors.Count == 0, errors);
    }
}
