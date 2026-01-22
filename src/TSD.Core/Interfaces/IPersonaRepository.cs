using TSD.Core.Entities;

namespace TSD.Core.Interfaces;

/// <summary>
/// Repository Pattern - Componente encargado de la interacción 
/// del datasource para obtener y reconstruir los datos de las personas.
/// </summary>
public interface IPersonaRepository
{
    /// <summary>
    /// Obtiene todas las personas.
    /// </summary>
    Task<IEnumerable<Persona>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una persona por su ID.
    /// </summary>
    Task<Persona?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca una persona por su identificación.
    /// </summary>
    Task<Persona?> FindByIdentificationAsync(string identification, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca personas por nombre (parcial).
    /// </summary>
    Task<IEnumerable<Persona>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Agrega una nueva persona.
    /// </summary>
    Task<Persona> AddAsync(Persona persona, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza una persona existente.
    /// </summary>
    Task<Persona> UpdateAsync(Persona persona, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una persona por su ID.
    /// </summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si existe una persona con el ID especificado.
    /// </summary>
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si existe una persona con la identificación especificada.
    /// </summary>
    Task<bool> ExistsByIdentificationAsync(string identification, CancellationToken cancellationToken = default);
}
