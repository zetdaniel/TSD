using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Personas.Queries;

/// <summary>
/// Query para obtener todas las personas.
/// </summary>
public record GetAllPersonasQuery : IRequest<ApiResponse<IEnumerable<PersonaDto>>>;
