using ReaRadioDj.Studio.Services;
using Xunit;

namespace ReaRadioDj.Tests;

public class ReconnectGateTests
{
    [Fact]
    public void Fires_once_when_the_engine_comes_back()
    {
        var gate = new ReconnectGate(connected: true);
        Assert.False(gate.Update(true));
        Assert.False(gate.Update(false));
        Assert.True(gate.Update(true));
        Assert.False(gate.Update(true));
    }

    [Fact]
    public void Fires_on_the_first_connect_when_started_without_engine()
    {
        var gate = new ReconnectGate(connected: false);
        Assert.True(gate.Update(true));
        Assert.False(gate.Update(true));
    }
}
