using Microsoft.EntityFrameworkCore;
using TSD.Core.Entities;

namespace TSD.Core.Data;

/// <summary>
/// Contexto de Entity Framework Core para la base de datos.
/// </summary>
public class TsdDbContext : DbContext
{
    public TsdDbContext(DbContextOptions<TsdDbContext> options) : base(options)
    {
    }

    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Factura> Facturas => Set<Factura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Persona
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.ApellidoPaterno)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(100);

            entity.Property(e => e.Identificacion)
                .IsRequired()
                .HasMaxLength(50);

            // Índice único para identificación
            entity.HasIndex(e => e.Identificacion)
                .IsUnique()
                .HasDatabaseName("IX_Personas_Identificacion");

            // Índice para búsqueda por nombre
            entity.HasIndex(e => e.Nombre)
                .HasDatabaseName("IX_Personas_Nombre");
        });

        // Configuración de Factura
        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Fecha)
                .IsRequired();

            entity.Property(e => e.Monto)
                .IsRequired()
                .HasPrecision(18, 2);

            // Relación con Persona (borrado en cascada)
            entity.HasOne(e => e.Persona)
                .WithMany(p => p.Facturas)
                .HasForeignKey(e => e.PersonaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índice para búsqueda por PersonaId
            entity.HasIndex(e => e.PersonaId)
                .HasDatabaseName("IX_Facturas_PersonaId");

            // Índice para búsqueda por fecha
            entity.HasIndex(e => e.Fecha)
                .HasDatabaseName("IX_Facturas_Fecha");
        });
    }
}
