using ControlInventario.Core.DTOs;
using ControlInventario.Core.Entities;

namespace ControlInventario.Services.Reglas
{
    internal static class ReglasMovimiento
    {
        internal const string Entrada = "ENTRADA";
        internal const string Salida = "SALIDA";
        internal const string CompraProveedor = "COMPRA_PROVEEDOR";
        internal const int LongitudMaximaObservacion = 255;
        internal const string MensajeMotivo = "Una entrada requiere COMPRA_PROVEEDOR y una salida requiere VENTA o MERMA_DETERIORO.";

        internal static string Normalizar(string? valor) => valor?.Trim().ToUpperInvariant() ?? string.Empty;

        internal static bool TipoValido(string? tipo) =>
            MovimientoInventario.TiposMovimientoPermitidos.Contains(Normalizar(tipo));

        internal static bool MotivoValido(string? tipo, string? motivo) =>
            Normalizar(tipo) switch
            {
                Entrada => Normalizar(motivo) == CompraProveedor,
                Salida => MotivosSalida.Permitidos.Contains(Normalizar(motivo)),
                _ => false
            };
    }
}
