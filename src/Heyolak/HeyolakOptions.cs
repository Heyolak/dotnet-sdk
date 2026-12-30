namespace Heyolak;

/// <summary>How the SDK runs. The defaults are right for almost every app.</summary>
public sealed record HeyolakOptions
{
    /// <summary>Only needed when the bundle id or package name is not the one the app has in the Panel.</summary>
    public string? ApplicationId { get; init; }

    /// <summary>Another server, for example your own.</summary>
    public string? BaseUrl { get; init; }

    /// <summary><c>false</c> collects nothing until <see cref="HeyolakAnalytics.SetEnabledAsync"/>.</summary>
    public bool AnalyticsEnabled { get; init; } = true;

    /// <summary>Counts an open each time the app comes to the foreground.</summary>
    public bool TracksOpens { get; init; } = true;

    /// <summary>Writes what the SDK does to the native log.</summary>
    public bool Logging { get; init; }

    /// <summary>Android apps that are not installed from Google Play: your Google Cloud project number.</summary>
    public long? CloudProjectNumber { get; init; }
}
