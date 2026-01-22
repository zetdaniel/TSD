using Microsoft.EntityFrameworkCore;
using TSD.Core.Data;
using TSD.Core.Entities;
using TSD.Core.Interfaces;

namespace TSD.Core.Repositories;

/// <summary>
/// Implementación del repositorio de personas usando Entity Framework Core.
/// Componente encargado de la interacción del datasource para obtener
/// y reconstruir los datos de las personas.
/// </summary>
public class PersonaRepository : IPersonaRepository
{
    private readonly TsdDbContext _context;

    public PersonaRepository(TsdDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IEnumerable<Persona>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Personas
            .AsNoTracking()
            .OrderBy(p => p.ApellidoPaterno)
            .ThenBy(p => p.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Persona?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Personas
            .Include(p => p.Facturas)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Persona?> FindByIdentificationAsync(string identification, CancellationToken cancellationToken = default)
    {
        return await _context.Personas
            .Include(p => p.Facturas)
            .FirstOrDefaultAsync(p => p.Identificacion == identification, cancellationToken);
    }

    public async Task<IEnumerable<Persona>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var normalizedName = name.ToLowerInvariant();
        return await _context.Personas
            .AsNoTracking()
            .Where(p => p.Nombre.ToLower().Contains(normalizedName) ||
                       p.ApellidoPaterno.ToLower().Contains(normalizedName) ||
                       (p.ApellidoMaterno != null && p.ApellidoMaterno.ToLower().Contains(normalizedName)))
            .OrderBy(p => p.ApellidoPaterno)
            .ThenBy(p => p.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Persona> AddAsync(Persona persona, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(persona);

        _context.Personas.Add(persona);
        await _context.SaveChangesAsync(cancellationToken);
        return persona;
    }

    public async Task<Persona> UpdateAsync(Persona persona, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(persona);

        var existingPersona = await _context.Personas.FindAsync(new object[] { persona.Id }, cancellationToken)
            ?? throw new InvalidOperationException($"Persona with ID {persona.Id} not found");

        _context.Entry(existingPersona).CurrentValues.SetValues(persona);
        await _context.SaveChangesAsync(cancellationToken);
        return existingPersona;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var persona = await _context.Personas
            .Include(p => p.Facturas)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (persona == null)
            return false;

        _context.Personas.Remove(persona);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Personas.AnyAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByIdentificationAsync(string identification, CancellationToken cancellationToken = default)
    {
        return await _context.Personas.AnyAsync(p => p.Identificacion == identification, cancellationToken);
    }
}
