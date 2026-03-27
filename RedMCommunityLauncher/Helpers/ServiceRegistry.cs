namespace RedMCommunityLauncher.Helpers;

public sealed class ServiceRegistry
{
    private readonly Dictionary<Type, object> _singletons = new();
    private readonly Dictionary<Type, Func<ServiceRegistry, object>> _transients = new();

    public void AddSingleton<TService>(TService instance) where TService : class
    {
        _singletons[typeof(TService)] = instance;
    }

    public void AddSingleton<TService>(Func<ServiceRegistry, TService> factory) where TService : class
    {
        _singletons[typeof(TService)] = new Lazy<TService>(() => factory(this));
    }

    public void AddTransient<TService>(Func<ServiceRegistry, TService> factory) where TService : class
    {
        _transients[typeof(TService)] = registry => factory(registry);
    }

    public TService GetService<TService>() where TService : class
    {
        var serviceType = typeof(TService);

        if (_singletons.TryGetValue(serviceType, out var singleton))
        {
            if (singleton is Lazy<TService> lazy)
            {
                return lazy.Value;
            }

            return (TService)singleton;
        }

        if (_transients.TryGetValue(serviceType, out var transient))
        {
            return (TService)transient(this);
        }

        throw new InvalidOperationException($"Service not registered: {serviceType.FullName}");
    }
}
