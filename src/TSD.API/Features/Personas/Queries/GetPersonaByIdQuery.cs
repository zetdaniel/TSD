using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Personas.Queries;

/// <summary>
/// Query para obtener una persona por su ID.
/// </summary>
public record GetPersonaByIdQuery(int Id) : IRequest<ApiResponse<PersonaDto>>;
