namespace TSD.API.DTOs;

/// <summary>
/// DTO para crear o actualizar una persona.
/// </summary>
public record PersonaDto
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string ApellidoPaterno { get; init; } = string.Empty;
    public string? ApellidoMaterno { get; init; }
    public string Identificacion { get; init; } = string.Empty;
    public string NombreCompleto { get; init; } = string.Empty;
}

/// <summary>
/// DTO para crear una persona (sin ID).
/// </summary>
public record CreatePersonaDto
{
    public string Nombre { get; init; } = string.Empty;
    public string ApellidoPaterno { get; init; } = string.Empty;
    public string? ApellidoMaterno { get; init; }
    public string Identificacion { get; init; } = string.Empty;
}

/// <summary>
/// DTO para actualizar una persona.
/// </summary>
public record UpdatePersonaDto
{
    public string Nombre { get; init; } = string.Empty;
    public string ApellidoPaterno { get; init; } = string.Empty;
    public string? ApellidoMaterno { get; init; }
    public string Identificacion { get; init; } = string.Empty;
}

/// <summary>
/// DTO para la respuesta de persona con información completa.
/// </summary>
public record PersonaResponseDto
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string ApellidoPaterno { get; init; } = string.Empty;
    public string? ApellidoMaterno { get; init; }
    public string Identificacion { get; init; } = string.Empty;
    public string NombreCompleto { get; init; } = string.Empty;
    public int TotalFacturas { get; init; }
    public decimal TotalFacturacion { get; init; }
}
