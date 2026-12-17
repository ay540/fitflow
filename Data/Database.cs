using System.Data.Common;
using Microsoft.Data.Sqlite;
using Npgsql;

namespace PipWebApp.Data;

/// <summary>Открывает ADO.NET-соединение с PostgreSQL на хостинге или SQLite локально.</summary>
public sealed class Database
{
    private readonly string? _postgresConnectionString;
    private readonly string? _sqliteConnectionString;

    public bool IsPostgres => _postgresConnectionString is not null;
    public string ProviderName => IsPostgres ? "PostgreSQL" : "SQLite";

    public Database(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var configured = configuration.GetConnectionString("Default")
            ?? configuration["Database:ConnectionString"]
            ?? Environment.GetEnvironmentVariable("DATABASE_URL");

        if (IsPostgresConnection(configured))
        {
            _postgresConnectionString = NormalizePostgresConnectionString(configured!);
            return;
        }

        var configuredPath = configuration["Database:Path"] ?? "App_Data/application.db";
        var databasePath = Path.GetFullPath(configuredPath, environment.ContentRootPath);
        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
        _sqliteConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
            DefaultTimeout = 10
        }.ToString();
    }

    public DbConnection OpenConnection()
    {
        DbConnection connection = IsPostgres
            ? new NpgsqlConnection(_postgresConnectionString)
            : new SqliteConnection(_sqliteConnectionString);

        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public void Initialize()
    {
        using var connection = OpenConnection();
        if (!IsPostgres)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA journal_mode = WAL; PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();
        }
    }

    private static bool IsPostgresConnection(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        return value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            || value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)
            || value.Contains("Host=", StringComparison.OrdinalIgnoreCase)
            || value.Contains("Server=", StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizePostgresConnectionString(string value)
    {
        if (!value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            && !value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return value;
        }

        var uri = new Uri(value);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.Trim('/'),
            SslMode = SslMode.Require,
            TrustServerCertificate = true
        };

        if (!string.IsNullOrWhiteSpace(uri.UserInfo))
        {
            var userInfo = uri.UserInfo.Split(':', 2);
            builder.Username = Uri.UnescapeDataString(userInfo[0]);
            if (userInfo.Length == 2) builder.Password = Uri.UnescapeDataString(userInfo[1]);
        }

        return builder.ConnectionString;
    }
}
