using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Facturas.Queries;

/// <summary>
/// Query para obtener todas las facturas.
/// </summary>
public record GetAllFacturasQuery : IRequest<ApiResponse<IEnumerable<FacturaDto>>>;
