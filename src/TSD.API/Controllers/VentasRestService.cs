using Microsoft.AspNetCore.Mvc;
using TSD.API.DTOs;
using TSD.Core.Entities;
using TSD.Core.Interfaces;

namespace TSD.API.Controllers;

/// <summary>
/// VentasRestService: Componente que expone el servicio REST para gestión de facturación.
/// Tiene una relación 0,1 con el servicio de negocio Ventas (IVentasService) y con FacturaRepository.
/// </summary>
[ApiController]
[Route("api/ventas")]
[Produces("application/json")]
public class VentasRestService : ControllerBase
{
    private readonly IVentasService _ventasService;
    private readonly IFacturaRepository _facturaRepository;
    private readonly ILogger<VentasRestService> _logger;

    /// <summary>
    /// Constructor con relación 0,1 a IVentasService y IFacturaRepository.
    /// </summary>
    public VentasRestService(
        IVentasService ventasService,
        IFacturaRepository facturaRepository,
        ILogger<VentasRestService> logger)
    {
        _ventasService = ventasService;
        _facturaRepository = facturaRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las facturas registradas.
    /// </summary>
    /// <returns>Lista de facturas</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FacturaDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> FindAllFacturas()
    {
        var facturas = await _ventasService.FindAllFacturasAsync();
        var dtos = facturas.Select(MapToDto);
        return Ok(ApiResponse<IEnumerable<FacturaDto>>.Ok(dtos));
    }

    /// <summary>
    /// Busca una factura por su ID.
    /// </summary>
    /// <param name="id">ID de la factura</param>
    /// <returns>Datos de la factura</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<FacturaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<FacturaDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FindFactura(int id)
    {
        var factura = await _ventasService.GetFacturaByIdAsync(id);

        if (factura == null)
            return NotFound(ApiResponse<FacturaDto>.Fail($"Factura con ID {id} no encontrada"));

        return Ok(ApiResponse<FacturaDto>.Ok(MapToDto(factura)));
    }

    /// <summary>
    /// Busca todas las facturas de una persona (findFacturasByPersona).
    /// </summary>
    /// <param name="personaId">ID de la persona</param>
    /// <returns>Lista de facturas de la persona</returns>
    [HttpGet("persona/{personaId:int}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FacturaDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> FindFacturasByPersona(int personaId)
    {
        var facturas = await _ventasService.FindFacturasByPersonaAsync(personaId);
        var dtos = facturas.Select(MapToDto);
        return Ok(ApiResponse<IEnumerable<FacturaDto>>.Ok(dtos));
    }

    /// <summary>
    /// Almacena una nueva factura (storeFactura).
    /// </summary>
    /// <param name="request">Datos de la factura a crear</param>
    /// <returns>Factura creada</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<FacturaDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<FacturaDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> StoreFactura([FromBody] CreateFacturaDto request)
    {
        try
        {
            var factura = new Factura
            {
                Fecha = request.Fecha,
                Monto = request.Monto,
                PersonaId = request.PersonaId
            };

            var result = await _ventasService.StoreFacturaAsync(factura);
            var dto = MapToDto(result);

            return CreatedAtAction(
                nameof(FindFactura),
                new { id = dto.Id },
                ApiResponse<FacturaDto>.Ok(dto, "Factura creada exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error al crear factura");
            return BadRequest(ApiResponse<FacturaDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Actualiza una factura existente.
    /// </summary>
    /// <param name="id">ID de la factura a actualizar</param>
    /// <param name="request">Datos actualizados</param>
    /// <returns>Factura actualizada</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<FacturaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<FacturaDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<FacturaDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateFactura(int id, [FromBody] UpdateFacturaDto request)
    {
        try
        {
            var existingFactura = await _ventasService.GetFacturaByIdAsync(id);
            if (existingFactura == null)
                return NotFound(ApiResponse<FacturaDto>.Fail($"Factura con ID {id} no encontrada"));

            existingFactura.Fecha = request.Fecha;
            existingFactura.Monto = request.Monto;

            var result = await _ventasService.UpdateFacturaAsync(existingFactura);
            return Ok(ApiResponse<FacturaDto>.Ok(MapToDto(result), "Factura actualizada exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error al actualizar factura");
            return BadRequest(ApiResponse<FacturaDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Elimina una factura.
    /// </summary>
    /// <param name="id">ID de la factura a eliminar</param>
    /// <returns>Resultado de la operación</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFactura(int id)
    {
        try
        {
            var result = await _facturaRepository.DeleteAsync(id);

            if (!result)
                return NotFound(ApiResponse<bool>.Fail($"Factura con ID {id} no encontrada"));

            return Ok(ApiResponse<bool>.Ok(true, "Factura eliminada exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error al eliminar factura");
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
    }

    private static FacturaDto MapToDto(Factura factura) => new()
    {
        Id = factura.Id,
        Fecha = factura.Fecha,
        Monto = factura.Monto,
        PersonaId = factura.PersonaId,
        PersonaNombreCompleto = factura.Persona?.NombreCompleto ?? string.Empty
    };
}
