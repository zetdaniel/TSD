using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Personas.Commands;

/// <summary>
/// Command para crear una nueva persona.
/// Implementa el patrón CQRS con MediatR.
/// </summary>
public record CreatePersonaCommand(
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Identificacion
) : IRequest<ApiResponse<PersonaDto>>;
