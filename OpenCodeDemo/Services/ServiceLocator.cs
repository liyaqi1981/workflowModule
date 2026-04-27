namespace OpenCodeDemo.Services;

public static class ServiceLocator
{
    private static IServiceRegistry? _registry;
    private static ILogService? _log;

    public static void Initialize(IServiceRegistry registry, ILogService log)
    {
        _registry = registry;
        _log = log;
    }

    public static IServiceRegistry Registry => _registry ?? throw new InvalidOperationException("ServiceLocator not initialized");
    public static ILogService Log => _log ?? throw new InvalidOperationException("ServiceLocator not initialized");
}
