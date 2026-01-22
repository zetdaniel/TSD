using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TSD.WPF.Models;

namespace TSD.WPF.Services;

/// <summary>
/// Implementación del servicio para comunicación con la API REST.
/// </summary>
public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiService(HttpClient httpClient, ILogger<ApiService>? logger = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? NullLogger<ApiService>.Instance;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Configurar base address si no está configurado
        if (_httpClient.BaseAddress == null)
        {
            _httpClient.BaseAddress = new Uri("http://localhost:5000/");
        }
    }

    #region Personas

    public async Task<IEnumerable<Persona>> GetPersonasAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Obteniendo lista de personas");
        
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<IEnumerable<Persona>>>(
                "api/directorio", _jsonOptions, cancellationToken);

            if (response?.Success == true && response.Data != null)
            {
                _logger.LogInformation("Se obtuvieron {Count} personas", response.Data.Count());
                return response.Data;
            }

            _logger.LogWarning("Respuesta de API no exitosa: {Message}", response?.Message);
            return Enumerable.Empty<Persona>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener personas");
            throw;
        }
    }

    public async Task<Persona?> GetPersonaByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Obteniendo persona con ID: {Id}", id);
        
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<Persona>>(
                $"api/directorio/{id}", _jsonOptions, cancellationToken);

            return response?.Success == true ? response.Data : null;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogWarning("Persona con ID {Id} no encontrada", id);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener persona {Id}", id);
            throw;
        }
    }

    public async Task<Persona?> GetPersonaByIdentificationAsync(string identification, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Buscando persona con identificación: {Identification}", identification);
        
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<Persona>>(
                $"api/directorio/identificacion/{Uri.EscapeDataString(identification)}", _jsonOptions, cancellationToken);

            return response?.Success == true ? response.Data : null;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar persona por identificación");
            throw;
        }
    }

    public async Task<Persona> CreatePersonaAsync(CreatePersonaRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creando persona: {Nombre} {ApellidoPaterno}", request.Nombre, request.ApellidoPaterno);
        
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await _httpClient.PostAsync("api/directorio", content, cancellationToken);
            var responseContent = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorResponse = JsonSerializer.Deserialize<ApiResponse<Persona>>(responseContent, _jsonOptions);
                throw new InvalidOperationException(errorResponse?.Message ?? "Error al crear persona");
            }

            var response = JsonSerializer.Deserialize<ApiResponse<Persona>>(responseContent, _jsonOptions);
            
            if (response?.Success == true && response.Data != null)
            {
                _logger.LogInformation("Persona creada con ID: {Id}", response.Data.Id);
                return response.Data;
            }

            throw new InvalidOperationException(response?.Message ?? "Error desconocido al crear persona");
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Error al crear persona");
            throw;
        }
    }

    public async Task<Persona> UpdatePersonaAsync(int id, UpdatePersonaRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Actualizando persona ID: {Id}", id);
        
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await _httpClient.PutAsync($"api/directorio/{id}", content, cancellationToken);
            var responseContent = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorResponse = JsonSerializer.Deserialize<ApiResponse<Persona>>(responseContent, _jsonOptions);
                throw new InvalidOperationException(errorResponse?.Message ?? "Error al actualizar persona");
            }

            var response = JsonSerializer.Deserialize<ApiResponse<Persona>>(responseContent, _jsonOptions);
            
            if (response?.Success == true && response.Data != null)
            {
                _logger.LogInformation("Persona actualizada");
                return response.Data;
            }

            throw new InvalidOperationException(response?.Message ?? "Error desconocido al actualizar persona");
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Error al actualizar persona");
            throw;
        }
    }

    public async Task<bool> DeletePersonaAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Eliminando persona ID: {Id}", id);
        
        try
        {
            var httpResponse = await _httpClient.DeleteAsync($"api/directorio/{id}", cancellationToken);
            
            if (httpResponse.IsSuccessStatusCode)
            {
                _logger.LogInformation("Persona eliminada exitosamente");
                return true;
            }

            if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Persona no encontrada para eliminar");
                return false;
            }

            var responseContent = await httpResponse.Content.ReadAsStringAsync(cancellationToken);
            var errorResponse = JsonSerializer.Deserialize<ApiResponse<bool>>(responseContent, _jsonOptions);
            throw new InvalidOperationException(errorResponse?.Message ?? "Error al eliminar persona");
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Error al eliminar persona");
            throw;
        }
    }

    #endregion

    #region Facturas

    public async Task<IEnumerable<Factura>> GetFacturasAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Obteniendo lista de facturas");
        
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<IEnumerable<Factura>>>(
                "api/ventas", _jsonOptions, cancellationToken);

            return response?.Success == true && response.Data != null 
                ? response.Data 
                : Enumerable.Empty<Factura>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener facturas");
            throw;
        }
    }

    public async Task<IEnumerable<Factura>> GetFacturasByPersonaAsync(int personaId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Obteniendo facturas de persona ID: {PersonaId}", personaId);
        
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<IEnumerable<Factura>>>(
                $"api/ventas/persona/{personaId}", _jsonOptions, cancellationToken);

            return response?.Success == true && response.Data != null 
                ? response.Data 
                : Enumerable.Empty<Factura>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener facturas de persona");
            throw;
        }
    }

    public async Task<Factura> CreateFacturaAsync(CreateFacturaRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creando factura para persona ID: {PersonaId}", request.PersonaId);
        
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await _httpClient.PostAsync("api/ventas", content, cancellationToken);
            var responseContent = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorResponse = JsonSerializer.Deserialize<ApiResponse<Factura>>(responseContent, _jsonOptions);
                throw new InvalidOperationException(errorResponse?.Message ?? "Error al crear factura");
            }

            var response = JsonSerializer.Deserialize<ApiResponse<Factura>>(responseContent, _jsonOptions);
            
            if (response?.Success == true && response.Data != null)
            {
                _logger.LogInformation("Factura creada con ID: {Id}", response.Data.Id);
                return response.Data;
            }

            throw new InvalidOperationException(response?.Message ?? "Error desconocido al crear factura");
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Error al crear factura");
            throw;
        }
    }

    #endregion

    #region Health

    public async Task<bool> CheckHealthAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("health", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    #endregion
}
