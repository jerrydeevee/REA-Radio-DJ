namespace ReaRadioDj.Studio.Services;

/// <summary>Tells a window when the engine is back after it was away, so it reloads once and not on every change.</summary>
public sealed class ReconnectGate(bool connected)
{
    private bool _away = !connected;

    /// <summary>Feed every connection change; true only when the engine just came back.</summary>
    public bool Update(bool connected)
    {
        bool back = connected && _away;
        _away = !connected;
        return back;
    }
}
