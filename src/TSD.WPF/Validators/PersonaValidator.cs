using FluentValidation;
using TSD.WPF.Models;

namespace TSD.WPF.Validators;

/// <summary>
/// Validador de FluentValidation para CreatePersonaRequest.
/// </summary>
public class CreatePersonaValidator : AbstractValidator<CreatePersonaRequest>
{
    public CreatePersonaValidator()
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

/// <summary>
/// Validador de FluentValidation para UpdatePersonaRequest.
/// </summary>
public class UpdatePersonaValidator : AbstractValidator<UpdatePersonaRequest>
{
    public UpdatePersonaValidator()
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
