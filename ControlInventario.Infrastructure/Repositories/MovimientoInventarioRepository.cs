using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ControlInventario.Core.DTOs;
using ControlInventario.Core.Entities;
using ControlInventario.Core.Interfaces;
using ControlInventario.Infrastructure.Data;

namespace ControlInventario.Infrastructure.Repositories
{
    public class MovimientoInventarioRepository
        : BaseRepository<MovimientoInventario>,
          IMovimientoInventarioRepository
    {
        public MovimientoInventarioRepository(
            InventarioContext context)
            : base(context)
        {
        }

        private static readonly Expression<Func<MovimientoInventario, HistorialMovimientoDto>> ProyeccionHistorial =
            movimiento => new HistorialMovimientoDto
            {
                Id = movimiento.Id,
                ProductoId = movimiento.ProductoId,
                ProductoNombre = movimiento.Producto!.Nombre,
                UsuarioId = movimiento.UsuarioId,
                UsuarioNombre = movimiento.Usuario!.NombreCompleto,
                TipoMovimiento = movimiento.TipoMovimiento,
                Motivo = movimiento.Motivo,
                Cantidad = movimiento.Cantidad,
                Observaciones = movimiento.Observaciones,
                FechaRegistro = DateTime.SpecifyKind(movimiento.FechaRegistro, DateTimeKind.Utc)
            };

        public Task<HistorialMovimientoDto?> GetMovimientoByIdAsync(int id)
        {
            return Entity.AsNoTracking()
                .Where(movimiento => movimiento.Id == id)
                .Select(ProyeccionHistorial)
                .SingleOrDefaultAsync();
        }

        public async Task<IReadOnlyList<HistorialMovimientoDto>> ConsultarHistorialAsync(
            DateTime? desdeUtc, DateTime? hastaExclusivaUtc, string? tipoMovimiento,
            CancellationToken cancellationToken)
        {
            var consulta = Entity.AsNoTracking();

            if (desdeUtc.HasValue)
                consulta = consulta.Where(movimiento => movimiento.FechaRegistro >= desdeUtc.Value);

            if (hastaExclusivaUtc.HasValue)
                consulta = consulta.Where(movimiento => movimiento.FechaRegistro < hastaExclusivaUtc.Value);

            if (tipoMovimiento != null)
                consulta = consulta.Where(movimiento => movimiento.TipoMovimiento == tipoMovimiento);

            return await consulta.OrderByDescending(movimiento => movimiento.FechaRegistro)
                .ThenByDescending(movimiento => movimiento.Id)
                .Select(ProyeccionHistorial)
                .ToListAsync(cancellationToken);
        }

        public async Task<ResultadoRegistroMovimiento>
            RegistrarMovimientoAsync(
                MovimientoInventario movimiento)
        {
            await using var transaccion =
                await Context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted);

            try
            {
                var producto = await Context.Productos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.Id == movimiento.ProductoId);

                if (producto == null)
                {
                    await transaccion.RollbackAsync();

                    return ResultadoRegistroMovimiento.Rechazado(
                        MotivoRechazoMovimiento.ProductoNoEncontrado);
                }

                if (!producto.Activo)
                {
                    await transaccion.RollbackAsync();

                    return ResultadoRegistroMovimiento.Rechazado(
                        MotivoRechazoMovimiento.ProductoInactivo,
                        producto.StockActual);
                }

                var existeUsuario = await Context.Usuarios
                    .AsNoTracking()
                    .AnyAsync(
                        x => x.Id == movimiento.UsuarioId);

                if (!existeUsuario)
                {
                    await transaccion.RollbackAsync();

                    return ResultadoRegistroMovimiento.Rechazado(
                        MotivoRechazoMovimiento.UsuarioNoEncontrado);
                }

                bool esEntrada = string.Equals(
                    movimiento.TipoMovimiento,
                    "ENTRADA",
                    StringComparison.OrdinalIgnoreCase);

                int filasAfectadas;

                if (esEntrada)
                {
                    filasAfectadas =
                        await Context.Database
                            .ExecuteSqlInterpolatedAsync($@"
                                UPDATE productos
                                SET stock_actual =
                                    stock_actual + {movimiento.Cantidad}
                                WHERE id = {movimiento.ProductoId}
                                AND activo = 1
                            ");
                }
                else
                {
                    filasAfectadas =
                        await Context.Database
                            .ExecuteSqlInterpolatedAsync($@"
                                UPDATE productos
                                SET stock_actual =
                                    stock_actual - {movimiento.Cantidad}
                                WHERE id = {movimiento.ProductoId}
                                AND activo = 1
                                AND stock_actual >= {movimiento.Cantidad}
                            ");
                }

                if (filasAfectadas == 0)
                {
                    await transaccion.RollbackAsync();

                    var productoActual =
                        await Context.Productos
                            .AsNoTracking()
                            .FirstOrDefaultAsync(
                                x => x.Id == movimiento.ProductoId);

                    if (productoActual == null)
                    {
                        return ResultadoRegistroMovimiento.Rechazado(
                            MotivoRechazoMovimiento.ProductoNoEncontrado);
                    }

                    if (!productoActual.Activo)
                    {
                        return ResultadoRegistroMovimiento.Rechazado(
                            MotivoRechazoMovimiento.ProductoInactivo,
                            productoActual.StockActual);
                    }

                    return ResultadoRegistroMovimiento.Rechazado(
                        MotivoRechazoMovimiento.StockInsuficiente,
                        productoActual.StockActual);
                }

                await Context.MovimientosInventario
                    .AddAsync(movimiento);

                await Context.SaveChangesAsync();

                int stockResultante =
                    await Context.Productos
                        .AsNoTracking()
                        .Where(
                            x => x.Id == movimiento.ProductoId)
                        .Select(
                            x => x.StockActual)
                        .FirstAsync();

                await transaccion.CommitAsync();

                return ResultadoRegistroMovimiento.Exito(
                    stockResultante);
            }
            catch
            {
                await transaccion.RollbackAsync();

                throw;
            }
        }
    }
}