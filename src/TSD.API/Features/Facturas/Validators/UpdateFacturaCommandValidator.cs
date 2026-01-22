using FluentValidation;
using TSD.API.Features.Facturas.Commands;

namespace TSD.API.Features.Facturas.Validators;

/// <summary>
/// Validador para el comando de actualización de factura usando FluentValidation.
/// </summary>
public class UpdateFacturaCommandValidator : AbstractValidator<UpdateFacturaCommand>
{
    public UpdateFacturaCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID debe ser mayor a 0");

        RuleFor(x => x.Fecha)
            .NotEmpty().WithMessage("La fecha es obligatoria")
            .LessThanOrEqualTo(DateTime.Now.AddDays(1))
            .WithMessage("La fecha no puede ser mayor a mañana");

        RuleFor(x => x.Monto)
            .GreaterThan(0).WithMessage("El monto debe ser mayor a 0")
            .LessThanOrEqualTo(99999999.99m).WithMessage("El monto excede el límite permitido");

        RuleFor(x => x.PersonaId)
            .GreaterThan(0).WithMessage("Debe seleccionar una persona válida");
    }
}
