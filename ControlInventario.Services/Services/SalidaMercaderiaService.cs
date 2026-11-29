using System.Net;
using ControlInventario.Core.Entities;
using ControlInventario.Core.Exceptions;
using ControlInventario.Core.Interfaces;
using ControlInventario.Services.Interfaces;
using ControlInventario.Services.Reglas;

namespace ControlInventario.Services.Services
{
    /// CU-04: Registrar Salida de Mercadería.
 
    public class SalidaMercaderiaService : ISalidaMercaderiaService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly IMovimientoInventarioService _movimientoService;

        public SalidaMercaderiaService(
            IProductoRepository productoRepository,
            IMovimientoInventarioService movimientoService)
        {
            _productoRepository = productoRepository;
            _movimientoService = movimientoService;
        }

        public async Task<Producto> ObtenerProductoParaSalidaAsync(int productoId)
        {
            if (productoId <= 0)
                throw new BusinessException("El ID del producto debe ser mayor que cero.");

            var producto = await _productoRepository.GetProductoByIdAsync(productoId);

            if (producto == null)
                throw new BusinessException("Producto no encontrado.", HttpStatusCode.NotFound);

            // RN-08: un producto desactivado no admite movimientos.
            if (!producto.Activo)
                throw new BusinessException("El producto está desactivado; no admite salidas de mercadería.");

            // Precondición del CU-04: el producto debe tener stock registrado mayor a cero.
            if (producto.StockActual <= 0)
                throw new BusinessException(
                    "El producto no cuenta con stock disponible para registrar una salida.",
                    HttpStatusCode.Conflict,
                    new { stockDisponible = producto.StockActual });

            return producto;
        }

        public Task<MovimientoInventario> RegistrarSalidaAsync(MovimientoInventario salida, int usuarioId)
        {
            salida.TipoMovimiento = ReglasMovimiento.Salida;
            return _movimientoService.RegistrarAsync(salida, usuarioId);
        }
    }
}
