using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Facturas.Commands;

/// <summary>
/// Command para eliminar una factura.
/// </summary>
public record DeleteFacturaCommand(int Id) : IRequest<ApiResponse<bool>>;
