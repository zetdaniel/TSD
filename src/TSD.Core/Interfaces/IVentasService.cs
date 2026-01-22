using TSD.Core.Entities;

namespace TSD.Core.Interfaces;

/// <summary>
/// Servicio de negocio con el objetivo de gestionar la información de facturación
/// (almacenar, buscar).
/// </summary>
public interface IVentasService
{
    /// <summary>
    /// Busca todas las facturas de una persona.
    /// </summary>
    Task<IEnumerable<Factura>> FindFacturasByPersonaAsync(int personaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todas las facturas registradas.
    /// </summary>
    Task<IEnumerable<Factura>> FindAllFacturasAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una factura por su ID.
    /// </summary>
    Task<Factura?> GetFacturaByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Almacena una nueva factura.
    /// </summary>
    Task<Factura> StoreFacturaAsync(Factura factura, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza una factura existente.
    /// </summary>
    Task<Factura> UpdateFacturaAsync(Factura factura, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el monto total de facturas de una persona.
    /// </summary>
    Task<decimal> GetTotalFacturacionByPersonaAsync(int personaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca facturas en un rango de fechas.
    /// </summary>
    Task<IEnumerable<Factura>> FindFacturasByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
