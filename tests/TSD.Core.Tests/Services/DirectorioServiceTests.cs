using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TSD.Core.Entities;
using TSD.Core.Interfaces;
using TSD.Core.Services;

namespace TSD.Core.Tests.Services;

/// <summary>
/// Tests unitarios para DirectorioService.
/// Servicio de negocio para gestionar información de personas.
/// </summary>
public class DirectorioServiceTests
{
    private readonly Mock<IPersonaRepository> _personaRepositoryMock;
    private readonly Mock<IFacturaRepository> _facturaRepositoryMock;
    private readonly Mock<ILogger<DirectorioService>> _loggerMock;
    private readonly DirectorioService _sut;

    public DirectorioServiceTests()
    {
        _personaRepositoryMock = new Mock<IPersonaRepository>();
        _facturaRepositoryMock = new Mock<IFacturaRepository>();
        _loggerMock = new Mock<ILogger<DirectorioService>>();
        
        _sut = new DirectorioService(
            _personaRepositoryMock.Object,
            _facturaRepositoryMock.Object,
            _loggerMock.Object);
    }

    #region FindPersonaByIdentificationAsync Tests

    [Fact]
    public async Task FindPersonaByIdentificationAsync_WhenPersonaExists_ReturnsPersona()
    {
        // Arrange
        var identificacion = "ABC123";
        var expectedPersona = new Persona
        {
            Id = 1,
            Nombre = "Juan",
            ApellidoPaterno = "Pérez",
            Identificacion = identificacion
        };

        _personaRepositoryMock
            .Setup(x => x.FindByIdentificationAsync(identificacion, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedPersona);

        // Act
        var result = await _sut.FindPersonaByIdentificationAsync(identificacion);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Identificacion.Should().Be(identificacion);
        _personaRepositoryMock.Verify(x => x.FindByIdentificationAsync(identificacion, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task FindPersonaByIdentificationAsync_WhenPersonaDoesNotExist_ReturnsNull()
    {
        // Arrange
        var identificacion = "NOEXISTE";
        _personaRepositoryMock
            .Setup(x => x.FindByIdentificationAsync(identificacion, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Persona?)null);

        // Act
        var result = await _sut.FindPersonaByIdentificationAsync(identificacion);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region StorePersonaAsync Tests

    [Fact]
    public async Task StorePersonaAsync_WithValidData_ReturnsCreatedPersona()
    {
        // Arrange
        var persona = new Persona
        {
            Nombre = "María",
            ApellidoPaterno = "García",
            ApellidoMaterno = "López",
            Identificacion = "XYZ789"
        };

        var savedPersona = new Persona
        {
            Id = 1,
            Nombre = persona.Nombre,
            ApellidoPaterno = persona.ApellidoPaterno,
            ApellidoMaterno = persona.ApellidoMaterno,
            Identificacion = persona.Identificacion
        };

        _personaRepositoryMock
            .Setup(x => x.ExistsByIdentificationAsync(persona.Identificacion, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _personaRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Persona>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(savedPersona);

        // Act
        var result = await _sut.StorePersonaAsync(persona);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Nombre.Should().Be("María");
        _personaRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Persona>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StorePersonaAsync_WithEmptyNombre_ThrowsInvalidOperationException()
    {
        // Arrange
        var persona = new Persona
        {
            Nombre = "",
            ApellidoPaterno = "García",
            Identificacion = "XYZ789"
        };

        // Act
        var act = () => _sut.StorePersonaAsync(persona);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*nombre*obligatorio*");
    }

    [Fact]
    public async Task StorePersonaAsync_WithEmptyApellidoPaterno_ThrowsInvalidOperationException()
    {
        // Arrange
        var persona = new Persona
        {
            Nombre = "María",
            ApellidoPaterno = "",
            Identificacion = "XYZ789"
        };

        // Act
        var act = () => _sut.StorePersonaAsync(persona);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*apellido paterno*obligatorio*");
    }

    [Fact]
    public async Task StorePersonaAsync_WithEmptyIdentificacion_ThrowsInvalidOperationException()
    {
        // Arrange
        var persona = new Persona
        {
            Nombre = "María",
            ApellidoPaterno = "García",
            Identificacion = ""
        };

        // Act
        var act = () => _sut.StorePersonaAsync(persona);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*identificación*obligatoria*");
    }

    [Fact]
    public async Task StorePersonaAsync_WithoutApellidoMaterno_Succeeds()
    {
        // Arrange - ApellidoMaterno es opcional
        var persona = new Persona
        {
            Nombre = "Carlos",
            ApellidoPaterno = "Ramírez",
            ApellidoMaterno = null,
            Identificacion = "DEF456"
        };

        var savedPersona = new Persona
        {
            Id = 2,
            Nombre = persona.Nombre,
            ApellidoPaterno = persona.ApellidoPaterno,
            ApellidoMaterno = null,
            Identificacion = persona.Identificacion
        };

        _personaRepositoryMock
            .Setup(x => x.ExistsByIdentificationAsync(persona.Identificacion, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _personaRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Persona>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(savedPersona);

        // Act
        var result = await _sut.StorePersonaAsync(persona);

        // Assert
        result.Should().NotBeNull();
        result.ApellidoMaterno.Should().BeNull();
    }

    #endregion

    #region DeletePersonaByIdentificationAsync Tests

    [Fact]
    public async Task DeletePersonaByIdentificationAsync_WhenPersonaExists_DeletesPersonaAndFacturas()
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

        _personaRepositoryMock
            .Setup(x => x.FindByIdentificationAsync(identificacion, It.IsAny<CancellationToken>()))
            .ReturnsAsync(persona);

        _personaRepositoryMock
            .Setup(x => x.GetByIdAsync(persona.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(persona);

        _facturaRepositoryMock
            .Setup(x => x.DeleteByPersonaIdAsync(persona.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(3); // 3 facturas eliminadas

        _personaRepositoryMock
            .Setup(x => x.DeleteAsync(persona.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.DeletePersonaByIdentificationAsync(identificacion);

        // Assert
        result.Should().BeTrue();
        _facturaRepositoryMock.Verify(x => x.DeleteByPersonaIdAsync(persona.Id, It.IsAny<CancellationToken>()), Times.Once);
        _personaRepositoryMock.Verify(x => x.DeleteAsync(persona.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeletePersonaByIdentificationAsync_WhenPersonaDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var identificacion = "NOEXISTE";
        _personaRepositoryMock
            .Setup(x => x.FindByIdentificationAsync(identificacion, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Persona?)null);

        // Act
        var result = await _sut.DeletePersonaByIdentificationAsync(identificacion);

        // Assert
        result.Should().BeFalse();
        _facturaRepositoryMock.Verify(x => x.DeleteByPersonaIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region FindAllPersonasAsync Tests

    [Fact]
    public async Task FindAllPersonasAsync_ReturnsAllPersonas()
    {
        // Arrange
        var personas = new List<Persona>
        {
            new() { Id = 1, Nombre = "Juan", ApellidoPaterno = "Pérez", Identificacion = "A1" },
            new() { Id = 2, Nombre = "María", ApellidoPaterno = "García", Identificacion = "A2" }
        };

        _personaRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(personas);

        // Act
        var result = await _sut.FindAllPersonasAsync();

        // Assert
        result.Should().HaveCount(2);
    }

    #endregion

    #region GetPersonaByIdAsync Tests

    [Fact]
    public async Task GetPersonaByIdAsync_WhenPersonaExists_ReturnsPersona()
    {
        // Arrange
        var persona = new Persona { Id = 1, Nombre = "Test", ApellidoPaterno = "User", Identificacion = "T1" };
        
        _personaRepositoryMock
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(persona);

        // Act
        var result = await _sut.GetPersonaByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }

    #endregion
}
