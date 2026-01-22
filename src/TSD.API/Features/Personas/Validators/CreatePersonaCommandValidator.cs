using FluentValidation;
using TSD.API.Features.Personas.Commands;

namespace TSD.API.Features.Personas.Validators;

/// <summary>
/// Validador para el comando de creación de persona usando FluentValidation.
/// </summary>
public class CreatePersonaCommandValidator : AbstractValidator<CreatePersonaCommand>
{
    public CreatePersonaCommandValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MinimumLength(2).WithMessage("El nombre debe tener al menos 2 caracteres")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

        RuleFor(x => x.ApellidoPaterno)
            .NotEmpty().WithMessage("El apellido paterno es obligatorio")
            .MinimumLength(2).WithMessage("El apellido paterno debe tener al menos 2 caracteres")
            .MaximumLength(100).WithMessage("El apellido paterno no puede exceder 100 caracteres");

        RuleFor(x => x.ApellidoMaterno)
            .MaximumLength(100).WithMessage("El apellido materno no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.ApellidoMaterno));

        RuleFor(x => x.Identificacion)
            .NotEmpty().WithMessage("La identificación es obligatoria")
            .MaximumLength(50).WithMessage("La identificación no puede exceder 50 caracteres");
    }
}
