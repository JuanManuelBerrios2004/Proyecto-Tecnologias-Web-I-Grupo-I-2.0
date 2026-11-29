using ControlInventario.Core.DTOs;
using ControlInventario.Services.Reglas;
using FluentValidation;

namespace ControlInventario.Services.Validators
{
    public class HistorialMovimientoFiltroDtoValidator : AbstractValidator<HistorialMovimientoFiltroDto>
    {
        public HistorialMovimientoFiltroDtoValidator()
        {
            RuleFor(x => x.FechaHasta)
                .Must((filtro, hasta) => !filtro.FechaDesde.HasValue || !hasta.HasValue || hasta >= filtro.FechaDesde)
                .WithMessage("La fecha hasta debe ser igual o posterior a la fecha desde.");

            RuleFor(x => x.TipoMovimiento)
                .Must(tipo => tipo == null || ReglasMovimiento.TipoValido(tipo))
                .WithMessage("El tipo de movimiento debe ser ENTRADA o SALIDA.");
        }
    }
}
