using ControlInventario.Core.Security;
using Microsoft.Extensions.Options;

namespace ControlInventario.Services.Services
{
    public sealed class SesionesJwt
    {
        private sealed record Sesion(int UsuarioId, DateTimeOffset ValidaHasta, DateTimeOffset UltimaActividad);

        private readonly Dictionary<string, Sesion> _sesiones = new(StringComparer.Ordinal);
        private readonly object _sincronizacion = new();
        private readonly TimeProvider _reloj;
        private readonly TimeSpan _limiteInactividad;
        private DateTimeOffset _proximaLimpieza;

        public SesionesJwt(TimeProvider reloj, IOptions<JwtSettings> options)
        {
            _reloj = reloj;
            _limiteInactividad = TimeSpan.FromMinutes(options.Value.InactivityMinutes);
        }

        public void Abrir(string jti, int usuarioId, DateTime expiracionUtc)
        {
            lock (_sincronizacion)
            {
                var ahora = _reloj.GetUtcNow();
                Limpiar(ahora);
                _sesiones.Add(jti, new Sesion(usuarioId, expiracionUtc + JwtSettings.ToleranciaReloj, ahora));
            }
        }

        public bool RegistrarActividad(string jti, int usuarioId)
        {
            lock (_sincronizacion)
            {
                var ahora = _reloj.GetUtcNow();
                Limpiar(ahora);
                if (!_sesiones.TryGetValue(jti, out var sesion) || sesion.UsuarioId != usuarioId)
                    return false;

                if (Caducada(sesion, ahora))
                {
                    _sesiones.Remove(jti);
                    return false;
                }

                _sesiones[jti] = sesion with { UltimaActividad = ahora };
                return true;
            }
        }

        public void Revocar(string jti)
        {
            lock (_sincronizacion)
            {
                _sesiones.Remove(jti);
            }
        }

        private bool Caducada(Sesion sesion, DateTimeOffset ahora) =>
            ahora >= sesion.ValidaHasta || ahora - sesion.UltimaActividad >= _limiteInactividad;

        private void Limpiar(DateTimeOffset ahora)
        {
            if (ahora < _proximaLimpieza)
                return;

            foreach (var jti in _sesiones.Where(par => Caducada(par.Value, ahora)).Select(par => par.Key).ToArray())
                _sesiones.Remove(jti);

            _proximaLimpieza = ahora.AddMinutes(1);
        }
    }
}
