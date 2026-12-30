using System.Text.Json.Serialization;

namespace Heyolak;

/// <summary>Every argument any bridge method takes; the ones not set are left out.</summary>
internal sealed record BridgeArguments
{
    public string? ApplicationId { get; init; }
    public string? BaseUrl { get; init; }
    public bool? AnalyticsEnabled { get; init; }
    public bool? TracksOpens { get; init; }
    public bool? Logging { get; init; }
    public long? CloudProjectNumber { get; init; }
    public string? UserId { get; init; }
    public string? Token { get; init; }
    public IReadOnlyDictionary<string, string>? Metadata { get; init; }
    public string? Name { get; init; }
    public string? Screen { get; init; }
    public string? Funnel { get; init; }
    public string? Step { get; init; }
    public int? Index { get; init; }
    public int? Count { get; init; }
    public bool? Enabled { get; init; }
}

internal sealed record AccessToken(string Token);

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(BridgeArguments))]
[JsonSerializable(typeof(AccessToken))]
[JsonSerializable(typeof(Entitlements))]
[JsonSerializable(typeof(Offerings))]
[JsonSerializable(typeof(RegisteredDevice))]
internal sealed partial class HeyolakJson : JsonSerializerContext;
