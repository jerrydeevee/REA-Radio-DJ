using ReaRadioDj.Contracts.Localization;
using Dock.Model.Mvvm.Controls;
using ReaRadioDj.Contracts;
using ReaRadioDj.Studio.Services;

namespace ReaRadioDj.Studio.ViewModels;

/// <summary>
/// Base of every studio window. A window can be docked, tabbed, floated or closed; it is (re)created from a saved
/// layout with its parameterless constructor, so all runtime state comes from <see cref="StudioHub"/>.
/// Only the layout fields of the Dock base class are written to layout files.
/// </summary>
public abstract class StudioTool : Tool
{
    private bool _attached;

    protected StudioTool(string id, string title)
    {
        Id = id;
        Title = Tr.T(title);
    }

    protected static StudioHub Hub => StudioHub.Current;

    /// <summary>Called by the view when it is shown; subscribes to the live state the first time.</summary>
    public void Attach()
    {
        if (_attached) return;
        _attached = true;
        Hub.StateReceived += OnState;
        if (Hub.State is { } s) OnState(s);
        // A window that loaded while the engine was away (starting, restarting) would otherwise stay empty.
        _gate = new ReconnectGate(Hub.Connected);
        Hub.PropertyChanged += OnHubChanged;
        OnFirstShow();
    }

    private ReconnectGate _gate = new(true);

    private void OnHubChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StudioHub.Connected) && _gate.Update(Hub.Connected)) OnReconnected();
    }

    /// <summary>The window is closed: stop following the engine, so it no longer reloads and can be freed.</summary>
    public override bool OnClose()
    {
        if (_attached)
        {
            Hub.StateReceived -= OnState;
            Hub.PropertyChanged -= OnHubChanged;
            _attached = false;
        }
        return base.OnClose();
    }

    protected virtual void OnFirstShow() { }

    /// <summary>Called when the engine is reachable again after it was away; windows that only show engine data
    /// reload here. Windows with forms leave it alone, so nothing typed is lost.</summary>
    protected virtual void OnReconnected() { }

    protected virtual void OnState(StateDto state) { }
}
