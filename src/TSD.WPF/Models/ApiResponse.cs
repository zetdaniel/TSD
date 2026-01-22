using System.Text.Json.Serialization;

namespace TSD.WPF.Models;

/// <summary>
/// Respuesta genérica de la API.
/// </summary>
public class ApiResponse<T>
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public T? Data { get; set; }

    [JsonPropertyName("errors")]
    public IEnumerable<string>? Errors { get; set; }
}
