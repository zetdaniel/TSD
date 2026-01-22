using System.Text.Json.Serialization;

namespace TSD.WPF.Models;

/// <summary>
/// Modelo de Persona para el cliente WPF.
/// </summary>
public class Persona
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("apellidoPaterno")]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [JsonPropertyName("apellidoMaterno")]
    public string? ApellidoMaterno { get; set; }

    [JsonPropertyName("identificacion")]
    public string Identificacion { get; set; } = string.Empty;

    [JsonPropertyName("nombreCompleto")]
    public string NombreCompleto { get; set; } = string.Empty;

    [JsonPropertyName("totalFacturas")]
    public int TotalFacturas { get; set; }

    [JsonPropertyName("totalFacturacion")]
    public decimal TotalFacturacion { get; set; }
}

/// <summary>
/// DTO para crear una persona.
/// </summary>
public class CreatePersonaRequest
{
    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("apellidoPaterno")]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [JsonPropertyName("apellidoMaterno")]
    public string? ApellidoMaterno { get; set; }

    [JsonPropertyName("identificacion")]
    public string Identificacion { get; set; } = string.Empty;
}

/// <summary>
/// DTO para actualizar una persona.
/// </summary>
public class UpdatePersonaRequest
{
    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("apellidoPaterno")]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [JsonPropertyName("apellidoMaterno")]
    public string? ApellidoMaterno { get; set; }

    [JsonPropertyName("identificacion")]
    public string Identificacion { get; set; } = string.Empty;
}
