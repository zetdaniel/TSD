using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Personas.Queries;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Personas.Handlers;

/// <summary>
/// Handler para la query de obtener todas las personas.
/// </summary>
public class GetAllPersonasHandler : IRequestHandler<GetAllPersonasQuery, ApiResponse<IEnumerable<PersonaDto>>>
{
    private readonly IPersonaRepository _repository;
    private readonly ILogger<GetAllPersonasHandler> _logger;

    public GetAllPersonasHandler(
        IPersonaRepository repository,
        ILogger<GetAllPersonasHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ApiResponse<IEnumerable<PersonaDto>>> Handle(
        GetAllPersonasQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Obteniendo todas las personas");

            var personas = await _repository.GetAllAsync();

            var dtos = personas.Select(p => new PersonaDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                ApellidoPaterno = p.ApellidoPaterno,
                ApellidoMaterno = p.ApellidoMaterno,
                Identificacion = p.Identificacion,
                NombreCompleto = p.NombreCompleto
            });

            _logger.LogInformation("Se encontraron {Count} personas", personas.Count());

            return ApiResponse<IEnumerable<PersonaDto>>.Ok(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener personas");
            return ApiResponse<IEnumerable<PersonaDto>>.Fail($"Error al obtener personas: {ex.Message}");
        }
    }
}
