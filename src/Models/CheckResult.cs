namespace Checkup.Models;

public sealed class CheckResult
{
    public string CheckName { get; init; } = "";
    public string Url { get; init; } = "";
    public string CheckType { get; init; } = "";
    public bool IsUp { get; init; }
    public int? StatusCode { get; init; }
    public long ResponseTimeMs { get; init; }
    public string? ErrorMessage { get; init; }
    public DateTime CheckedAt { get; init; }
}