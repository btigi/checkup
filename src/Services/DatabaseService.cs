using Checkup.Models;
using Dapper;
using Microsoft.Data.Sqlite;

namespace Checkup.Services;

public sealed class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string baseDirectory)
    {
        var dbPath = Path.Combine(baseDirectory, "checkup.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
        }.ConnectionString;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(cancellationToken).ConfigureAwait(false);

        const string sql = """
            CREATE TABLE IF NOT EXISTS CheckResults (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CheckName TEXT NOT NULL,
                Url TEXT NOT NULL,
                CheckType TEXT NOT NULL,
                IsUp INTEGER NOT NULL,
                StatusCode INTEGER,
                ResponseTimeMs INTEGER NOT NULL,
                ErrorMessage TEXT,
                CheckedAt TEXT NOT NULL
            );
            """;

        await conn.ExecuteAsync(new CommandDefinition(sql, cancellationToken: cancellationToken)).ConfigureAwait(false);
    }

    public async Task SaveResultAsync(CheckResult result, CancellationToken cancellationToken = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(cancellationToken).ConfigureAwait(false);

        const string sql = """
            INSERT INTO CheckResults 
            (CheckName, Url, CheckType, IsUp, StatusCode, ResponseTimeMs, ErrorMessage, CheckedAt) 
            VALUES 
            (@CheckName, @Url, @CheckType, @IsUp, @StatusCode, @ResponseTimeMs, @ErrorMessage, @CheckedAt);
            """;

        var parameters = new
        {
            result.CheckName,
            result.Url,
            result.CheckType,
            IsUp = result.IsUp ? 1 : 0,
            result.StatusCode,
            result.ResponseTimeMs,
            result.ErrorMessage,
            CheckedAt = result.CheckedAt.ToString("o"),
        };

        await conn.ExecuteAsync(new CommandDefinition(sql, parameters, cancellationToken: cancellationToken))
            .ConfigureAwait(false);
    }
}