using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Facturas.Queries;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Facturas.Handlers;

/// <summary>
/// Handler para la query de obtener factura por ID.
/// </summary>
public class GetFacturaByIdHandler : IRequestHandler<GetFacturaByIdQuery, ApiResponse<FacturaDto>>
{
    private readonly IFacturaRepository _facturaRepository;
    private readonly IPersonaRepository _personaRepository;
    private readonly ILogger<GetFacturaByIdHandler> _logger;

    public GetFacturaByIdHandler(
        IFacturaRepository facturaRepository,
        IPersonaRepository personaRepository,
        ILogger<GetFacturaByIdHandler> logger)
    {
        _facturaRepository = facturaRepository;
        _personaRepository = personaRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<FacturaDto>> Handle(
        GetFacturaByIdQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Buscando factura con ID: {Id}", request.Id);

            var factura = await _facturaRepository.GetByIdAsync(request.Id);

            if (factura == null)
            {
                _logger.LogWarning("Factura no encontrada con ID: {Id}", request.Id);
                return ApiResponse<FacturaDto>.Fail("Factura no encontrada");
            }

            var persona = await _personaRepository.GetByIdAsync(factura.PersonaId);

            var dto = new FacturaDto
            {
                Id = factura.Id,
                Fecha = factura.Fecha,
                Monto = factura.Monto,
                PersonaId = factura.PersonaId,
                PersonaNombreCompleto = persona?.NombreCompleto ?? "Desconocido"
            };

            return ApiResponse<FacturaDto>.Ok(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar factura con ID: {Id}", request.Id);
            return ApiResponse<FacturaDto>.Fail($"Error al buscar factura: {ex.Message}");
        }
    }
}
