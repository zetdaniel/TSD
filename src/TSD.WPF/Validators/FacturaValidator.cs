using FluentValidation;
using TSD.WPF.Models;

namespace TSD.WPF.Validators;

/// <summary>
/// Validador de FluentValidation para CreateFacturaRequest.
/// </summary>
public class CreateFacturaValidator : AbstractValidator<CreateFacturaRequest>
{
    public CreateFacturaValidator()
    {
        RuleFor(x => x.Fecha)
            .NotEmpty().WithMessage("La fecha es obligatoria")
            .LessThanOrEqualTo(DateTime.Now.AddDays(1)).WithMessage("La fecha no puede ser en el futuro");

        RuleFor(x => x.Monto)
            .GreaterThan(0).WithMessage("El monto debe ser mayor a 0")
            .LessThanOrEqualTo(999999999.99m).WithMessage("El monto excede el límite permitido");

        RuleFor(x => x.PersonaId)
            .GreaterThan(0).WithMessage("Debe seleccionar una persona");
    }
}
