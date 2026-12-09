using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ServiceRad.Api.Data;

/// <summary>
/// Väljer databas med inställningen Database:Provider. Lokalt SQL Server (standard),
/// i produktionen PostgreSQL. Resten av koden använder alltid <see cref="AppDbContext"/>.
/// </summary>
public static class DatabaseSetup
{
    public const string SqlServer = "SqlServer";
    public const string Postgres = "Postgres";

    public static void AddAppDatabase(this WebApplicationBuilder builder)
    {
        var provider = builder.Configuration["Database:Provider"] ?? SqlServer;
        var connectionString = builder.Configuration.GetConnectionString("Default") ?? "";

        if (string.Equals(provider, Postgres, StringComparison.OrdinalIgnoreCase))
        {
            builder.Services.AddDbContext<AppDbContext, PostgresDbContext>(options =>
                options.UseNpgsql(ToNpgsql(connectionString)));
        }
        else
        {
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        }
    }

    /// <summary>
    /// Neon och Render ger adressen som en URL (postgresql://användare:lösen@värd/databas).
    /// Npgsql vill ha formen Host=...;Username=..., så URL:en görs om.
    /// </summary>
    public static string ToNpgsql(string connectionString)
    {
        if (!connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            && !connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return connectionString;
        }

        var uri = new Uri(connectionString);
        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            SslMode = SslMode.Require,
        };
        return builder.ConnectionString;
    }
}
