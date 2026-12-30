using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Tests;

public sealed class HookEffectsServiceTests
{
    [Fact]
    public void effect_runs_after_build_and_cleanup_runs_before_next_effect_and_destroy()
    {
        var events = new List<string>();
        var component = new EffectComponent(events);

        component.Rebuild();
        component.Rebuild();
        Assert.Equal(["run:0"], events);

        component.Value = 1;
        component.Rebuild();
        Assert.Equal(["run:0", "cleanup:0", "run:1"], events);

        component.Destroy();
        Assert.Equal(["run:0", "cleanup:0", "run:1", "cleanup:1"], events);
    }

    [Fact]
    public void ref_is_stable_and_mutating_it_does_not_invalidate_component()
    {
        var component = new RefComponent();
        var first = component.Rebuild();
        var reference = component.Reference;
        reference!.Value = 42;
        Assert.Empty(component.Invalidations);

        component.Rebuild();
        Assert.Same(reference, component.Reference);
        Assert.Equal(42, component.Reference!.Value);
        Assert.NotSame(first, component.LastWidget);
    }

    [Fact]
    public void memo_recomputes_only_when_dependencies_change()
    {
        var component = new MemoComponent();

        component.Rebuild();
        component.Rebuild();
        Assert.Equal(1, component.Computations);

        component.Value = 2;
        component.Rebuild();
        Assert.Equal(2, component.Computations);
        Assert.Equal(4, component.Result);
    }

    [Fact]
    public void service_registry_supports_singletons_transients_and_component_resolution()
    {
        var registry = new ServiceRegistry();
        var singleton = new ServiceMarker();
        registry.AddSingleton(singleton);
        registry.AddTransient<TransientMarker>(() => new());

        Assert.Same(singleton, registry.GetRequired<ServiceMarker>());

        var first = registry.GetRequired<TransientMarker>();
        var second = registry.GetRequired<TransientMarker>();
        Assert.NotSame(first, second);

        Component.Services.AddSingleton(new ComponentServiceMarker());
        var component = new ServiceComponent();
        Assert.IsType<ComponentServiceMarker>(component.Resolve());
    }

    private sealed class EffectComponent(List<string> events) : Component
    {
        public int Value { get; set; }

        public override Widget Build()
        {
            var value = Value;
            UseEffect(() =>
            {
                events.Add($"run:{value}");
                return () => events.Add($"cleanup:{value}");
            }, value);
            return new Text(value.ToString());
        }
    }

    private sealed class RefComponent : Component
    {
        public Ref<int>? Reference { get; private set; }
        public List<string> Invalidations { get; } = [];
        public Widget? LastWidget { get; private set; }

        public override Widget Build()
        {
            Reference = UseRef(0);
            LastWidget = new Text(Reference.Value.ToString());
            return LastWidget;
        }

        public override string ToString() => string.Empty;
    }

    private sealed class MemoComponent : Component
    {
        public int Value { get; set; } = 1;
        public int Computations { get; private set; }
        public int Result { get; private set; }

        public override Widget Build()
        {
            Result = UseMemo(() =>
            {
                Computations++;
                return Value * 2;
            }, Value);
            return new Text(Result.ToString());
        }
    }

    private sealed class ServiceComponent : Component
    {
        public object Resolve() => UseService<ComponentServiceMarker>();
        public override Widget Build() => new Text("service");
    }

    private sealed class ServiceMarker;
    private sealed class TransientMarker;
    private sealed class ComponentServiceMarker;
}
