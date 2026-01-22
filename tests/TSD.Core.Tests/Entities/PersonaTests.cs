using FluentAssertions;
using TSD.Core.Entities;

namespace TSD.Core.Tests.Entities;

/// <summary>
/// Tests unitarios para la entidad Persona.
/// Valida que todos los atributos obligatorios y opcionales funcionan correctamente.
/// </summary>
public class PersonaTests
{
    [Fact]
    public void Persona_NombreCompleto_ReturnsCorrectFormat_WithApellidoMaterno()
    {
        // Arrange
        var persona = new Persona
        {
            Nombre = "Juan",
            ApellidoPaterno = "Pérez",
            ApellidoMaterno = "García",
            Identificacion = "ABC123"
        };

        // Act
        var nombreCompleto = persona.NombreCompleto;

        // Assert
        nombreCompleto.Should().Be("Juan Pérez García");
    }

    [Fact]
    public void Persona_NombreCompleto_ReturnsCorrectFormat_WithoutApellidoMaterno()
    {
        // Arrange - ApellidoMaterno es opcional
        var persona = new Persona
        {
            Nombre = "María",
            ApellidoPaterno = "López",
            ApellidoMaterno = null,
            Identificacion = "XYZ789"
        };

        // Act
        var nombreCompleto = persona.NombreCompleto;

        // Assert
        nombreCompleto.Should().Be("María López");
    }

    [Fact]
    public void Persona_CanBeCreated_WithOnlyRequiredFields()
    {
        // Arrange & Act - Solo campos obligatorios
        var persona = new Persona
        {
            Nombre = "Carlos",
            ApellidoPaterno = "Ramírez",
            Identificacion = "DEF456"
            // ApellidoMaterno es opcional, no se incluye
        };

        // Assert
        persona.Nombre.Should().Be("Carlos");
        persona.ApellidoPaterno.Should().Be("Ramírez");
        persona.ApellidoMaterno.Should().BeNull();
        persona.Identificacion.Should().Be("DEF456");
    }

    [Fact]
    public void Persona_Facturas_IsInitializedAsEmptyCollection()
    {
        // Arrange & Act
        var persona = new Persona
        {
            Nombre = "Test",
            ApellidoPaterno = "User",
            Identificacion = "TEST1"
        };

        // Assert
        persona.Facturas.Should().NotBeNull();
        persona.Facturas.Should().BeEmpty();
    }

    [Fact]
    public void Persona_CanAddFacturas()
    {
        // Arrange
        var persona = new Persona
        {
            Id = 1,
            Nombre = "Test",
            ApellidoPaterno = "User",
            Identificacion = "TEST1"
        };

        var factura = new Factura
        {
            Id = 1,
            Fecha = DateTime.Now,
            Monto = 100m,
            PersonaId = persona.Id
        };

        // Act
        persona.Facturas.Add(factura);

        // Assert
        persona.Facturas.Should().HaveCount(1);
        persona.Facturas.First().Monto.Should().Be(100m);
    }
}
