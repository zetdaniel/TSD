using TSD.WPF.Models;

namespace TSD.WPF.Services;

/// <summary>
/// Interface del servicio para comunicación con la API REST.
/// </summary>
public interface IApiService
{
    // Personas
    Task<IEnumerable<Persona>> GetPersonasAsync(CancellationToken cancellationToken = default);
    Task<Persona?> GetPersonaByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Persona?> GetPersonaByIdentificationAsync(string identification, CancellationToken cancellationToken = default);
    Task<Persona> CreatePersonaAsync(CreatePersonaRequest request, CancellationToken cancellationToken = default);
    Task<Persona> UpdatePersonaAsync(int id, UpdatePersonaRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeletePersonaAsync(int id, CancellationToken cancellationToken = default);

    // Facturas
    Task<IEnumerable<Factura>> GetFacturasAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Factura>> GetFacturasByPersonaAsync(int personaId, CancellationToken cancellationToken = default);
    Task<Factura> CreateFacturaAsync(CreateFacturaRequest request, CancellationToken cancellationToken = default);

    // Health
    Task<bool> CheckHealthAsync(CancellationToken cancellationToken = default);
}
