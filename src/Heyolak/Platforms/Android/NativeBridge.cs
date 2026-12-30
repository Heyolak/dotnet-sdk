using Heyolak.Android;

namespace Heyolak;

internal sealed class NativeBridge : INativeBridge
{
    public void Call(string method, string arguments, BridgeCallback callback) =>
        HeyolakBridge.Call(global::Android.App.Application.Context, method, arguments, new Callback(callback));

    private sealed class Callback(BridgeCallback callback) : Java.Lang.Object, HeyolakBridge.ICallback
    {
        public void OnResult(string? result, string? errorCode, string? errorMessage) =>
            callback(result, errorCode, errorMessage);
    }
}
