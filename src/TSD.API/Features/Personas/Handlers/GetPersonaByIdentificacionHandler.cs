using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Personas.Queries;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Personas.Handlers;

/// <summary>
/// Handler para la query de obtener persona por identificación.
/// </summary>
public class GetPersonaByIdentificacionHandler : IRequestHandler<GetPersonaByIdentificacionQuery, ApiResponse<PersonaDto>>
{
    private readonly IPersonaRepository _repository;
    private readonly ILogger<GetPersonaByIdentificacionHandler> _logger;

    public GetPersonaByIdentificacionHandler(
        IPersonaRepository repository,
        ILogger<GetPersonaByIdentificacionHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ApiResponse<PersonaDto>> Handle(
        GetPersonaByIdentificacionQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Buscando persona con identificación: {Identificacion}",
                request.Identificacion);

            var persona = await _repository.FindByIdentificationAsync(request.Identificacion, cancellationToken);

            if (persona == null)
            {
                _logger.LogWarning(
                    "Persona no encontrada con identificación: {Identificacion}",
                    request.Identificacion);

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
            _logger.LogError(
                ex,
                "Error al buscar persona con identificación: {Identificacion}",
                request.Identificacion);

            return ApiResponse<PersonaDto>.Fail($"Error al buscar persona: {ex.Message}");
        }
    }
}
