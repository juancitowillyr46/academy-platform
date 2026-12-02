using System.Data.Common;
using System.Text.Json;
using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>
/// Barrera B5: al abrir cada conexión fija en la sesión de Postgres el usuario (<c>request.jwt.claims</c> y <c>request.jwt.claim.sub</c>, que lee <c>auth.uid()</c> según la versión de Supabase)
/// y la academia de la ruta (<c>app.tenant_id</c>); al cerrarla, los borra.
/// Riesgo que cubre: con el pool (y el pooler en session mode) la conexión física se reutiliza; un valor de sesión que
/// sobreviviera a la petición 1 lo heredaría la petición 2. Por eso se borra explícitamente (además del reset de Npgsql al devolverla)
/// y, ante un fallo al fijarlos, se borra y se propaga el error. Sin usuario o sin academia las políticas devuelven cero filas.
/// EF abre la conexión por comando o por transacción, así que cada apertura relee el contexto vigente.
/// </summary>
public sealed class RlsSessionInterceptor(ICurrentUser currentUser, ITenantContext tenantContext) : DbConnectionInterceptor
{
    private const string SetSql = "select set_config('request.jwt.claims', @claims, false), set_config('request.jwt.claim.sub', @sub, false), set_config('app.tenant_id', @tenant, false)";
    private const string ResetSql = "select set_config('request.jwt.claims', '', false), set_config('request.jwt.claim.sub', '', false), set_config('app.tenant_id', '', false)";

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        ArgumentNullException.ThrowIfNull(connection);
        try
        {
            using DbCommand command = CreateSetCommand(connection);
            command.ExecuteNonQuery();
        }
        catch
        {
            TryReset(connection);
            throw;
        }
    }

    public override async Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        try
        {
            await using DbCommand command = CreateSetCommand(connection);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            TryReset(connection);
            throw;
        }
    }

    public override InterceptionResult ConnectionClosing(DbConnection connection, ConnectionEventData eventData, InterceptionResult result)
    {
        ArgumentNullException.ThrowIfNull(connection);
        TryReset(connection);
        return result;
    }

    public override async ValueTask<InterceptionResult> ConnectionClosingAsync(DbConnection connection, ConnectionEventData eventData, InterceptionResult result)
    {
        ArgumentNullException.ThrowIfNull(connection);
        await TryResetAsync(connection).ConfigureAwait(false);
        return result;
    }

    private DbCommand CreateSetCommand(DbConnection connection)
    {
        DbCommand command = connection.CreateCommand();
        command.CommandText = SetSql;
        Guid? userId = currentUser.UserId;
        AddParameter(command, "claims", userId is null ? string.Empty : JsonSerializer.Serialize(new { sub = userId, role = "authenticated" }));
        AddParameter(command, "sub", userId?.ToString() ?? string.Empty); // el auth.uid() de algunas versiones de Supabase solo lee request.jwt.claim.sub
        AddParameter(command, "tenant", tenantContext.TenantId?.ToString() ?? string.Empty);
        return command;
    }

    private static void AddParameter(DbCommand command, string name, string value)
    {
        DbParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.DbType = System.Data.DbType.String;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }

    // Si la conexión está rota o en una transacción abortada el reset falla; el reset de Npgsql al devolverla al pool lo cubre.
    private static void TryReset(DbConnection connection)
    {
        if (connection.State != System.Data.ConnectionState.Open)
        {
            return;
        }

        try
        {
            using DbCommand command = connection.CreateCommand();
            command.CommandText = ResetSql;
            command.ExecuteNonQuery();
        }
        catch (DbException)
        {
        }
        catch (InvalidOperationException)
        {
        }
    }

    private static async Task TryResetAsync(DbConnection connection)
    {
        if (connection.State != System.Data.ConnectionState.Open)
        {
            return;
        }

        try
        {
            await using DbCommand command = connection.CreateCommand();
            command.CommandText = ResetSql;
            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
        catch (DbException)
        {
        }
        catch (InvalidOperationException)
        {
        }
    }
}
