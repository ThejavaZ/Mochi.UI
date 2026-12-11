using Mochi.UI.Core;

namespace Mochi.UI.Runtime;


public sealed class UpdateScheduler(Action<Action> post)
{
    private readonly object _gate = new();
    private Action? _pending;
    private bool _scheduled;

    public void Schedule(Action update)
    {
        lock (_gate)
        {
            _pending = update;

            if (_scheduled)
            {
                return;
            }

            _scheduled = true;
        }

        post(Run);
    }

    private void Run()
    {
        Action? update;

        lock (_gate)
        {
            update = _pending;
            _pending = null;
            _scheduled = false;
        }

        update?.Invoke();
    }
}

/// <summary>
/// Hosts a nested <see cref="Component"/> inside the widget tree — the Mochi
/// equivalent of Flutter's widget composition. Each page can be its own
/// Component with independent <c>UseState</c> state.
/// Hold the instance in a field so its state survives parent rebuilds:
/// <code>
/// private readonly CounterPage _counterPage = new();
/// // ...
/// body: new ComponentView(_counterPage)
/// </code>
