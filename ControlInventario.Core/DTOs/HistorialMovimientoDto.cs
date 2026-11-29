namespace ControlInventario.Core.DTOs
{
    public class HistorialMovimientoFiltroDto
    {
        public DateOnly? FechaDesde { get; set; }
        public DateOnly? FechaHasta { get; set; }
        public string? TipoMovimiento { get; set; }
    }

    public class HistorialMovimientoDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = null!;
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = null!;
        public string TipoMovimiento { get; set; } = null!;
        public string Motivo { get; set; } = null!;
        public int Cantidad { get; set; }
        public string? Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }
    }

    public class HistorialMovimientoRespuestaDto
    {
        public string? Mensaje { get; set; }
        public IReadOnlyList<HistorialMovimientoDto> Datos { get; set; } = [];
    }
}
