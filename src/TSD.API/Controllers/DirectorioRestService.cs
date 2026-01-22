using Microsoft.AspNetCore.Mvc;
using TSD.API.DTOs;
using TSD.Core.Entities;
using TSD.Core.Interfaces;

namespace TSD.API.Controllers;

/// <summary>
/// DirectorioRestService: Componente que expone el servicio REST para gestión de personas.
/// Tiene una relación 1:1 con el servicio de negocio Directorio (IDirectorioService).
/// </summary>
[ApiController]
[Route("api/directorio")]
[Produces("application/json")]
public class DirectorioRestService : ControllerBase
{
    private readonly IDirectorioService _directorioService;
    private readonly ILogger<DirectorioRestService> _logger;

    /// <summary>
    /// Constructor con relación 1:1 a IDirectorioService.
    /// </summary>
    public DirectorioRestService(
        IDirectorioService directorioService,
        ILogger<DirectorioRestService> logger)
    {
        _directorioService = directorioService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las personas registradas.
    /// </summary>
    /// <returns>Lista de personas</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PersonaDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> FindAllPersonas()
    {
        var personas = await _directorioService.FindAllPersonasAsync();
        var dtos = personas.Select(MapToDto);
        return Ok(ApiResponse<IEnumerable<PersonaDto>>.Ok(dtos));
    }

    /// <summary>
    /// Busca una persona por su ID (findPersona).
    /// </summary>
    /// <param name="id">ID de la persona</param>
    /// <returns>Datos de la persona</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<PersonaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PersonaDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FindPersona(int id)
    {
        var persona = await _directorioService.GetPersonaByIdAsync(id);

        if (persona == null)
            return NotFound(ApiResponse<PersonaDto>.Fail($"Persona con ID {id} no encontrada"));

        return Ok(ApiResponse<PersonaDto>.Ok(MapToDto(persona)));
    }

    /// <summary>
    /// Busca personas por su identificación única (findPersonasByIdentificacion).
    /// </summary>
    /// <param name="identificacion">Identificación de la persona (RFC, CURP, etc.)</param>
    /// <returns>Datos de la persona</returns>
    [HttpGet("identificacion/{identificacion}")]
    [ProducesResponseType(typeof(ApiResponse<PersonaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PersonaDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FindPersonasByIdentificacion(string identificacion)
    {
        var persona = await _directorioService.FindPersonaByIdentificationAsync(identificacion);

        if (persona == null)
            return NotFound(ApiResponse<PersonaDto>.Fail($"Persona con identificación {identificacion} no encontrada"));

        return Ok(ApiResponse<PersonaDto>.Ok(MapToDto(persona)));
    }

    /// <summary>
    /// Almacena una nueva persona (storePersona).
    /// </summary>
    /// <param name="request">Datos de la persona a crear</param>
    /// <returns>Persona creada</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PersonaDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<PersonaDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> StorePersona([FromBody] CreatePersonaDto request)
    {
        try
        {
            var persona = new Persona
            {
                Nombre = request.Nombre,
                ApellidoPaterno = request.ApellidoPaterno,
                ApellidoMaterno = request.ApellidoMaterno,
                Identificacion = request.Identificacion
            };

            var result = await _directorioService.StorePersonaAsync(persona);
            var dto = MapToDto(result);

            return CreatedAtAction(
                nameof(FindPersona),
                new { id = dto.Id },
                ApiResponse<PersonaDto>.Ok(dto, "Persona creada exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error al crear persona");
            return BadRequest(ApiResponse<PersonaDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Actualiza una persona existente.
    /// </summary>
    /// <param name="id">ID de la persona a actualizar</param>
    /// <param name="request">Datos actualizados</param>
    /// <returns>Persona actualizada</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<PersonaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PersonaDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<PersonaDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePersona(int id, [FromBody] UpdatePersonaDto request)
    {
        try
        {
            var existingPersona = await _directorioService.GetPersonaByIdAsync(id);
            if (existingPersona == null)
                return NotFound(ApiResponse<PersonaDto>.Fail($"Persona con ID {id} no encontrada"));

            existingPersona.Nombre = request.Nombre;
            existingPersona.ApellidoPaterno = request.ApellidoPaterno;
            existingPersona.ApellidoMaterno = request.ApellidoMaterno;
            existingPersona.Identificacion = request.Identificacion;

            var result = await _directorioService.UpdatePersonaAsync(existingPersona);
            return Ok(ApiResponse<PersonaDto>.Ok(MapToDto(result), "Persona actualizada exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error al actualizar persona");
            return BadRequest(ApiResponse<PersonaDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Elimina una persona y sus facturas asociadas por ID (eliminación en cascada).
    /// El borrado de una persona elimina todos los datos de una persona incluso su facturación.
    /// </summary>
    /// <param name="id">ID de la persona a eliminar</param>
    /// <returns>Resultado de la operación</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePersona(int id)
    {
        var result = await _directorioService.DeletePersonaByIdAsync(id);

        if (!result)
            return NotFound(ApiResponse<bool>.Fail($"Persona con ID {id} no encontrada"));

        return Ok(ApiResponse<bool>.Ok(true, "Persona y sus facturas eliminadas exitosamente"));
    }

    /// <summary>
    /// Elimina una persona por su identificación (deletePersonasByIdentificacion).
    /// El borrado de una persona elimina todos los datos de una persona incluso su facturación.
    /// </summary>
    /// <param name="identificacion">Identificación de la persona a eliminar</param>
    /// <returns>Resultado de la operación</returns>
    [HttpDelete("identificacion/{identificacion}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePersonasByIdentificacion(string identificacion)
    {
        var result = await _directorioService.DeletePersonaByIdentificationAsync(identificacion);

        if (!result)
            return NotFound(ApiResponse<bool>.Fail($"Persona con identificación {identificacion} no encontrada"));

        return Ok(ApiResponse<bool>.Ok(true, "Persona y sus facturas eliminadas exitosamente"));
    }

    private static PersonaDto MapToDto(Persona persona) => new()
    {
        Id = persona.Id,
        Nombre = persona.Nombre,
        ApellidoPaterno = persona.ApellidoPaterno,
        ApellidoMaterno = persona.ApellidoMaterno,
        Identificacion = persona.Identificacion,
        NombreCompleto = persona.NombreCompleto
    };
}
