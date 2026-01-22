using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Personas.Queries;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Personas.Handlers;

/// <summary>
/// Handler para la query de obtener persona por ID.
/// </summary>
public class GetPersonaByIdHandler : IRequestHandler<GetPersonaByIdQuery, ApiResponse<PersonaDto>>
{
    private readonly IPersonaRepository _repository;
    private readonly ILogger<GetPersonaByIdHandler> _logger;

    public GetPersonaByIdHandler(
        IPersonaRepository repository,
        ILogger<GetPersonaByIdHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ApiResponse<PersonaDto>> Handle(
        GetPersonaByIdQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Buscando persona con ID: {Id}", request.Id);

            var persona = await _repository.GetByIdAsync(request.Id);

            if (persona == null)
            {
                _logger.LogWarning("Persona no encontrada con ID: {Id}", request.Id);
                return ApiResponse<PersonaDto>.Fail("Persona no encontrada");
            }

            var dto = new PersonaDto
            {
                Id = persona.Id,
                Nombre = persona.Nombre,
                ApellidoPaterno = persona.ApellidoPaterno,
                ApellidoMaterno = persona.ApellidoMaterno,
                Identificacion = persona.Identificacion,
                NombreCompleto = persona.NombreCompleto
            };

            return ApiResponse<PersonaDto>.Ok(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar persona con ID: {Id}", request.Id);
            return ApiResponse<PersonaDto>.Fail($"Error al buscar persona: {ex.Message}");
        }
    }
}
