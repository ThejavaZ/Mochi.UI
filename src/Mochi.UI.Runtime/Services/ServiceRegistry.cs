namespace Mochi.UI.Runtime;

/// <summary>
/// Small explicit service registry for application services. It supports
/// singleton and transient registrations without adding a DI dependency.
/// </summary>
public sealed class ServiceRegistry
{
    private readonly Dictionary<Type, Registration> _registrations = [];

    public ServiceRegistry AddSingleton<T>(T instance) where T : notnull
    {
        ArgumentNullException.ThrowIfNull(instance);
        _registrations[typeof(T)] = Registration.Singleton(instance);
        return this;
    }

    public ServiceRegistry AddSingleton<T>(Func<T> factory) where T : notnull
    {
        ArgumentNullException.ThrowIfNull(factory);
        _registrations[typeof(T)] = Registration.Singleton(factory);
        return this;
    }

    public ServiceRegistry AddTransient<T>(Func<T> factory) where T : notnull
    {
        ArgumentNullException.ThrowIfNull(factory);
        _registrations[typeof(T)] = Registration.Transient(factory);
        return this;
    }

    public bool TryGet<T>(out T? service) where T : notnull
    {
        if (_registrations.TryGetValue(typeof(T), out var registration))
        {
            service = (T)registration.Resolve();
            return true;
        }

        service = default;
        return false;
    }

    public T GetRequired<T>() where T : notnull =>
        TryGet<T>(out var service)
            ? service!
            : throw new InvalidOperationException(
                $"No service registered for {typeof(T).FullName}.");

    private sealed class Registration(
        Func<object> factory,
        bool singleton)
    {
        private object? _instance;

        public object Resolve()
        {
            if (!singleton)
            {
                return factory();
            }

            return _instance ??= factory();
        }

        public static Registration Singleton<T>(T instance) where T : notnull =>
            new(() => instance, true);

        public static Registration Singleton<T>(Func<T> factory) where T : notnull =>
            new(() => factory(), true);

        public static Registration Transient<T>(Func<T> factory) where T : notnull =>
            new(() => factory(), false);
    }
}
