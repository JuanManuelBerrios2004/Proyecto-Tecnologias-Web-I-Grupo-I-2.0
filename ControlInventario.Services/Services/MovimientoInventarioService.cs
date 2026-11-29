using System.Net;
using AutoMapper;
using ControlInventario.Core.DTOs;
using ControlInventario.Core.Entities;
using ControlInventario.Core.Exceptions;
using ControlInventario.Core.Interfaces;
using ControlInventario.Services.Interfaces;
using ControlInventario.Services.Reglas;

namespace ControlInventario.Services.Services
{
    public class MovimientoInventarioService : IMovimientoInventarioService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MovimientoInventarioService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<MovimientoInventarioDto> RegistrarEntradaAsync(RegistrarEntradaDto dto, int usuarioId)
        {
            var movimiento = new MovimientoInventario
            {
                ProductoId = dto.ProductoId,
                TipoMovimiento = ReglasMovimiento.Entrada,
                Motivo = ReglasMovimiento.CompraProveedor,
                Cantidad = dto.Cantidad,
                Observaciones = dto.Observacion
            };

            return _mapper.Map<MovimientoInventarioDto>(await RegistrarAsync(movimiento, usuarioId));
        }

        public async Task<MovimientoInventarioDto> RegistrarMovimientoAsync(CrearMovimientoDto dto, int usuarioId)
        {
            var movimiento = new MovimientoInventario
            {
                ProductoId = dto.ProductoId,
                TipoMovimiento = dto.TipoMovimiento,
                Motivo = dto.Motivo,
                Cantidad = dto.Cantidad,
                Observaciones = dto.Observacion
            };

            return _mapper.Map<MovimientoInventarioDto>(await RegistrarAsync(movimiento, usuarioId));
        }

        public async Task<MovimientoInventario> RegistrarAsync(MovimientoInventario movimiento, int usuarioId)
        {
            if (usuarioId <= 0)
                throw new BusinessException("Se requiere una identidad de usuario autenticada válida.", HttpStatusCode.Unauthorized);

            if (movimiento.ProductoId <= 0 || movimiento.Cantidad <= 0)
                throw new BusinessException("El ID del producto y la cantidad deben ser mayores que cero.");

            if (!ReglasMovimiento.MotivoValido(movimiento.TipoMovimiento, movimiento.Motivo))
                throw new BusinessException(ReglasMovimiento.MensajeMotivo);

            if (movimiento.Observaciones?.Length > ReglasMovimiento.LongitudMaximaObservacion)
                throw new BusinessException("La observación no puede superar los 255 caracteres.");

            movimiento.UsuarioId = usuarioId;
            movimiento.TipoMovimiento = ReglasMovimiento.Normalizar(movimiento.TipoMovimiento);
            movimiento.Motivo = ReglasMovimiento.Normalizar(movimiento.Motivo);
            movimiento.FechaRegistro = DateTime.UtcNow;

            var resultado = await _unitOfWork.MovimientoInventarioRepository.RegistrarMovimientoAsync(movimiento);
            if (!resultado.Registrado)
                throw CrearRechazo(resultado, movimiento.Cantidad);

            movimiento.StockResultante = resultado.StockResultante;
            return movimiento;
        }

        public async Task<HistorialMovimientoDto> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new BusinessException("El ID debe ser mayor que cero.");

            return await _unitOfWork.MovimientoInventarioRepository.GetMovimientoByIdAsync(id)
                ?? throw new BusinessException("Movimiento no encontrado.", HttpStatusCode.NotFound);
        }

        public async Task<HistorialMovimientoRespuestaDto> ConsultarHistorialAsync(
            HistorialMovimientoFiltroDto filtro, CancellationToken cancellationToken)
        {
            var desde = filtro.FechaDesde?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var hasta = filtro.FechaHasta is { } fechaHasta && fechaHasta < DateOnly.MaxValue
                ? fechaHasta.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
                : (DateTime?)null;
            var tipo = filtro.TipoMovimiento == null ? null : ReglasMovimiento.Normalizar(filtro.TipoMovimiento);

            var movimientos = await _unitOfWork.MovimientoInventarioRepository.ConsultarHistorialAsync(
                desde, hasta, tipo, cancellationToken);

            return new HistorialMovimientoRespuestaDto
            {
                Datos = movimientos,
                Mensaje = movimientos.Count == 0
                    ? "No existen movimientos registrados para el periodo seleccionado"
                    : null
            };
        }

        private static BusinessException CrearRechazo(ResultadoRegistroMovimiento resultado, int cantidad)
        {
            return resultado.Motivo switch
            {
                MotivoRechazoMovimiento.ProductoNoEncontrado =>
                    new BusinessException("Producto no encontrado.", HttpStatusCode.NotFound),
                MotivoRechazoMovimiento.UsuarioNoEncontrado =>
                    new BusinessException("Usuario no encontrado.", HttpStatusCode.NotFound),
                MotivoRechazoMovimiento.ProductoInactivo =>
                    new BusinessException("El producto está desactivado y no admite movimientos de inventario."),
                MotivoRechazoMovimiento.StockInsuficiente =>
                    new BusinessException(
                        $"Stock insuficiente. Solo quedan {resultado.StockDisponible} unidades disponibles",
                        HttpStatusCode.Conflict,
                        new { cantidadSolicitada = cantidad, stockDisponible = resultado.StockDisponible }),
                _ => new BusinessException("No fue posible registrar el movimiento de inventario.")
            };
        }
    }
}
