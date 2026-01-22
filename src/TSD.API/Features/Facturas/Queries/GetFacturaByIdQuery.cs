using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Facturas.Queries;

/// <summary>
/// Query para obtener una factura por su ID.
/// </summary>
public record GetFacturaByIdQuery(int Id) : IRequest<ApiResponse<FacturaDto>>;
