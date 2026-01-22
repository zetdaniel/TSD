using Microsoft.Extensions.Logging;
using TSD.Core.Entities;
using TSD.Core.Interfaces;

namespace TSD.Core.Services;

/// <summary>
/// Servicio de negocio para gestionar la información de facturación.
/// </summary>
public class VentasService : IVentasService
{
    private readonly IFacturaRepository _facturaRepository;
    private readonly IPersonaRepository _personaRepository;
    private readonly ILogger<VentasService> _logger;

    public VentasService(
        IFacturaRepository facturaRepository,
        IPersonaRepository personaRepository,
        ILogger<VentasService> logger)
    {
        _facturaRepository = facturaRepository ?? throw new ArgumentNullException(nameof(facturaRepository));
        _personaRepository = personaRepository ?? throw new ArgumentNullException(nameof(personaRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<Factura>> FindFacturasByPersonaAsync(int personaId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Buscando facturas de persona con ID: {PersonaId}", personaId);
        var facturas = await _facturaRepository.FindByPersonaIdAsync(personaId, cancellationToken);
        _logger.LogInformation("Se encontraron {Count} facturas para persona {PersonaId}", facturas.Count(), personaId);
        return facturas;
    }

    public async Task<IEnumerable<Factura>> FindAllFacturasAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Obteniendo todas las facturas");
        var facturas = await _facturaRepository.GetAllAsync(cancellationToken);
        _logger.LogInformation("Se encontraron {Count} facturas en total", facturas.Count());
        return facturas;
    }

    public async Task<Factura?> GetFacturaByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Buscando factura con ID: {Id}", id);
        return await _facturaRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<Factura> StoreFacturaAsync(Factura factura, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Almacenando nueva factura para persona ID: {PersonaId}, Monto: {Monto}", 
            factura.PersonaId, factura.Monto);

        // Validar que existe la persona
        var personaExists = await _personaRepository.ExistsAsync(factura.PersonaId, cancellationToken);
        if (!personaExists)
        {
            var errorMessage = $"No existe persona con ID: {factura.PersonaId}";
            _logger.LogError(errorMessage);
            throw new InvalidOperationException(errorMessage);
        }

        // Validar monto
        if (factura.Monto <= 0)
        {
            var errorMessage = "El monto de la factura debe ser mayor a 0";
            _logger.LogError(errorMessage);
            throw new InvalidOperationException(errorMessage);
        }

        var result = await _facturaRepository.AddAsync(factura, cancellationToken);
        _logger.LogInformation("Factura almacenada exitosamente con ID: {Id}", result.Id);
        return result;
    }

    public async Task<Factura> UpdateFacturaAsync(Factura factura, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Actualizando factura con ID: {Id}", factura.Id);

        // Validar que existe la factura
        var existingFactura = await _facturaRepository.GetByIdAsync(factura.Id, cancellationToken);
        if (existingFactura == null)
        {
            var errorMessage = $"No existe factura con ID: {factura.Id}";
            _logger.LogError(errorMessage);
            throw new InvalidOperationException(errorMessage);
        }

        // Validar monto
        if (factura.Monto <= 0)
        {
            var errorMessage = "El monto de la factura debe ser mayor a 0";
            _logger.LogError(errorMessage);
            throw new InvalidOperationException(errorMessage);
        }

        var result = await _facturaRepository.UpdateAsync(factura, cancellationToken);
        _logger.LogInformation("Factura actualizada exitosamente");
        return result;
    }

    public async Task<decimal> GetTotalFacturacionByPersonaAsync(int personaId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Calculando total de facturación para persona ID: {PersonaId}", personaId);
        var total = await _facturaRepository.GetTotalByPersonaIdAsync(personaId, cancellationToken);
        _logger.LogInformation("Total de facturación para persona {PersonaId}: {Total}", personaId, total);
        return total;
    }

    public async Task<IEnumerable<Factura>> FindFacturasByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Buscando facturas entre {StartDate} y {EndDate}", startDate, endDate);
        var facturas = await _facturaRepository.FindByDateRangeAsync(startDate, endDate, cancellationToken);
        _logger.LogInformation("Se encontraron {Count} facturas en el rango de fechas", facturas.Count());
        return facturas;
    }
}
