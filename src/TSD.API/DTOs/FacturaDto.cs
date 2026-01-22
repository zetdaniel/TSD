namespace TSD.API.DTOs;

/// <summary>
/// DTO para crear o actualizar una factura.
/// </summary>
public record FacturaDto
{
    public int Id { get; init; }
    public DateTime Fecha { get; init; }
    public decimal Monto { get; init; }
    public int PersonaId { get; init; }
    public string PersonaNombreCompleto { get; init; } = string.Empty;
}

/// <summary>
/// DTO para crear una factura (sin ID).
/// </summary>
public record CreateFacturaDto
{
    public DateTime Fecha { get; init; }
    public decimal Monto { get; init; }
    public int PersonaId { get; init; }
}

/// <summary>
/// DTO para actualizar una factura.
/// </summary>
public record UpdateFacturaDto
{
    public DateTime Fecha { get; init; }
    public decimal Monto { get; init; }
}

/// <summary>
/// DTO para la respuesta de factura con información completa.
/// </summary>
public record FacturaResponseDto
{
    public int Id { get; init; }
    public DateTime Fecha { get; init; }
    public decimal Monto { get; init; }
    public int PersonaId { get; init; }
    public string? PersonaNombre { get; init; }
}
