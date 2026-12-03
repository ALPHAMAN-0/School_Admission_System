using Npgsql;

namespace SchoolAdmission.Api.Infrastructure;

/// <summary>
/// Resolves the PostgreSQL connection strings from configuration.
/// <list type="bullet">
/// <item><c>ConnectionStrings__Default</c> (Npgsql format) is used when set: docker compose and the tests.</item>
/// <item>Otherwise <c>DATABASE_URL</c> (a <c>postgres://user:pass@host/db?sslmode=require</c> URL, as set by
/// managed Postgres providers such as Neon on Vercel) is converted to Npgsql format.</item>
/// </list>
/// Migrations take a session-level advisory lock, which does not work through a transaction-mode
/// connection pooler (PgBouncer), so they use a direct connection when one is configured:
/// <c>ConnectionStrings__Migrations</c>, else <c>DATABASE_URL_UNPOOLED</c>, else the runtime connection.
/// </summary>
public static class DatabaseConnection
{
    public static string? Runtime(IConfiguration configuration) =>
        FirstNonEmpty(configuration.GetConnectionString("Default"), FromUrl(configuration["DATABASE_URL"]));

    public static string? Migrations(IConfiguration configuration) =>
        FirstNonEmpty(
            configuration.GetConnectionString("Migrations"),
            FromUrl(configuration["DATABASE_URL_UNPOOLED"]),
            Runtime(configuration));

    /// <summary>Converts a <c>postgres://</c> / <c>postgresql://</c> URL to an Npgsql connection string.</summary>
    public static string? FromUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) || uri.Scheme is not ("postgres" or "postgresql"))
        {
            throw new InvalidOperationException("DATABASE_URL must be a postgres:// or postgresql:// URL.");
        }

        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            // Serverless instances are frozen between requests: drop idle connections quickly so a
            // thawed instance does not reuse one the server or pooler has already closed.
            ConnectionIdleLifetime = 30,
            ConnectionPruningInterval = 5,
            MaxPoolSize = 20,
        };

        foreach (var (key, value) in ParseQuery(uri.Query))
        {
            switch (key)
            {
                case "sslmode" when Enum.TryParse<SslMode>(value.Replace("-", string.Empty), ignoreCase: true, out var sslMode):
                    builder.SslMode = sslMode;
                    break;
                case "channel_binding" when Enum.TryParse<ChannelBinding>(value, ignoreCase: true, out var channelBinding):
                    builder.ChannelBinding = channelBinding;
                    break;
            }
        }

        // Transaction-mode poolers (Neon's "-pooler" host) cannot reset session state between clients.
        if (uri.Host.Contains("-pooler", StringComparison.OrdinalIgnoreCase))
        {
            builder.NoResetOnClose = true;
        }

        return builder.ConnectionString;
    }

    private static IEnumerable<(string Key, string Value)> ParseQuery(string query) =>
        query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Split('=', 2))
            .Select(pair => (
                Uri.UnescapeDataString(pair[0]).ToLowerInvariant(),
                pair.Length > 1 ? Uri.UnescapeDataString(pair[1]) : string.Empty));

    private static string? FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
}
