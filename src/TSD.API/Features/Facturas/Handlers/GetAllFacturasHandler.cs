using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Facturas.Queries;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Facturas.Handlers;

/// <summary>
/// Handler para la query de obtener todas las facturas.
/// </summary>
public class GetAllFacturasHandler : IRequestHandler<GetAllFacturasQuery, ApiResponse<IEnumerable<FacturaDto>>>
{
    private readonly IFacturaRepository _facturaRepository;
    private readonly IPersonaRepository _personaRepository;
    private readonly ILogger<GetAllFacturasHandler> _logger;

    public GetAllFacturasHandler(
        IFacturaRepository facturaRepository,
        IPersonaRepository personaRepository,
        ILogger<GetAllFacturasHandler> logger)
    {
        _facturaRepository = facturaRepository;
        _personaRepository = personaRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<IEnumerable<FacturaDto>>> Handle(
        GetAllFacturasQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Obteniendo todas las facturas");

            var facturas = await _facturaRepository.GetAllAsync();
            var personas = await _personaRepository.GetAllAsync();
            var personasDict = personas.ToDictionary(p => p.Id);

            var dtos = facturas.Select(f => new FacturaDto
            {
                Id = f.Id,
                Fecha = f.Fecha,
                Monto = f.Monto,
                PersonaId = f.PersonaId,
                PersonaNombreCompleto = personasDict.TryGetValue(f.PersonaId, out var persona)
                    ? persona.NombreCompleto
                    : "Desconocido"
            });

            _logger.LogInformation("Se encontraron {Count} facturas", facturas.Count());

            return ApiResponse<IEnumerable<FacturaDto>>.Ok(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener facturas");
            return ApiResponse<IEnumerable<FacturaDto>>.Fail($"Error al obtener facturas: {ex.Message}");
        }
    }
}
