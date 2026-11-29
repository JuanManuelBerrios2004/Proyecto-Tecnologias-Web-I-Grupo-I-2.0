using System.Globalization;
using System.Net;
using System.Security.Claims;
using ControlInventario.Core.Exceptions;

namespace ControlInventario.Api.Security
{
    internal static class UsuarioAutenticado
    {
        internal static int ObtenerId(ClaimsPrincipal? usuario)
        {
            var identificadores = usuario?.Identities
                .Where(identity => identity.IsAuthenticated)
                .SelectMany(identity => identity.FindAll(ClaimTypes.NameIdentifier))
                .Select(claim => claim.Value)
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            if (identificadores is not { Length: 1 }
                || !int.TryParse(identificadores[0], NumberStyles.None, CultureInfo.InvariantCulture, out var id)
                || id <= 0)
            {
                throw new BusinessException(
                    "Se requiere una identidad de usuario autenticada válida.",
                    HttpStatusCode.Unauthorized);
            }

            return id;
        }
    }
}
