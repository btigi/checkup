using System.Text.Json;
using Checkup.Checkers;
using Checkup.Models;

namespace Checkup.Services;

public sealed class CheckRunner
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly string _baseDirectory;
    private readonly DatabaseService _database;
    private readonly PingChecker _pingChecker;
    private readonly ContentChecker _contentChecker;

    public CheckRunner(string baseDirectory, DatabaseService database, HttpClient httpClient)
    {
        _baseDirectory = baseDirectory;
        _database = database;
        _pingChecker = new PingChecker();
        _contentChecker = new ContentChecker(httpClient);
    }

    public async Task RunAllAsync(CancellationToken cancellationToken = default)
    {
        var checksPath = Path.Combine(_baseDirectory, "checks.json");
        if (!File.Exists(checksPath))
        {
            throw new FileNotFoundException($"Missing checks configuration: {checksPath}");
        }

        await using var stream = File.OpenRead(checksPath);
        var definitions = await JsonSerializer.DeserializeAsync<List<CheckDefinition>>(stream, JsonOptions, cancellationToken)
            .ConfigureAwait(false);

        if (definitions is null || definitions.Count == 0)
        {
            return;
        }

        var checkedAt = DateTime.UtcNow;

        foreach (var definition in definitions)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var type = definition.Type.Trim().ToLowerInvariant();
            if (type is not ("ping" or "content"))
            {
                await _database.SaveResultAsync(new CheckResult
                {
                    CheckName = definition.Name,
                    Url = definition.Url,
                    CheckType = definition.Type,
                    IsUp = false,
                    StatusCode = null,
                    ResponseTimeMs = 0,
                    ErrorMessage = $"Unknown check type '{definition.Type}'. Use 'ping' or 'content'.",
                    CheckedAt = checkedAt,
                }, cancellationToken).ConfigureAwait(false);
                continue;
            }

            var checker = type == "ping" ? (IChecker)_pingChecker : _contentChecker;
            var outcome = await checker.CheckAsync(definition, cancellationToken).ConfigureAwait(false);

            await _database.SaveResultAsync(new CheckResult
            {
                CheckName = definition.Name,
                Url = definition.Url,
                CheckType = type,
                IsUp = outcome.IsUp,
                StatusCode = outcome.StatusCode,
                ResponseTimeMs = outcome.ResponseTimeMs,
                ErrorMessage = outcome.ErrorMessage,
                CheckedAt = checkedAt,
            }, cancellationToken).ConfigureAwait(false);
        }
    }
}