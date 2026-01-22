using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Personas.Queries;

/// <summary>
/// Query para obtener una persona por su identificación única.
/// </summary>
public record GetPersonaByIdentificacionQuery(string Identificacion) : IRequest<ApiResponse<PersonaDto>>;
