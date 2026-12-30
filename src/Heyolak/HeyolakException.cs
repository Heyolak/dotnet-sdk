namespace Heyolak;

/// <summary>What went wrong.</summary>
/// <param name="code">One of <see cref="HeyolakErrorCodes"/>.</param>
/// <param name="message">What happened, for the developer.</param>
public sealed class HeyolakException(string code, string message) : Exception(message)
{
    /// <summary>One of <see cref="HeyolakErrorCodes"/>: the same in every Heyolak SDK.</summary>
    public string Code { get; } = code;
}

/// <summary>The values of <see cref="HeyolakException.Code"/>.</summary>
public static class HeyolakErrorCodes
{
    /// <summary>This device cannot prove the app is genuine. Always so on an iOS simulator.</summary>
    public const string UnsupportedDevice = "unsupported_device";
    /// <summary>Sign-in is not set up for this app in the Panel.</summary>
    public const string NotConfigured = "not_configured";
    /// <summary>Apple or Google refused to vouch for the app, or could not be reached.</summary>
    public const string Attestation = "attestation";
    /// <summary>No connection to the server.</summary>
    public const string Network = "network";
    /// <summary>The server refused the request.</summary>
    public const string Server = "server";
    /// <summary>The server sent something this version of the SDK cannot read.</summary>
    public const string InvalidResponse = "invalid_response";
    /// <summary>A value passed to the SDK is not valid.</summary>
    public const string InvalidArgument = "invalid_argument";
    /// <summary>The call was cancelled.</summary>
    public const string Cancelled = "cancelled";
}
