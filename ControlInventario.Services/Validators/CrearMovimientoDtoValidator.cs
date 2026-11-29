using FluentValidation;
using ControlInventario.Core.DTOs;
using ControlInventario.Services.Reglas;

namespace ControlInventario.Services.Validators
{
    public class CrearMovimientoDtoValidator : AbstractValidator<CrearMovimientoDto>
    {
        public CrearMovimientoDtoValidator()
        {
            RuleFor(x => x.ProductoId)
                .GreaterThan(0).WithMessage("El ID de producto es obligatorio y debe ser mayor que cero.");

            RuleFor(x => x.TipoMovimiento)
                .Must(ReglasMovimiento.TipoValido)
                .WithMessage("El tipo de movimiento debe ser ENTRADA o SALIDA.");

            RuleFor(x => x.Motivo)
                .Must((dto, motivo) => ReglasMovimiento.MotivoValido(dto.TipoMovimiento, motivo))
                .WithMessage(ReglasMovimiento.MensajeMotivo)
                .When(dto => ReglasMovimiento.TipoValido(dto.TipoMovimiento));

            RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor que cero.");

            RuleFor(x => x.Observacion)
                .MaximumLength(ReglasMovimiento.LongitudMaximaObservacion)
                .WithMessage("La observación no puede superar los 255 caracteres.");
        }
    }
}
