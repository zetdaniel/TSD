using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Facturas.Commands;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Facturas.Handlers;

/// <summary>
/// Handler para el comando de actualización de factura.
/// </summary>
public class UpdateFacturaHandler : IRequestHandler<UpdateFacturaCommand, ApiResponse<FacturaDto>>
{
    private readonly IFacturaRepository _facturaRepository;
    private readonly IPersonaRepository _personaRepository;
    private readonly ILogger<UpdateFacturaHandler> _logger;

    public UpdateFacturaHandler(
        IFacturaRepository facturaRepository,
        IPersonaRepository personaRepository,
        ILogger<UpdateFacturaHandler> logger)
    {
        _facturaRepository = facturaRepository;
        _personaRepository = personaRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<FacturaDto>> Handle(
        UpdateFacturaCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Actualizando factura con ID: {Id}",
                request.Id);

            var factura = await _facturaRepository.GetByIdAsync(request.Id);
            if (factura == null)
            {
                _logger.LogWarning("Factura no encontrada con ID: {Id}", request.Id);
                return ApiResponse<FacturaDto>.Fail("Factura no encontrada");
            }

            // Verificar que la nueva persona existe si cambió
            if (factura.PersonaId != request.PersonaId)
            {
                var persona = await _personaRepository.GetByIdAsync(request.PersonaId);
                if (persona == null)
                {
                    _logger.LogWarning(
                        "Persona no encontrada con ID: {PersonaId}",
                        request.PersonaId);

                    return ApiResponse<FacturaDto>.Fail(
                        $"La persona con ID {request.PersonaId} no existe");
                }
            }

            factura.Fecha = request.Fecha;
            factura.Monto = request.Monto;
            factura.PersonaId = request.PersonaId;

            var updated = await _facturaRepository.UpdateAsync(factura);

            // Obtener el nombre de la persona para el DTO
            var personaActual = await _personaRepository.GetByIdAsync(updated.PersonaId);

            _logger.LogInformation(
                "Factura actualizada exitosamente con ID: {Id}",
                updated.Id);

            var dto = new FacturaDto
            {
                Id = updated.Id,
                Fecha = updated.Fecha,
                Monto = updated.Monto,
                PersonaId = updated.PersonaId,
                PersonaNombreCompleto = personaActual?.NombreCompleto ?? "Desconocido"
            };

            return ApiResponse<FacturaDto>.Ok(dto, "Factura actualizada exitosamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar factura con ID: {Id}", request.Id);
            return ApiResponse<FacturaDto>.Fail($"Error al actualizar factura: {ex.Message}");
        }
    }
}
