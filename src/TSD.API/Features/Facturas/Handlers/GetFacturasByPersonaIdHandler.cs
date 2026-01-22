using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Facturas.Queries;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Facturas.Handlers;

/// <summary>
/// Handler para la query de obtener facturas por ID de persona.
/// </summary>
public class GetFacturasByPersonaIdHandler : IRequestHandler<GetFacturasByPersonaIdQuery, ApiResponse<IEnumerable<FacturaDto>>>
{
    private readonly IFacturaRepository _facturaRepository;
    private readonly IPersonaRepository _personaRepository;
    private readonly ILogger<GetFacturasByPersonaIdHandler> _logger;

    public GetFacturasByPersonaIdHandler(
        IFacturaRepository facturaRepository,
        IPersonaRepository personaRepository,
        ILogger<GetFacturasByPersonaIdHandler> logger)
    {
        _facturaRepository = facturaRepository;
        _personaRepository = personaRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<IEnumerable<FacturaDto>>> Handle(
        GetFacturasByPersonaIdQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Buscando facturas para persona ID: {PersonaId}",
                request.PersonaId);

            // Verificar que la persona existe
            var persona = await _personaRepository.GetByIdAsync(request.PersonaId, cancellationToken);
            if (persona == null)
            {
                _logger.LogWarning(
                    "Persona no encontrada con ID: {PersonaId}",
                    request.PersonaId);

                return ApiResponse<IEnumerable<FacturaDto>>.Fail(
                    $"La persona con ID {request.PersonaId} no existe");
            }

            var facturas = await _facturaRepository.FindByPersonaIdAsync(request.PersonaId, cancellationToken);

            var dtos = facturas.Select(f => new FacturaDto
            {
                Id = f.Id,
                Fecha = f.Fecha,
                Monto = f.Monto,
                PersonaId = f.PersonaId,
                PersonaNombreCompleto = persona.NombreCompleto
            });

            _logger.LogInformation(
                "Se encontraron {Count} facturas para persona ID: {PersonaId}",
                facturas.Count(),
                request.PersonaId);

            return ApiResponse<IEnumerable<FacturaDto>>.Ok(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error al buscar facturas para persona ID: {PersonaId}",
                request.PersonaId);

            return ApiResponse<IEnumerable<FacturaDto>>.Fail(
                $"Error al buscar facturas: {ex.Message}");
        }
    }
}
