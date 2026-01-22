using Microsoft.EntityFrameworkCore;
using TSD.Core.Data;
using TSD.Core.Entities;
using TSD.Core.Interfaces;

namespace TSD.Core.Repositories;

/// <summary>
/// Implementación del repositorio de facturas usando Entity Framework Core.
/// Componente encargado de la interacción del datasource para obtener
/// y reconstruir los datos de las facturas.
/// </summary>
public class FacturaRepository : IFacturaRepository
{
    private readonly TsdDbContext _context;

    public FacturaRepository(TsdDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IEnumerable<Factura>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Facturas
            .AsNoTracking()
            .Include(f => f.Persona)
            .OrderByDescending(f => f.Fecha)
            .ToListAsync(cancellationToken);
    }

    public async Task<Factura?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Facturas
            .Include(f => f.Persona)
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Factura>> FindByPersonaIdAsync(int personaId, CancellationToken cancellationToken = default)
    {
        return await _context.Facturas
            .AsNoTracking()
            .Where(f => f.PersonaId == personaId)
            .OrderByDescending(f => f.Fecha)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Factura>> FindByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.Facturas
            .AsNoTracking()
            .Include(f => f.Persona)
            .Where(f => f.Fecha >= startDate && f.Fecha <= endDate)
            .OrderByDescending(f => f.Fecha)
            .ToListAsync(cancellationToken);
    }

    public async Task<Factura> AddAsync(Factura factura, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(factura);

        _context.Facturas.Add(factura);
        await _context.SaveChangesAsync(cancellationToken);
        return factura;
    }

    public async Task<Factura> UpdateAsync(Factura factura, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(factura);

        var existingFactura = await _context.Facturas.FindAsync(new object[] { factura.Id }, cancellationToken)
            ?? throw new InvalidOperationException($"Factura with ID {factura.Id} not found");

        _context.Entry(existingFactura).CurrentValues.SetValues(factura);
        await _context.SaveChangesAsync(cancellationToken);
        return existingFactura;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var factura = await _context.Facturas.FindAsync(new object[] { id }, cancellationToken);

        if (factura == null)
            return false;

        _context.Facturas.Remove(factura);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int> DeleteByPersonaIdAsync(int personaId, CancellationToken cancellationToken = default)
    {
        var facturas = await _context.Facturas
            .Where(f => f.PersonaId == personaId)
            .ToListAsync(cancellationToken);

        if (facturas.Count == 0)
            return 0;

        _context.Facturas.RemoveRange(facturas);
        await _context.SaveChangesAsync(cancellationToken);
        return facturas.Count;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Facturas.AnyAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<decimal> GetTotalByPersonaIdAsync(int personaId, CancellationToken cancellationToken = default)
    {
        return await _context.Facturas
            .Where(f => f.PersonaId == personaId)
            .SumAsync(f => f.Monto, cancellationToken);
    }
}
