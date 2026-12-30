using Foundation;

namespace Heyolak.Apple;

internal delegate void BridgeCompletion(
    [NullAllowed] string result, [NullAllowed] string errorCode, [NullAllowed] string errorMessage);

/// <summary>ios/Sources/Heyolak/Bridge/HeyolakBridge.swift</summary>
[Internal]
[DisableDefaultCtor]
[BaseType(typeof(NSObject))]
interface HeyolakBridge
{
    [Static]
    [Export("call:arguments:completion:")]
    void Call(string method, [NullAllowed] string arguments, BridgeCompletion completion);
}
