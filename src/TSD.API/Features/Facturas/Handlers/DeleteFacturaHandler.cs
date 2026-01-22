using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Facturas.Commands;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Facturas.Handlers;

/// <summary>
/// Handler para el comando de eliminación de factura.
/// </summary>
public class DeleteFacturaHandler : IRequestHandler<DeleteFacturaCommand, ApiResponse<bool>>
{
    private readonly IFacturaRepository _repository;
    private readonly ILogger<DeleteFacturaHandler> _logger;

    public DeleteFacturaHandler(
        IFacturaRepository repository,
        ILogger<DeleteFacturaHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ApiResponse<bool>> Handle(
        DeleteFacturaCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Eliminando factura con ID: {Id}",
                request.Id);

            var result = await _repository.DeleteAsync(request.Id);

            if (result)
            {
                _logger.LogInformation(
                    "Factura eliminada exitosamente. ID: {Id}",
                    request.Id);

                return ApiResponse<bool>.Ok(true, "Factura eliminada exitosamente");
            }
            else
            {
                _logger.LogWarning("Factura no encontrada con ID: {Id}", request.Id);
                return ApiResponse<bool>.Fail("Factura no encontrada");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar factura con ID: {Id}", request.Id);
            return ApiResponse<bool>.Fail($"Error al eliminar factura: {ex.Message}");
        }
    }
}
