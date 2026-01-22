using MediatR;
using TSD.API.DTOs;

namespace TSD.API.Features.Personas.Commands;

/// <summary>
/// Command para eliminar una persona y sus facturas asociadas (cascade).
/// </summary>
public record DeletePersonaCommand(int Id) : IRequest<ApiResponse<bool>>;
