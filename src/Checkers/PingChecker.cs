using System.Diagnostics;
using System.Net.NetworkInformation;
using Checkup.Models;

namespace Checkup.Checkers;

public sealed class PingChecker : IChecker
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);

    public async Task<CheckOutcome> CheckAsync(CheckDefinition definition, CancellationToken cancellationToken = default)
    {
        if (!Uri.TryCreate(definition.Url, UriKind.Absolute, out var uri))
        {
            return new CheckOutcome(IsUp: false, StatusCode: null, ResponseTimeMs: 0, ErrorMessage: "Invalid URL.");
        }

        var host = uri.Host;
        if (string.IsNullOrWhiteSpace(host))
        {
            return new CheckOutcome(IsUp: false, StatusCode: null, ResponseTimeMs: 0, ErrorMessage: "Could not determine host from URL.");
        }

        var sw = Stopwatch.StartNew();
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(host, (int)DefaultTimeout.TotalMilliseconds).WaitAsync(cancellationToken);
            sw.Stop();

            return reply.Status switch
            {
                IPStatus.Success => new CheckOutcome(IsUp: true, StatusCode: null, ResponseTimeMs: sw.ElapsedMilliseconds, ErrorMessage: null),
                _ => new CheckOutcome(IsUp: false, StatusCode: null, ResponseTimeMs: sw.ElapsedMilliseconds, ErrorMessage: $"Ping failed: {reply.Status}"),
            };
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