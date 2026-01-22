using TSD.Core.Entities;

namespace TSD.Core.Interfaces;

/// <summary>
/// Servicio de negocio con el objetivo de gestionar la información de personas
/// (almacenar, buscar, borrar). El borrado de una persona elimina todos sus datos
/// incluyendo su facturación.
/// </summary>
public interface IDirectorioService
{
    /// <summary>
    /// Busca una persona por su identificación.
    /// </summary>
    Task<Persona?> FindPersonaByIdentificationAsync(string identification, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todas las personas registradas.
    /// </summary>
    Task<IEnumerable<Persona>> FindAllPersonasAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una persona por su ID.
    /// </summary>
    Task<Persona?> GetPersonaByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una persona por su identificación.
    /// Esto también elimina todas sus facturas (borrado en cascada).
    /// </summary>
    Task<bool> DeletePersonaByIdentificationAsync(string identification, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una persona por su ID.
    /// Esto también elimina todas sus facturas (borrado en cascada).
    /// </summary>
    Task<bool> DeletePersonaByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Almacena una nueva persona.
    /// </summary>
    Task<Persona> StorePersonaAsync(Persona persona, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza una persona existente.
    /// </summary>
    Task<Persona> UpdatePersonaAsync(Persona persona, CancellationToken cancellationToken = default);

    /// <summary>
    /// Valida que los datos de una persona sean correctos.
    /// </summary>
    Task<(bool IsValid, IEnumerable<string> Errors)> ValidatePersonaAsync(Persona persona, CancellationToken cancellationToken = default);
}
