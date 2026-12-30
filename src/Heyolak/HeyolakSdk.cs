namespace Heyolak;

/// <summary>
/// Heyolak in your app.
/// <code>
/// HeyolakSdk.Configure();                                          // once, when the app starts
/// await HeyolakSdk.IdentifyAsync(user.Id);                         // when your user signs in
/// var isPro = (await HeyolakSdk.GetEntitlementsAsync()).IsActive("pro");
/// HeyolakSdk.Analytics.Screen("Home");
/// </code>
/// The SDK signs the install in by itself, on the first call that needs it. Every call that can
/// fail throws a <see cref="HeyolakException"/>.
/// </summary>
public static class HeyolakSdk
{
    /// <summary>Counts what users do.</summary>
    public static HeyolakAnalytics Analytics { get; } = new();

    /// <summary>Starts the SDK. Call it once, when the app starts; later calls change nothing.</summary>
    public static void Configure(HeyolakOptions? options = null)
    {
        options ??= new HeyolakOptions();
        // Done before it returns: waiting here never blocks.
        Bridge.CallAsync("configure", new()
        {
            ApplicationId = options.ApplicationId,
            BaseUrl = options.BaseUrl,
            AnalyticsEnabled = options.AnalyticsEnabled,
            TracksOpens = options.TracksOpens,
            Logging = options.Logging,
            CloudProjectNumber = options.CloudProjectNumber,
        }).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Says who is using this install. Call it when your user signs in, with the same value you give
    /// the store (<c>appAccountToken</c>, <c>obfuscatedAccountId</c>): that joins a purchase to the
    /// user, on every device. Without a connection it throws, but the user is remembered and linked
    /// by the next call that reaches the server.
    /// </summary>
    public static Task IdentifyAsync(string userId) => Bridge.CallAsync("identify", new() { UserId = userId });

    /// <summary>Call it when your user signs out, or the next person here inherits the subscription.</summary>
    public static Task SignOutAsync() => Bridge.CallAsync("signOut");

    /// <summary>What the user owns. Without a connection, the last good answer.</summary>
    public static Task<Entitlements> GetEntitlementsAsync() =>
        Bridge.CallAsync("entitlements", HeyolakJson.Default.Entitlements);

    /// <summary>The last good answer, without asking: for the first screen, before <see cref="GetEntitlementsAsync"/>.</summary>
    public static Task<Entitlements?> GetCachedEntitlementsAsync() =>
        Bridge.TryCallAsync("cachedEntitlements", HeyolakJson.Default.Entitlements);

    /// <summary>What the app sells here. Without a connection, the last good answer.</summary>
    public static Task<Offerings> GetOfferingsAsync() => Bridge.CallAsync("offerings", HeyolakJson.Default.Offerings);

    /// <summary>
    /// Lets push reach this device. Call it on every launch and each time the token changes, with the
    /// APNs token (hex) on iOS and the FCM token on Android.
    /// </summary>
    public static Task<RegisteredDevice> RegisterPushAsync(
        string token, IReadOnlyDictionary<string, string>? metadata = null) =>
        Bridge.CallAsync("registerPush", HeyolakJson.Default.RegisteredDevice, new() { Token = token, Metadata = metadata });

    /// <summary>
    /// A token that proves to your backend that the call comes from your genuine app. Ask for it
    /// before each call: the SDK keeps it and renews it.
    /// </summary>
    public static async Task<string> GetAccessTokenAsync() =>
        (await Bridge.CallAsync("accessToken", HeyolakJson.Default.AccessToken).ConfigureAwait(false)).Token;
}
