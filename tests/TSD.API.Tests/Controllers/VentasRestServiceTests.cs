using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TSD.API.Controllers;
using TSD.API.DTOs;
using TSD.Core.Entities;
using TSD.Core.Interfaces;

namespace TSD.API.Tests.Controllers;

/// <summary>
/// Tests unitarios para VentasRestService (Controller).
/// Componente que expone el servicio REST para gestión de facturación.
/// </summary>
public class VentasRestServiceTests
{
    private readonly Mock<IVentasService> _ventasServiceMock;
    private readonly Mock<IFacturaRepository> _facturaRepositoryMock;
    private readonly Mock<ILogger<VentasRestService>> _loggerMock;
    private readonly VentasRestService _sut;

    public VentasRestServiceTests()
    {
        _ventasServiceMock = new Mock<IVentasService>();
        _facturaRepositoryMock = new Mock<IFacturaRepository>();
        _loggerMock = new Mock<ILogger<VentasRestService>>();
        
        _sut = new VentasRestService(
            _ventasServiceMock.Object,
            _facturaRepositoryMock.Object,
            _loggerMock.Object);
    }

    #region FindAllFacturas Tests

    [Fact]
    public async Task FindAllFacturas_ReturnsOkWithFacturas()
    {
        // Arrange
        var facturas = new List<Factura>
        {
            new() { Id = 1, Fecha = DateTime.Now, Monto = 100m, PersonaId = 1 },
            new() { Id = 2, Fecha = DateTime.Now, Monto = 200m, PersonaId = 2 }
        };

        _ventasServiceMock
            .Setup(x => x.FindAllFacturasAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(facturas);

        // Act
        var result = await _sut.FindAllFacturas();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<IEnumerable<FacturaDto>>>().Subject;
        response.Success.Should().BeTrue();
        response.Data.Should().HaveCount(2);
    }

    #endregion

    #region FindFactura Tests

    [Fact]
    public async Task FindFactura_WhenExists_ReturnsOkWithFactura()
    {
        // Arrange
        var factura = new Factura
        {
            Id = 1,
            Fecha = DateTime.Now,
            Monto = 150m,
            PersonaId = 1
        };

        _ventasServiceMock
            .Setup(x => x.GetFacturaByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(factura);

        // Act
        var result = await _sut.FindFactura(1);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<FacturaDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.Id.Should().Be(1);
    }

    [Fact]
    public async Task FindFactura_WhenNotExists_ReturnsNotFound()
    {
        // Arrange
        _ventasServiceMock
            .Setup(x => x.GetFacturaByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Factura?)null);

        // Act
        var result = await _sut.FindFactura(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region FindFacturasByPersona Tests

    [Fact]
    public async Task FindFacturasByPersona_ReturnsOkWithFacturas()
    {
        // Arrange
        var personaId = 1;
        var facturas = new List<Factura>
        {
            new() { Id = 1, Fecha = DateTime.Now, Monto = 100m, PersonaId = personaId },
            new() { Id = 2, Fecha = DateTime.Now, Monto = 200m, PersonaId = personaId }
        };

        _ventasServiceMock
            .Setup(x => x.FindFacturasByPersonaAsync(personaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(facturas);

        // Act
        var result = await _sut.FindFacturasByPersona(personaId);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<IEnumerable<FacturaDto>>>().Subject;
        response.Success.Should().BeTrue();
        response.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task FindFacturasByPersona_WhenNoFacturas_ReturnsEmptyList()
    {
        // Arrange
        _ventasServiceMock
            .Setup(x => x.FindFacturasByPersonaAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Factura>());

        // Act
        var result = await _sut.FindFacturasByPersona(999);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<IEnumerable<FacturaDto>>>().Subject;
        response.Data.Should().BeEmpty();
    }

    #endregion

    #region StoreFactura Tests

    [Fact]
    public async Task StoreFactura_WithValidData_ReturnsCreated()
    {
        // Arrange
        var request = new CreateFacturaDto
        {
            Fecha = DateTime.Now,
            Monto = 250.50m,
            PersonaId = 1
        };

        var savedFactura = new Factura
        {
            Id = 1,
            Fecha = request.Fecha,
            Monto = request.Monto,
            PersonaId = request.PersonaId
        };

        _ventasServiceMock
            .Setup(x => x.StoreFacturaAsync(It.IsAny<Factura>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(savedFactura);

        // Act
        var result = await _sut.StoreFactura(request);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var response = createdResult.Value.Should().BeOfType<ApiResponse<FacturaDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.Monto.Should().Be(250.50m);
    }

    [Fact]
    public async Task StoreFactura_WhenPersonaNotExists_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateFacturaDto
        {
            Fecha = DateTime.Now,
            Monto = 100m,
            PersonaId = 999
        };

        _ventasServiceMock
            .Setup(x => x.StoreFacturaAsync(It.IsAny<Factura>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("No existe persona con ID: 999"));

        // Act
        var result = await _sut.StoreFactura(request);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequestResult.Value.Should().BeOfType<ApiResponse<FacturaDto>>().Subject;
        response.Success.Should().BeFalse();
    }

    #endregion

    #region DeleteFactura Tests

    [Fact]
    public async Task DeleteFactura_WhenExists_ReturnsOk()
    {
        // Arrange
        _facturaRepositoryMock
            .Setup(x => x.DeleteAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.DeleteFactura(1);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<bool>>().Subject;
        response.Success.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteFactura_WhenNotExists_ReturnsNotFound()
    {
        // Arrange
        _facturaRepositoryMock
            .Setup(x => x.DeleteAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.DeleteFactura(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion
}
