using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Personas.Commands;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Personas.Handlers;

/// <summary>
/// Handler para el comando de actualización de persona.
/// </summary>
public class UpdatePersonaHandler : IRequestHandler<UpdatePersonaCommand, ApiResponse<PersonaDto>>
{
    private readonly IPersonaRepository _repository;
    private readonly ILogger<UpdatePersonaHandler> _logger;

    public UpdatePersonaHandler(
        IPersonaRepository repository,
        ILogger<UpdatePersonaHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ApiResponse<PersonaDto>> Handle(
        UpdatePersonaCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Actualizando persona con ID: {Id}",
                request.Id);

            var persona = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (persona == null)
            {
                _logger.LogWarning("Persona no encontrada con ID: {Id}", request.Id);
                return ApiResponse<PersonaDto>.Fail("Persona no encontrada");
            }

            // Verificar si la nueva identificación ya existe en otra persona
            if (persona.Identificacion != request.Identificacion)
            {
                var existente = await _repository.FindByIdentificationAsync(request.Identificacion, cancellationToken);
                if (existente != null && existente.Id != request.Id)
                {
                    _logger.LogWarning(
                        "Ya existe otra persona con identificación: {Identificacion}",
                        request.Identificacion);

                    return ApiResponse<PersonaDto>.Fail(
                        $"Ya existe otra persona con la identificación '{request.Identificacion}'");
                }
            }

            persona.Nombre = request.Nombre;
            persona.ApellidoPaterno = request.ApellidoPaterno;
            persona.ApellidoMaterno = request.ApellidoMaterno;
            persona.Identificacion = request.Identificacion;

            var updated = await _repository.UpdateAsync(persona, cancellationToken);

            _logger.LogInformation(
                "Persona actualizada exitosamente con ID: {Id}",
                updated.Id);

            var dto = new PersonaDto
            {
                Id = updated.Id,
                Nombre = updated.Nombre,
                ApellidoPaterno = updated.ApellidoPaterno,
                ApellidoMaterno = updated.ApellidoMaterno,
                Identificacion = updated.Identificacion,
                NombreCompleto = updated.NombreCompleto
            };

            return ApiResponse<PersonaDto>.Ok(dto, "Persona actualizada exitosamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar persona con ID: {Id}", request.Id);
            return ApiResponse<PersonaDto>.Fail($"Error al actualizar persona: {ex.Message}");
        }
    }
}
