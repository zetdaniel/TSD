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
/// Tests unitarios para DirectorioRestService (Controller).
/// Componente que expone el servicio REST para gestión de personas.
/// </summary>
public class DirectorioRestServiceTests
{
    private readonly Mock<IDirectorioService> _directorioServiceMock;
    private readonly Mock<ILogger<DirectorioRestService>> _loggerMock;
    private readonly DirectorioRestService _sut;

    public DirectorioRestServiceTests()
    {
        _directorioServiceMock = new Mock<IDirectorioService>();
        _loggerMock = new Mock<ILogger<DirectorioRestService>>();
        
        _sut = new DirectorioRestService(
            _directorioServiceMock.Object,
            _loggerMock.Object);
    }

    #region FindAllPersonas Tests

    [Fact]
    public async Task FindAllPersonas_ReturnsOkWithPersonas()
    {
        // Arrange
        var personas = new List<Persona>
        {
            new() { Id = 1, Nombre = "Juan", ApellidoPaterno = "Pérez", Identificacion = "A1" },
            new() { Id = 2, Nombre = "María", ApellidoPaterno = "García", Identificacion = "A2" }
        };

        _directorioServiceMock
            .Setup(x => x.FindAllPersonasAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(personas);

        // Act
        var result = await _sut.FindAllPersonas();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<IEnumerable<PersonaDto>>>().Subject;
        response.Success.Should().BeTrue();
        response.Data.Should().HaveCount(2);
    }

    #endregion

    #region FindPersona Tests

    [Fact]
    public async Task FindPersona_WhenExists_ReturnsOkWithPersona()
    {
        // Arrange
        var persona = new Persona
        {
            Id = 1,
            Nombre = "Juan",
            ApellidoPaterno = "Pérez",
            Identificacion = "ABC123"
        };

        _directorioServiceMock
            .Setup(x => x.GetPersonaByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(persona);

        // Act
        var result = await _sut.FindPersona(1);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<PersonaDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.Id.Should().Be(1);
    }

    [Fact]
    public async Task FindPersona_WhenNotExists_ReturnsNotFound()
    {
        // Arrange
        _directorioServiceMock
            .Setup(x => x.GetPersonaByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Persona?)null);

        // Act
        var result = await _sut.FindPersona(999);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFoundResult.Value.Should().BeOfType<ApiResponse<PersonaDto>>().Subject;
        response.Success.Should().BeFalse();
    }

    #endregion

    #region FindPersonasByIdentificacion Tests

    [Fact]
    public async Task FindPersonasByIdentificacion_WhenExists_ReturnsOk()
    {
        // Arrange
        var identificacion = "ABC123";
        var persona = new Persona
        {
            Id = 1,
            Nombre = "Juan",
            ApellidoPaterno = "Pérez",
            Identificacion = identificacion
        };

        _directorioServiceMock
            .Setup(x => x.FindPersonaByIdentificationAsync(identificacion, It.IsAny<CancellationToken>()))
            .ReturnsAsync(persona);

        // Act
        var result = await _sut.FindPersonasByIdentificacion(identificacion);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<PersonaDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.Identificacion.Should().Be(identificacion);
    }

    [Fact]
    public async Task FindPersonasByIdentificacion_WhenNotExists_ReturnsNotFound()
    {
        // Arrange
        _directorioServiceMock
            .Setup(x => x.FindPersonaByIdentificationAsync("NOEXISTE", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Persona?)null);

        // Act
        var result = await _sut.FindPersonasByIdentificacion("NOEXISTE");

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region StorePersona Tests

    [Fact]
    public async Task StorePersona_WithValidData_ReturnsCreated()
    {
        // Arrange
        var request = new CreatePersonaDto
        {
            Nombre = "María",
            ApellidoPaterno = "García",
            ApellidoMaterno = "López",
            Identificacion = "XYZ789"
        };

        var savedPersona = new Persona
        {
            Id = 1,
            Nombre = request.Nombre,
            ApellidoPaterno = request.ApellidoPaterno,
            ApellidoMaterno = request.ApellidoMaterno,
            Identificacion = request.Identificacion
        };

        _directorioServiceMock
            .Setup(x => x.StorePersonaAsync(It.IsAny<Persona>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(savedPersona);

        // Act
        var result = await _sut.StorePersona(request);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var response = createdResult.Value.Should().BeOfType<ApiResponse<PersonaDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.Id.Should().Be(1);
    }

    [Fact]
    public async Task StorePersona_WhenValidationFails_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreatePersonaDto
        {
            Nombre = "",
            ApellidoPaterno = "García",
            Identificacion = "XYZ789"
        };

        _directorioServiceMock
            .Setup(x => x.StorePersonaAsync(It.IsAny<Persona>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("El nombre es obligatorio"));

        // Act
        var result = await _sut.StorePersona(request);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequestResult.Value.Should().BeOfType<ApiResponse<PersonaDto>>().Subject;
        response.Success.Should().BeFalse();
    }

    #endregion

    #region DeletePersona Tests

    [Fact]
    public async Task DeletePersona_WhenExists_ReturnsOk()
    {
        // Arrange
        _directorioServiceMock
            .Setup(x => x.DeletePersonaByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.DeletePersona(1);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<bool>>().Subject;
        response.Success.Should().BeTrue();
    }

    [Fact]
    public async Task DeletePersona_WhenNotExists_ReturnsNotFound()
    {
        // Arrange
        _directorioServiceMock
            .Setup(x => x.DeletePersonaByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.DeletePersona(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region DeletePersonasByIdentificacion Tests

    [Fact]
    public async Task DeletePersonasByIdentificacion_WhenExists_ReturnsOk()
    {
        // Arrange
        _directorioServiceMock
            .Setup(x => x.DeletePersonaByIdentificationAsync("ABC123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.DeletePersonasByIdentificacion("ABC123");

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<bool>>().Subject;
        response.Success.Should().BeTrue();
        response.Message.Should().Contain("facturas eliminadas");
    }

    #endregion
}
