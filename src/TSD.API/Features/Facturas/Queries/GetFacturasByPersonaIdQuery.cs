using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Facturas.Queries;

/// <summary>
/// Query para obtener todas las facturas de una persona específica.
/// </summary>
public record GetFacturasByPersonaIdQuery(int PersonaId) : IRequest<ApiResponse<IEnumerable<FacturaDto>>>;
