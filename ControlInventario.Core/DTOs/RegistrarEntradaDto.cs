using System;
using System.Collections.Generic;
using System.Text;

namespace ControlInventario.Core.DTOs
{
    public class RegistrarEntradaDto
    {
        public int ProductoId { get; set; }

        // Compatibilidad con clientes existentes. La API obtiene el responsable del JWT.
        public int UsuarioId { get; set; }

        public int Cantidad { get; set; }

        public string? Observacion { get; set; }
    }

    public record RegistrarEntradaRespuestaDto(
        string Message,
        int MovimientoId,
        int ProductoId,
        int UsuarioId,
        string TipoMovimiento,
        string Motivo,
        int CantidadIngresada,
        int StockResultante,
        string? Observaciones,
        DateTime FechaRegistro);
}