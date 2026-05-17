using System.Diagnostics;
using Checkup.Models;

namespace Checkup.Checkers;

public sealed class ContentChecker : IChecker
{
    private readonly HttpClient _httpClient;

    public ContentChecker(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CheckOutcome> CheckAsync(CheckDefinition definition, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(definition.ExpectedContent))
        {
            return new CheckOutcome(IsUp: false, StatusCode: null, ResponseTimeMs: 0, ErrorMessage: "Content checks require 'expectedContent' in checks.json.");
        }

        var sw = Stopwatch.StartNew();
        try
        {
            using var response = await _httpClient.GetAsync(definition.Url, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            sw.Stop();

            var statusCode = (int)response.StatusCode;
            if (!response.IsSuccessStatusCode)
            {
                return new CheckOutcome(IsUp: false, StatusCode: statusCode, ResponseTimeMs: sw.ElapsedMilliseconds, ErrorMessage: $"HTTP {(int)response.StatusCode} {response.StatusCode}.");
            }

            var found = body.Contains(definition.ExpectedContent, StringComparison.OrdinalIgnoreCase);
            return found
                ? new CheckOutcome(IsUp: true, StatusCode: statusCode, ResponseTimeMs: sw.ElapsedMilliseconds, ErrorMessage: null)
                : new CheckOutcome(IsUp: false, StatusCode: statusCode, ResponseTimeMs: sw.ElapsedMilliseconds, ErrorMessage: "Response body did not contain the expected content.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            sw.Stop();
            return new CheckOutcome(IsUp: false, StatusCode: null, ResponseTimeMs: sw.ElapsedMilliseconds, ErrorMessage: ex.Message);
        }
    }
}
