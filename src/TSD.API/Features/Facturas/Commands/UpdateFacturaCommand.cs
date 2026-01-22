using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Facturas.Commands;

/// <summary>
/// Command para actualizar una factura existente.
/// </summary>
public record UpdateFacturaCommand(
    int Id,
    DateTime Fecha,
    decimal Monto,
    int PersonaId
) : IRequest<ApiResponse<FacturaDto>>;
