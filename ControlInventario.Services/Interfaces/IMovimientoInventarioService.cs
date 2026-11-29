using ControlInventario.Core.DTOs;
using ControlInventario.Core.Entities;

namespace ControlInventario.Services.Interfaces
{
    public interface IMovimientoInventarioService
    {
        Task<MovimientoInventarioDto> RegistrarEntradaAsync(
            RegistrarEntradaDto entradaDto, int usuarioId);

        Task<MovimientoInventarioDto> RegistrarMovimientoAsync(
            CrearMovimientoDto movimientoDto, int usuarioId);

        Task<MovimientoInventario> RegistrarAsync(MovimientoInventario movimiento, int usuarioId);

        Task<HistorialMovimientoDto> ObtenerPorIdAsync(int id);

        Task<HistorialMovimientoRespuestaDto> ConsultarHistorialAsync(
            HistorialMovimientoFiltroDto filtro, CancellationToken cancellationToken);
    }
}