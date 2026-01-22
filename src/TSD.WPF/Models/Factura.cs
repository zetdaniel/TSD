using System.Text.Json.Serialization;

namespace TSD.WPF.Models;

/// <summary>
/// Modelo de Factura para el cliente WPF.
/// </summary>
public class Factura
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("fecha")]
    public DateTime Fecha { get; set; }

    [JsonPropertyName("monto")]
    public decimal Monto { get; set; }

    [JsonPropertyName("personaId")]
    public int PersonaId { get; set; }

    [JsonPropertyName("personaNombreCompleto")]
    public string? PersonaNombreCompleto { get; set; }
}

/// <summary>
/// DTO para crear una factura.
/// </summary>
public class CreateFacturaRequest
{
    [JsonPropertyName("fecha")]
    public DateTime Fecha { get; set; }

    [JsonPropertyName("monto")]
    public decimal Monto { get; set; }

    [JsonPropertyName("personaId")]
    public int PersonaId { get; set; }
}
