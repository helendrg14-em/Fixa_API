using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Fixa.Api.Datos;

public sealed class ZonaHorariaBolivia : DbConnectionInterceptor
{
    private const string Fijar = "SET TIME ZONE 'America/La_Paz'";

    public override void ConnectionOpened(DbConnection conexion, ConnectionEndEventData datos)
    {
        using var comando = conexion.CreateCommand();
        comando.CommandText = Fijar;
        comando.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(DbConnection conexion, ConnectionEndEventData datos, CancellationToken cancelacion = default)
    {
        await using var comando = conexion.CreateCommand();
        comando.CommandText = Fijar;
        await comando.ExecuteNonQueryAsync(cancelacion);
    }
}
