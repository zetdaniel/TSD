using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Facturas.Commands;

/// <summary>
/// Command para crear una nueva factura.
/// </summary>
public record CreateFacturaCommand(
    DateTime Fecha,
    decimal Monto,
    int PersonaId
) : IRequest<ApiResponse<FacturaDto>>;
