using MediatR;
using Microsoft.Extensions.Logging;
using TSD.API.DTOs;
using TSD.API.Features.Personas.Commands;
using TSD.Core.Entities;
using TSD.Core.Interfaces;

namespace TSD.API.Features.Personas.Handlers;

/// <summary>
/// Handler para el comando de creación de persona.
/// Implementa la lógica de negocio para crear una nueva persona.
/// </summary>
public class CreatePersonaHandler : IRequestHandler<CreatePersonaCommand, ApiResponse<PersonaDto>>
{
    private readonly IPersonaRepository _repository;
    private readonly ILogger<CreatePersonaHandler> _logger;

    public CreatePersonaHandler(
        IPersonaRepository repository,
        ILogger<CreatePersonaHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ApiResponse<PersonaDto>> Handle(
        CreatePersonaCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Creando nueva persona con identificación: {Identificacion}",
                request.Identificacion);

            // Verificar si ya existe una persona con la misma identificación
            var existente = await _repository.FindByIdentificationAsync(request.Identificacion, cancellationToken);
            if (existente != null)
            {
                _logger.LogWarning(
                    "Ya existe una persona con identificación: {Identificacion}",
                    request.Identificacion);

                return ApiResponse<PersonaDto>.Fail(
                    $"Ya existe una persona con la identificación '{request.Identificacion}'");
            }

            var persona = new Persona
            {
                Nombre = request.Nombre,
                ApellidoPaterno = request.ApellidoPaterno,
                ApellidoMaterno = request.ApellidoMaterno,
                Identificacion = request.Identificacion
            };

            var created = await _repository.AddAsync(persona, cancellationToken);

            _logger.LogInformation(
                "Persona creada exitosamente con ID: {Id}",
                created.Id);

            var dto = new PersonaDto
            {
                Id = created.Id,
                Nombre = created.Nombre,
                ApellidoPaterno = created.ApellidoPaterno,
                ApellidoMaterno = created.ApellidoMaterno,
                Identificacion = created.Identificacion,
                NombreCompleto = created.NombreCompleto
            };

            return ApiResponse<PersonaDto>.Ok(dto, "Persona creada exitosamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear persona");
            return ApiResponse<PersonaDto>.Fail($"Error al crear persona: {ex.Message}");
        }
    }
}
