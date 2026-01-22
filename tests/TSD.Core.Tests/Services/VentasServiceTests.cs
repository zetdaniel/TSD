using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TSD.Core.Entities;
using TSD.Core.Interfaces;
using TSD.Core.Services;

namespace TSD.Core.Tests.Services;

/// <summary>
/// Tests unitarios para VentasService.
/// Servicio de negocio para gestionar información de facturación.
/// </summary>
public class VentasServiceTests
{
    private readonly Mock<IFacturaRepository> _facturaRepositoryMock;
    private readonly Mock<IPersonaRepository> _personaRepositoryMock;
    private readonly Mock<ILogger<VentasService>> _loggerMock;
    private readonly VentasService _sut;

    public VentasServiceTests()
    {
        _facturaRepositoryMock = new Mock<IFacturaRepository>();
        _personaRepositoryMock = new Mock<IPersonaRepository>();
        _loggerMock = new Mock<ILogger<VentasService>>();
        
        _sut = new VentasService(
            _facturaRepositoryMock.Object,
            _personaRepositoryMock.Object,
            _loggerMock.Object);
    }

    #region FindFacturasByPersonaAsync Tests

    [Fact]
    public async Task FindFacturasByPersonaAsync_WhenFacturasExist_ReturnsFacturas()
    {
        // Arrange
        var personaId = 1;
        var facturas = new List<Factura>
        {
            new() { Id = 1, Fecha = DateTime.Now, Monto = 100m, PersonaId = personaId },
            new() { Id = 2, Fecha = DateTime.Now.AddDays(-1), Monto = 200m, PersonaId = personaId }
        };

        _facturaRepositoryMock
            .Setup(x => x.FindByPersonaIdAsync(personaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(facturas);

        // Act
        var result = await _sut.FindFacturasByPersonaAsync(personaId);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(f => f.PersonaId.Should().Be(personaId));
    }

    [Fact]
    public async Task FindFacturasByPersonaAsync_WhenNoFacturas_ReturnsEmptyList()
    {
        // Arrange
        var personaId = 999;
        _facturaRepositoryMock
            .Setup(x => x.FindByPersonaIdAsync(personaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Factura>());

        // Act
        var result = await _sut.FindFacturasByPersonaAsync(personaId);

        // Assert
        result.Should().BeEmpty();
    }

    #endregion

    #region StoreFacturaAsync Tests

    [Fact]
    public async Task StoreFacturaAsync_WithValidData_ReturnsCreatedFactura()
    {
        // Arrange
        var factura = new Factura
        {
            Fecha = DateTime.Now,
            Monto = 150.50m,
            PersonaId = 1
        };

        var savedFactura = new Factura
        {
            Id = 1,
            Fecha = factura.Fecha,
            Monto = factura.Monto,
            PersonaId = factura.PersonaId
        };

        _personaRepositoryMock
            .Setup(x => x.ExistsAsync(factura.PersonaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _facturaRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Factura>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(savedFactura);

        // Act
        var result = await _sut.StoreFacturaAsync(factura);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Monto.Should().Be(150.50m);
    }

    [Fact]
    public async Task StoreFacturaAsync_WithNonExistentPersona_ThrowsInvalidOperationException()
    {
        // Arrange
        var factura = new Factura
        {
            Fecha = DateTime.Now,
            Monto = 100m,
            PersonaId = 999 // Persona no existe
        };

        _personaRepositoryMock
            .Setup(x => x.ExistsAsync(factura.PersonaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var act = () => _sut.StoreFacturaAsync(factura);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*No existe persona*");
    }

    [Fact]
    public async Task StoreFacturaAsync_WithZeroMonto_ThrowsInvalidOperationException()
    {
        // Arrange
        var factura = new Factura
        {
            Fecha = DateTime.Now,
            Monto = 0m,
            PersonaId = 1
        };

        _personaRepositoryMock
            .Setup(x => x.ExistsAsync(factura.PersonaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var act = () => _sut.StoreFacturaAsync(factura);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*monto*mayor a 0*");
    }

    [Fact]
    public async Task StoreFacturaAsync_WithNegativeMonto_ThrowsInvalidOperationException()
    {
        // Arrange
        var factura = new Factura
        {
            Fecha = DateTime.Now,
            Monto = -50m,
            PersonaId = 1
        };

        _personaRepositoryMock
            .Setup(x => x.ExistsAsync(factura.PersonaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var act = () => _sut.StoreFacturaAsync(factura);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*monto*mayor a 0*");
    }

    #endregion

    #region FindAllFacturasAsync Tests

    [Fact]
    public async Task FindAllFacturasAsync_ReturnsAllFacturas()
    {
        // Arrange
        var facturas = new List<Factura>
        {
            new() { Id = 1, Fecha = DateTime.Now, Monto = 100m, PersonaId = 1 },
            new() { Id = 2, Fecha = DateTime.Now, Monto = 200m, PersonaId = 2 },
            new() { Id = 3, Fecha = DateTime.Now, Monto = 300m, PersonaId = 1 }
        };

        _facturaRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(facturas);

        // Act
        var result = await _sut.FindAllFacturasAsync();

        // Assert
        result.Should().HaveCount(3);
    }

    #endregion

    #region GetFacturaByIdAsync Tests

    [Fact]
    public async Task GetFacturaByIdAsync_WhenFacturaExists_ReturnsFactura()
    {
        // Arrange
        var factura = new Factura { Id = 1, Fecha = DateTime.Now, Monto = 100m, PersonaId = 1 };
        
        _facturaRepositoryMock
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(factura);

        // Act
        var result = await _sut.GetFacturaByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }

    [Fact]
    public async Task GetFacturaByIdAsync_WhenFacturaDoesNotExist_ReturnsNull()
    {
        // Arrange
        _facturaRepositoryMock
            .Setup(x => x.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Factura?)null);

        // Act
        var result = await _sut.GetFacturaByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region GetTotalFacturacionByPersonaAsync Tests

    [Fact]
    public async Task GetTotalFacturacionByPersonaAsync_ReturnsCorrectTotal()
    {
        // Arrange
        var personaId = 1;
        var expectedTotal = 500.75m;

        _facturaRepositoryMock
            .Setup(x => x.GetTotalByPersonaIdAsync(personaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedTotal);

        // Act
        var result = await _sut.GetTotalFacturacionByPersonaAsync(personaId);

        // Assert
        result.Should().Be(expectedTotal);
    }

    #endregion
}
