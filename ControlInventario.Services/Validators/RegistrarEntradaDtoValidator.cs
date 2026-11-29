using ControlInventario.Core.DTOs;
using FluentValidation;
using ControlInventario.Services.Reglas;

namespace ControlInventario.Services.Validators
{
    public class RegistrarEntradaDtoValidator
        : AbstractValidator<RegistrarEntradaDto>
    {
        public RegistrarEntradaDtoValidator()
        {
            RuleFor(x => x.ProductoId)
                .GreaterThan(0)
                .WithMessage("El ID del producto debe ser mayor que cero.");

            RuleFor(x => x.Cantidad)
                .GreaterThan(0)
                .WithMessage("La cantidad ingresada debe ser un valor entero positivo mayor a cero.");

            RuleFor(x => x.Observacion)
                .MaximumLength(ReglasMovimiento.LongitudMaximaObservacion)
                .WithMessage("La observación no puede superar los 255 caracteres.");
        }
    }
}