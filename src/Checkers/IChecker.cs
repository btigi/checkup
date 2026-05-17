using Checkup.Models;

namespace Checkup.Checkers;

public sealed record CheckOutcome(bool IsUp, int? StatusCode, long ResponseTimeMs, string? ErrorMessage);

public interface IChecker
{
    Task<CheckOutcome> CheckAsync(CheckDefinition definition, CancellationToken cancellationToken = default);
}
