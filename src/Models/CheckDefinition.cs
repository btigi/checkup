using System.Text.Json.Serialization;

namespace Checkup.Models;

public sealed class CheckDefinition
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("url")]
    public required string Url { get; init; }

    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("expectedContent")]
    public string? ExpectedContent { get; init; }
}