# ASP.NET Core 8 Dependency Injection
The core idea: whenever a variable of type `T` is required, the DI system automatically provides an instance compatible with `T`.

## Injection Patterns

### Direct (Anti-pattern, avoid in production)
```csharp
// IServerceProvider.GetRequiredService<T>()
var service = provider.GetRequiredService<T>();
```

### Constructor Injection
```csharp
public class MyClass {
    public MyClass(T service) { /* ... */ }
}
```

### Method Parameter Injection
```csharp
([FromServices] T service) => { /* ... */ }
```

### Razor Page Injection
```csharp
@inject T service
```

## Lifetimes
- **Singleton**: One instance for the entire app.
- **Transient**: New instance every time.
- **Scoped**: One instance per scope (e.g., per web request).


## Registration
**Resolution:**  
When a service of type `T` is requested, the DI container resolves and provides an appropriate instance based on the registration and lifetime.

### Registration Patterns
- `Add{Lifetime}<T, TImplementation>()`
    - `TryAdd{Lifetime}<T, TImplementation>()` (only if not already registered)
- `AddSingleton<T>(instance)` (Singleton only)
- `Add{Lifetime}<T>(Func<IServiceProvider, T>)`
- Generic: `AddScoped(typeof(IG<>), typeof(G<>))`

### Register multiple implementations
- Use `IEnumerable<T>` to inject all.
- Registration order determines resolution order.
```csharp
services.TryAddEnumerable(
    new ServiceDescriptor(typeof(T), typeof(TImplementation1), ServiceLifetime.Singleton)
);
services.TryAddEnumerable(ServiceDescriptor.Scoped<T, TImplementation12>());
```
- To get a specific implementation:
```csharp
IEnumerable<T> all = provider.GetServices<T>();
var specific = all.OfType<TImplementation12>().FirstOrDefault();
```

### Dependency Lifetime Warning
- Avoid having long-lived services hold references to short-lived services (can cause memory leaks).

## Special Usage
### Factory Delegate Injection
- Register a factory delegate to create instances on demand.
```csharp

services.AddTransient<Func<T>>(sp => () => /* return instance compatible with T */);
```
- Usage:
```csharp
public class NeedsFactory {
    public NeedsFactory(Func<T> factory) { T service = factory() }
}
```

### Options Pattern
- Register options:
```csharp
services.Configure<MyOptions>(opt => opt.SomeField = "value");
```
- Inject options:
```csharp
public MyClass(IOptions<MyOptions> options) { /* ... */ }
```
- For scoped or change-tracking scenarios:
    - `IOptionsSnapshot<TOptions>` (scoped)
    - `IOptionsMonitor<TOptions>` (change-tracking)

## Best Practices
- Prefer constructor injection.
- Avoid direct use of `IServiceProvider` except for advanced scenarios.
- Use `TryAdd`/`TryAddEnumerable` to prevent duplicate registrations.
- Use `IEnumerable<T>` for plugin/strategy patterns.
- Be mindful of service lifetimes to avoid memory leaks.