using Mochi.UI.Core;
using Mochi.UI.HotReload;

namespace Mochi.UI.Tests;

public sealed class HotReloadTests
{
    [Fact]
    public void StatePersistence_saves_and_loads_values()
    {
        var persistence = new StatePersistence();
        persistence.Clear();

        persistence.Save("test-key", 42);
        var loaded = persistence.Load<int>("test-key");

        Assert.Equal(42, loaded);
        Assert.True(persistence.HasState("test-key"));
    }

    [Fact]
    public void StatePersistence_returns_default_when_not_found()
    {
        var persistence = new StatePersistence();
        persistence.Clear();

        var loaded = persistence.Load<string>("missing-key");

        Assert.Null(loaded);
        Assert.False(persistence.HasState("missing-key"));
    }

    [Fact]
    public void StatePersistence_clear_removes_state()
    {
        var persistence = new StatePersistence();
        persistence.Clear();

        persistence.Save("key", "value");
        Assert.True(persistence.HasState("key"));

        persistence.Clear();
        Assert.False(persistence.HasState("key"));
    }

    [Fact]
    public void StatePersistence_handles_multiple_keys()
    {
        var persistence = new StatePersistence();
        persistence.Clear();

        persistence.Save("key1", 1);
        persistence.Save("key2", "two");
        persistence.Save("key3", true);

        Assert.Equal(1, persistence.Load<int>("key1"));
        Assert.Equal("two", persistence.Load<string>("key2"));
        Assert.True(persistence.Load<bool>("key3"));
    }

    [Fact]
    public void HotReloadServer_starts_and_reports_health()
    {
        using var server = new HotReloadServer(5174);
        server.Start();

        Assert.True(server.IsRunning);
        Assert.Equal(5174, server.Port);

        server.Stop();
        Assert.False(server.IsRunning);
    }

    [Fact]
    public async Task HotReloadClient_detects_running_server()
    {
        using var server = new HotReloadServer(5175);
        server.Start();
        using var client = new HotReloadClient(5175);

        var isRunning = await client.IsServerRunningAsync();

        Assert.True(isRunning);
        server.Stop();
    }

    [Fact]
    public async Task HotReloadClient_reports_offline_server()
    {
        using var client = new HotReloadClient(5199);

        var isRunning = await client.IsServerRunningAsync();

        Assert.False(isRunning);
    }

    [Fact]
    public async Task HotReloadClient_triggers_rebuild()
    {
        var rebuildTriggered = false;
        using var server = new HotReloadServer(5176, () => rebuildTriggered = true);
        server.Start();
        using var client = new HotReloadClient(5176);

        var result = await client.RequestRebuildAsync();

        Assert.True(result);
        Assert.True(rebuildTriggered);
        server.Stop();
    }
}
