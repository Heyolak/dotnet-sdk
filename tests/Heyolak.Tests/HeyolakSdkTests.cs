using Heyolak;
using Xunit;

public sealed class HeyolakSdkTests : INativeBridge
{
    private readonly List<(string Method, string Arguments)> calls = [];
    private (string? Result, string? Code, string? Message) answer;

    public HeyolakSdkTests() => Bridge.Native = this;

    void INativeBridge.Call(string method, string arguments, BridgeCallback callback)
    {
        calls.Add((method, arguments));
        callback(answer.Result, answer.Code, answer.Message);
    }

    [Fact]
    public async Task SendsWhatTheNativeBridgeExpects()
    {
        HeyolakSdk.Configure(new HeyolakOptions { Logging = true });
        await HeyolakSdk.IdentifyAsync("sam");
        HeyolakSdk.Analytics.Tap("play", "Home", 3);
        HeyolakSdk.Analytics.Step("welcome", 1, "onboarding");
        await HeyolakSdk.Analytics.SetEnabledAsync(false);
        Assert.Equal(
            [
                ("configure", """{"analyticsEnabled":true,"tracksOpens":true,"logging":true}"""),
                ("identify", """{"userId":"sam"}"""),
                ("tap", """{"name":"play","screen":"Home","count":3}"""),
                ("step", """{"funnel":"onboarding","step":"welcome","index":1}"""),
                ("setAnalyticsEnabled", """{"enabled":false}"""),
            ],
            calls);
    }

    [Fact]
    public async Task ReadsEntitlements()
    {
        Assert.Null(await HeyolakSdk.GetCachedEntitlementsAsync());
        answer.Result = """
            {"appUserId":"u","externalUserId":null,"isFromCache":true,"entitlements":[{"key":"pro","isActive":true,
            "expiresAt":"2030-09-01T10:00:00.1234567Z","autoRenews":true,"remainingQuantity":null,"source":"Purchase",
            "environment":"Production","productIds":["a"],"platforms":["iOS"]}]}
            """;
        var owned = await HeyolakSdk.GetEntitlementsAsync();
        Assert.True(owned.IsActive("pro"));
        Assert.False(owned.IsActive("team"));
        Assert.True(owned.IsFromCache);
        Assert.Equal(2030, Assert.Single(owned.Items).ExpiresAt!.Value.Year);
    }

    [Fact]
    public async Task ReadsOfferingsDevicesAndTokens()
    {
        answer.Result = """
            {"applicationId":"app","platform":"iOS","isFromCache":false,"products":[{"productId":"pro_yearly","displayName":"Pro",
            "description":null,"type":"AutoRenewableSubscription","entitlementKey":"pro","basePrice":39.99,"baseCurrency":"USD",
            "baseRegion":"US","subscriptionDurationDays":365,"freeTrialDurationDays":null,"subscriptionGroup":null,
            "subscriptionGroupLevel":null,"localizations":[{"locale":"en-US","name":"Pro","description":null,"isDefault":true}]}]}
            """;
        Assert.Equal(39.99m, Assert.Single((await HeyolakSdk.GetOfferingsAsync()).Products).BasePrice);
        answer.Result = """{"deviceId":"d","appUserId":"u","isActive":true}""";
        Assert.Equal("u", (await HeyolakSdk.RegisterPushAsync("abc")).AppUserId);
        answer.Result = """{"token":"t1"}""";
        Assert.Equal("t1", await HeyolakSdk.GetAccessTokenAsync());
    }

    [Fact]
    public async Task ThrowsTheNativeErrorButNeverForCounting()
    {
        answer = (null, "network", "offline");
        var error = await Assert.ThrowsAsync<HeyolakException>(HeyolakSdk.GetEntitlementsAsync);
        Assert.Equal((HeyolakErrorCodes.Network, "offline"), (error.Code, error.Message));
        HeyolakSdk.Analytics.Screen("Home");
    }
}
