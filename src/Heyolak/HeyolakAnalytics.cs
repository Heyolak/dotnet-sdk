namespace Heyolak;

/// <summary>
/// Counts what users do. Events are kept on the device and sent in batches when the app leaves
/// the screen.
/// <para>
/// Names have 1 to 64 letters, digits, spaces or <c>_ - . : /</c>. Use fixed names (<c>Home</c>),
/// never text about the user. An event with a bad name is not counted, and the native log says why.
/// </para>
/// </summary>
public sealed class HeyolakAnalytics
{
    internal HeyolakAnalytics() { }

    /// <summary>A screen was shown.</summary>
    public void Screen(string name) => Bridge.Count("screen", new() { Name = name });

    /// <summary>Something on a screen was tapped or, on a TV, selected.</summary>
    public void Tap(string name, string screen, int count = 1) =>
        Bridge.Count("tap", new() { Name = name, Screen = screen, Count = count });

    /// <summary>An event of your own. Send one when something fails, too: it shows why users leave.</summary>
    public void Event(string name, int count = 1) => Bridge.Count("event", new() { Name = name, Count = count });

    /// <summary>A step of a flow was reached, numbered from 1.</summary>
    public void Step(string step, int index, string funnel) =>
        Bridge.Count("step", new() { Step = step, Index = index, Funnel = funnel });

    /// <summary>Turns collecting on or off, and remembers it. Off also drops what was not sent yet.</summary>
    public Task SetEnabledAsync(bool enabled) => Bridge.CallAsync("setAnalyticsEnabled", new() { Enabled = enabled });

    /// <summary>Sends what is waiting. The SDK does this when the app leaves the screen.</summary>
    public Task FlushAsync() => Bridge.CallAsync("flush");

    /// <summary>Deletes this install's analytics from the server, for a user who asks.</summary>
    public Task DeleteDataAsync() => Bridge.CallAsync("deleteAnalytics");
}
