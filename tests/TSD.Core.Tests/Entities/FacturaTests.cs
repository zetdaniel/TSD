using FluentAssertions;
using TSD.Core.Entities;

namespace TSD.Core.Tests.Entities;

/// <summary>
/// Tests unitarios para la entidad Factura.
/// </summary>
public class FacturaTests
{
    [Fact]
    public void Factura_CanBeCreated_WithRequiredFields()
    {
        // Arrange & Act
        var factura = new Factura
        {
            Fecha = new DateTime(2026, 1, 22),
            Monto = 150.50m,
            PersonaId = 1
        };

        // Assert
        factura.Fecha.Should().Be(new DateTime(2026, 1, 22));
        factura.Monto.Should().Be(150.50m);
        factura.PersonaId.Should().Be(1);
    }

    [Fact]
    public void Factura_Persona_CanBeAssigned()
    {
        // Arrange
        var persona = new Persona
        {
            Id = 1,
            Nombre = "Juan",
            ApellidoPaterno = "Pérez",
            Identificacion = "ABC123"
        };

        var factura = new Factura
        {
            Id = 1,
            Fecha = DateTime.Now,
            Monto = 200m,
            PersonaId = persona.Id,
            Persona = persona
        };

        // Assert
        factura.Persona.Should().NotBeNull();
        factura.Persona!.NombreCompleto.Should().Be("Juan Pérez");
    }

    [Fact]
    public void Factura_Monto_AcceptsDecimalValues()
    {
        // Arrange & Act
        var factura = new Factura
        {
            Fecha = DateTime.Now,
            Monto = 1234.56789m,
            PersonaId = 1
        };

        // Assert
        factura.Monto.Should().Be(1234.56789m);
    }
}
