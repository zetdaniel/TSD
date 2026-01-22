using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Personas.Commands;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Personas.Handlers;

/// <summary>
/// Handler para el comando de eliminación de persona.
/// Implementa eliminación en cascada de las facturas asociadas.
/// </summary>
public class DeletePersonaHandler : IRequestHandler<DeletePersonaCommand, ApiResponse<bool>>
{
    private readonly IDirectorioService _directorioService;
    private readonly ILogger<DeletePersonaHandler> _logger;

    public DeletePersonaHandler(
        IDirectorioService directorioService,
        ILogger<DeletePersonaHandler> logger)
    {
        _directorioService = directorioService;
        _logger = logger;
    }

    public async Task<ApiResponse<bool>> Handle(
        DeletePersonaCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Eliminando persona con ID: {Id} (incluyendo facturas en cascada)",
                request.Id);

            // Usar el servicio de directorio que maneja la eliminación en cascada
            var result = await _directorioService.DeletePersonaByIdAsync(request.Id, cancellationToken);

            if (result)
            {
                _logger.LogInformation(
                    "Persona y facturas asociadas eliminadas exitosamente. ID: {Id}",
                    request.Id);

                return ApiResponse<bool>.Ok(true, "Persona y facturas asociadas eliminadas exitosamente");
            }
            else
            {
                _logger.LogWarning("Persona no encontrada con ID: {Id}", request.Id);
                return ApiResponse<bool>.Fail("Persona no encontrada");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar persona con ID: {Id}", request.Id);
            return ApiResponse<bool>.Fail($"Error al eliminar persona: {ex.Message}");
        }
    }
}
