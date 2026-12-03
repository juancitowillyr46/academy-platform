using System.Data.Common;
using System.Text.Json;
using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>
/// Barrier B5: when a connection opens it sets in the Postgres session the user (<c>request.jwt.claims</c> and <c>request.jwt.claim.sub</c>, which <c>auth.uid()</c> reads depending on the Supabase version)
/// and the academy of the route (<c>app.tenant_id</c>); when it closes, it clears them.
/// Risk covered: with the pool (and the pooler in session mode) the physical connection is reused; a session value that
/// outlived request 1 would be inherited by request 2. So it is cleared explicitly (on top of Npgsql's reset when it is returned)
/// and, if setting them fails, it is cleared and the error propagates. Without a user or an academy the policies return zero rows.
/// EF opens the connection per command or per transaction, so each opening rereads the current context.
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
        AddParameter(command, "sub", userId?.ToString() ?? string.Empty); // auth.uid() in some Supabase versions only reads request.jwt.claim.sub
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

    // If the connection is broken or in an aborted transaction the reset fails; Npgsql's reset when returning it to the pool covers it.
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
