using Heyolak.Apple;

namespace Heyolak;

internal sealed class NativeBridge : INativeBridge
{
    public void Call(string method, string arguments, BridgeCallback callback) =>
        HeyolakBridge.Call(method, arguments, (result, code, message) => callback(result, code, message));
}
