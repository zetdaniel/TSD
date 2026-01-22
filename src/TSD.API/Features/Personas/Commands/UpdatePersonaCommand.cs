using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Personas.Commands;

/// <summary>
/// Command para actualizar una persona existente.
/// </summary>
public record UpdatePersonaCommand(
    int Id,
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Identificacion
) : IRequest<ApiResponse<PersonaDto>>;
