namespace Heyolak;

/// <summary>Where there is no native SDK: every call says so.</summary>
internal sealed class NativeBridge : INativeBridge
{
    public void Call(string method, string arguments, BridgeCallback callback) =>
        callback(null, HeyolakErrorCodes.UnsupportedDevice, "Heyolak runs on iOS, tvOS and Android.");
}
