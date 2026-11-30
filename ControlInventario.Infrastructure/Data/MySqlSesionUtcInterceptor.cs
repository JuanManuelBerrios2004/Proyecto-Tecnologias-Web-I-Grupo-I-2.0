using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ControlInventario.Infrastructure.Data
{
    public sealed class MySqlSesionUtcInterceptor : DbConnectionInterceptor
    {
        private const string EstablecerUtc = "SET SESSION time_zone = '+00:00'";

        public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
        {
            try
            {
                using var comando = connection.CreateCommand();
                comando.CommandText = EstablecerUtc;
                comando.ExecuteNonQuery();
            }
            catch
            {
                connection.Close();
                throw;
            }
        }

        public override async Task ConnectionOpenedAsync(
            DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
        {
            try
            {
                await using var comando = connection.CreateCommand();
                comando.CommandText = EstablecerUtc;
                await comando.ExecuteNonQueryAsync(cancellationToken);
            }
            catch
            {
                await connection.CloseAsync();
                throw;
            }
        }
    }
}
