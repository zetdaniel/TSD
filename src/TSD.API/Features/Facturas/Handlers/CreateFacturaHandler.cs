using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Facturas.Commands;
using TSD.Core.Entities;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Facturas.Handlers;

/// <summary>
/// Handler para el comando de creación de factura.
/// </summary>
public class CreateFacturaHandler : IRequestHandler<CreateFacturaCommand, ApiResponse<FacturaDto>>
{
    private readonly IFacturaRepository _facturaRepository;
    private readonly IPersonaRepository _personaRepository;
    private readonly ILogger<CreateFacturaHandler> _logger;

    public CreateFacturaHandler(
        IFacturaRepository facturaRepository,
        IPersonaRepository personaRepository,
        ILogger<CreateFacturaHandler> logger)
    {
        _facturaRepository = facturaRepository;
        _personaRepository = personaRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<FacturaDto>> Handle(
        CreateFacturaCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Creando nueva factura para persona ID: {PersonaId}",
                request.PersonaId);

            // Verificar que la persona existe
            var persona = await _personaRepository.GetByIdAsync(request.PersonaId, cancellationToken);
            if (persona == null)
            {
                _logger.LogWarning(
                    "Persona no encontrada con ID: {PersonaId}",
                    request.PersonaId);

                return ApiResponse<FacturaDto>.Fail(
                    $"La persona con ID {request.PersonaId} no existe");
            }

            var factura = new Factura
            {
                Fecha = request.Fecha,
                Monto = request.Monto,
                PersonaId = request.PersonaId
            };

            var created = await _facturaRepository.AddAsync(factura, cancellationToken);

            _logger.LogInformation(
                "Factura creada exitosamente con ID: {Id}",
                created.Id);

            var dto = new FacturaDto
            {
                Id = created.Id,
                Fecha = created.Fecha,
                Monto = created.Monto,
                PersonaId = created.PersonaId,
                PersonaNombreCompleto = persona.NombreCompleto
            };

            return ApiResponse<FacturaDto>.Ok(dto, "Factura creada exitosamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear factura");
            return ApiResponse<FacturaDto>.Fail($"Error al crear factura: {ex.Message}");
        }
    }
}
