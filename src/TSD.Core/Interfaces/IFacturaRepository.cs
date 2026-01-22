using TSD.Core.Entities;

namespace TSD.Core.Interfaces;

/// <summary>
/// Repository Pattern - Componente encargado de la interacción
/// del datasource para obtener y reconstruir los datos de las facturas.
/// </summary>
public interface IFacturaRepository
{
    /// <summary>
    /// Obtiene todas las facturas.
    /// </summary>
    Task<IEnumerable<Factura>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una factura por su ID.
    /// </summary>
    Task<Factura?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todas las facturas de una persona específica.
    /// </summary>
    Task<IEnumerable<Factura>> FindByPersonaIdAsync(int personaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene facturas en un rango de fechas.
    /// </summary>
    Task<IEnumerable<Factura>> FindByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Agrega una nueva factura.
    /// </summary>
    Task<Factura> AddAsync(Factura factura, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza una factura existente.
    /// </summary>
    Task<Factura> UpdateAsync(Factura factura, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una factura por su ID.
    /// </summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina todas las facturas de una persona.
    /// </summary>
    Task<int> DeleteByPersonaIdAsync(int personaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si existe una factura con el ID especificado.
    /// </summary>
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el total de facturas de una persona.
    /// </summary>
    Task<decimal> GetTotalByPersonaIdAsync(int personaId, CancellationToken cancellationToken = default);
}
