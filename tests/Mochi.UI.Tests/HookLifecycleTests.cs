using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Tests;

[Collection("StatePersistence")]
public sealed class HookLifecycleTests : IDisposable
{
    private readonly string _stateDir =
        Path.Combine(Path.GetTempPath(), "mochi-hook-tests", Guid.NewGuid().ToString("N"));

    public HookLifecycleTests() => Directory.CreateDirectory(_stateDir);

    public void Dispose()
    {
        Component.DisableStatePersistence();
        for (var attempt = 0; attempt < 3 && Directory.Exists(_stateDir); attempt++)
        {
            try
            {
                Directory.Delete(_stateDir, true);
            }
            catch (IOException)
            {
                // Best-effort cleanup; state writes are asynchronous.
            }
        }
    }

    [Fact]
    public void enable_state_persistence_uses_the_supplied_instance()
    {
        var storage = new StatePersistence(_stateDir);
        Component.EnableStatePersistence(storage);

        var component = new SimpleCounter();
        component.Mount();
        var state = component.UseState(0);
        state.Value = 42;

        var file = Path.Combine(_stateDir, "state.json");
        Assert.True(File.Exists(file));
        Assert.Contains("42", File.ReadAllText(file));

        // A brand-new component instance restores from the same storage.
        var restored = new SimpleCounter();
        restored.Mount();
        Assert.Equal(42, restored.UseState(0).Value);
    }

    [Fact]
    public void state_keys_use_full_name_and_do_not_collide_across_namespaces()
    {
        var storage = new StatePersistence(_stateDir);
        Component.EnableStatePersistence(storage);

        var first = new NamespaceA.SameName();
        var second = new NamespaceB.SameName();
        first.Mount();
        second.Mount();

        var firstState = first.UseState(0);
        var secondState = second.UseState(0);
        firstState.Value = 11;
        secondState.Value = 22;

        Assert.Equal(11, firstState.Value);
        Assert.Equal(22, secondState.Value);
        Assert.Same(firstState, first.Rebuild() is Widget ? first.UseState(0) : null);

        var json = File.ReadAllText(Path.Combine(_stateDir, "state.json"));
        Assert.Contains("NamespaceA.SameName.state.0", json);
        Assert.Contains("NamespaceB.SameName.state.0", json);
    }

    [Fact]
    public void useState_preserves_slot_identity_across_rebuild()
    {
        var component = new SimpleCounter();
        component.Mount();
        var first = component.UseState(0);

        var rebuilt = component.Rebuild();
        var second = component.UseState(0);

        Assert.Same(first, second);
        Assert.NotNull(rebuilt);
        Assert.Equal(1, component.Hooks.SlotCount);
    }

    [Fact]
    public void unmount_preserves_state_but_destroy_releases_hooks()
    {
        var component = new SimpleCounter();
        component.Mount();
        var state = component.UseState(0);
        state.Value = 7;

        component.Unmount();
        Assert.False(component.IsMounted);
        Assert.Equal(1, component.Hooks.SlotCount);
        Assert.Equal(7, state.Value);
        var afterRebuild = component.Rebuild() is Widget ? component.UseState(0) : null;
        Assert.Same(state, afterRebuild);

        component.Destroy();
        Assert.Equal(0, component.Hooks.SlotCount);
    }

    [Fact]
    public async Task destroy_cancels_running_animation()
    {
        Component.DisableStatePersistence();
        var component = new SimpleCounter();
        component.Mount();
        var state = component.UseState(0d);

        var animation = component.RunAnimationAsync(
            0, 100, TimeSpan.FromSeconds(10), x => x, state, null);

        Assert.True(component.IsAnimating);

        component.Destroy();
        await animation;

        Assert.False(component.IsAnimating);
        Assert.Equal(0, component.Hooks.SlotCount);
    }

    private sealed class SimpleCounter : Component
    {
        public override Widget Build() => new Mochi.UI.Controls.Text("ok");
    }
}
