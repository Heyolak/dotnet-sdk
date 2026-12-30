# Heyolak for .NET

Device sign-in, entitlements, offerings, push and analytics for apps that use
[Heyolak](https://docs.heyolak.app).

.NET 10, for MAUI and for .NET iOS, tvOS and Android apps. On iOS and tvOS, add
`com.apple.developer.devicecheck.appattest-environment` to `Entitlements.plist`.

Not on NuGet yet: `./build-native.sh`, then `dotnet pack src/Heyolak`, or reference the project.

```csharp
using Heyolak;

HeyolakSdk.Configure();                    // in MauiProgram.CreateMauiApp

await HeyolakSdk.IdentifyAsync(user.Id);   // give the store the same id
await HeyolakSdk.SignOutAsync();

var isPro = (await HeyolakSdk.GetEntitlementsAsync()).IsActive("pro");
var products = (await HeyolakSdk.GetOfferingsAsync()).Products;

HeyolakSdk.Analytics.Screen("Home");
HeyolakSdk.Analytics.Tap("play", screen: "Home");
HeyolakSdk.Analytics.Event("login_failed");
HeyolakSdk.Analytics.Step("create_profile", 2, funnel: "onboarding");

await HeyolakSdk.RegisterPushAsync(token);              // APNs (hex) on iOS, FCM on Android
var bearer = await HeyolakSdk.GetAccessTokenAsync();    // for your own backend
```

Calls throw a `HeyolakException` with a stable `Code`; counting never throws.

## Before the first call works

In the Panel, the app needs an active **iOS** platform with App Attest, or **Android** platform with Play
Integrity, on. For debug builds, turn on **Allow
development**. An iOS simulator can never sign in: calls fail with `unsupported_device`.

An Apple TV app uses the iOS platform, so it must have the **same bundle id** as the iOS app.

## Working on it

The rules are in [ios-sdk](https://github.com/heyolak/ios-sdk) and
[android-sdk](https://github.com/heyolak/android-sdk); this package passes calls on to them
([the bridge](https://github.com/heyolak/ios-sdk/blob/main/BRIDGE.md)). `build-native.sh`
builds them and holds their versions.

```sh
./build-native.sh   # Android needs its SDK
dotnet test
```

The version is in `src/Heyolak/Heyolak.csproj`.

## License

[MIT](LICENSE)
