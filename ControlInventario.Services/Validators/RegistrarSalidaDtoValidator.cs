using FluentValidation;
using ControlInventario.Core.DTOs;
using ControlInventario.Services.Reglas;

namespace ControlInventario.Services.Validators
{
    public class RegistrarSalidaDtoValidator : AbstractValidator<RegistrarSalidaDto>
    {
        public RegistrarSalidaDtoValidator()
        {
            RuleFor(x => x.ProductoId)
                .GreaterThan(0).WithMessage("El ID de producto es obligatorio y debe ser mayor que cero.");

            RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad a retirar debe ser mayor que cero.");

            RuleFor(x => x.Motivo)
                .Must(motivo => ReglasMovimiento.MotivoValido(ReglasMovimiento.Salida, motivo))
                .WithMessage("El motivo debe ser VENTA o MERMA_DETERIORO.");

            RuleFor(x => x.Observacion)
                .MaximumLength(ReglasMovimiento.LongitudMaximaObservacion)
                .WithMessage("La observación no puede exceder los 255 caracteres.");
        }
    }
}
