using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Heyolak;

internal delegate void BridgeCallback(string? result, string? errorCode, string? errorMessage);

/// <summary>The native SDK: a method name and JSON in, JSON out. See BRIDGE.md in ios-sdk.</summary>
internal interface INativeBridge
{
    void Call(string method, string arguments, BridgeCallback callback);
}

internal static class Bridge
{
    /// <summary>Replaced in unit tests.</summary>
    internal static INativeBridge Native { get; set; } = new NativeBridge();

    public static Task CallAsync(string method, BridgeArguments? arguments = null) => SendAsync(method, arguments);

    public static async Task<T> CallAsync<T>(string method, JsonTypeInfo<T> type, BridgeArguments? arguments = null)
        where T : class =>
        await TryCallAsync(method, type, arguments).ConfigureAwait(false)
        ?? throw new HeyolakException(HeyolakErrorCodes.InvalidResponse, $"{method} gave no answer.");

    public static async Task<T?> TryCallAsync<T>(string method, JsonTypeInfo<T> type, BridgeArguments? arguments = null)
        where T : class
    {
        var json = await SendAsync(method, arguments).ConfigureAwait(false);
        return json is null ? null : JsonSerializer.Deserialize(json, type);
    }

    /// <summary>For counting, which must never break the app: a mistake is only logged.</summary>
    public static void Count(string method, BridgeArguments arguments) =>
        Native.Call(method, Json(arguments), (_, code, message) =>
        {
            if (code is not null) System.Diagnostics.Trace.TraceWarning($"Heyolak: {method} not counted: {message}");
        });

    private static Task<string?> SendAsync(string method, BridgeArguments? arguments)
    {
        // The callback may come on any thread: what awaits must not run on it.
        var done = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        Native.Call(method, Json(arguments ?? new BridgeArguments()), (result, code, message) =>
        {
            if (code is null) done.TrySetResult(result);
            else done.TrySetException(new HeyolakException(code, message ?? ""));
        });
        return done.Task;
    }

    private static string Json(BridgeArguments arguments) =>
        JsonSerializer.Serialize(arguments, HeyolakJson.Default.BridgeArguments);
}
