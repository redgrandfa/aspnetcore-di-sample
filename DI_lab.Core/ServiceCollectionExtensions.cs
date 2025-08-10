using Microsoft.Extensions.DependencyInjection;     // -i Microsoft.Extensions.DependencyInjection 8.0.1
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DI_lab.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAllDemoServices(this IServiceCollection services)
    {
        // 1. .Add__<T, TImplementation>() 
        //lifetimes: 
        //  Singleton
        //  Transient
        //  Scoped
        services.AddSingleton<C1 >();
        services.AddSingleton<I1, C1>();
        services.AddTransient<I2, C2>();
        services.AddScoped<I3, C3>();

        // 1-1. .TryAdd__<T, TImplementation>()   : 沒註冊過的T才註冊
        Microsoft.Extensions.DependencyInjection.Extensions.ServiceCollectionDescriptorExtensions
            .TryAddTransient<I1, C1>(services); // ignored
        services.TryAddScoped<I2, C2>();        // ignored
        services.TryAddSingleton<I3, C3>();     // ignored


        // 3. .AddSingleton<T>(instance)  // only singleton
        services.AddSingleton<I4>(new C4());

        // 4. .Add__<T>( Func<IServiceProvider, T> ) 
        services.AddScoped<I5>(sp => new C5() );

        // Register Func<T> as a Factory of T
        // services.AddTransient<Func<C2>>(sp => () => new C2());


        // 5. Generic:
        services.AddScoped(typeof(IG<>), typeof(G<>));

        // 8. Options pattern registration (will be singleton)
        services.Configure<MyOptions>(opt => opt.S = "My S" );

        // 希望：所有符合某種「標準」的物件都被自動收集。
        // inject IEnumerable<I>
        // 應用場景:事件通知/廣播； 策略模式 / Plugin 機制
        // 7. AddEnumerable multiple implementations
        // TryAddEnumerable prevents duplicate registrations of the same implementation type.
        services.TryAddEnumerable(
            new ServiceDescriptor(typeof(I6), typeof(C6), ServiceLifetime.Singleton) // I6, C6已註冊過
        );
        services.TryAddEnumerable(ServiceDescriptor.Scoped<I6, C6>()); // 即便週期不同，因為以註冊過這一對 This one is ignored
        services.TryAddEnumerable(ServiceDescriptor.Scoped<I6, C66>());

        // Dependency:
        // 不該讓長壽物件持有短壽物件的參考，避免短壽物件被「誤留存」導致記憶體洩漏。
        // 短壽命物件會被 長壽物件 持續引用，導致它們的生命週期「延長」
        services.AddScoped<I7_Scoped, C7withDependency>();
        services.AddSingleton<C8_Singleton>();
        services.AddScoped<C9_Scoped>();
        services.AddTransient<C10_Transient>();

        return services;
    }
}


// Options Pattern
// You demonstrate IOptions<T>. Consider showing IOptionsSnapshot<T> and IOptionsMonitor<T> for scoped and change-tracking scenarios.

// TryAdd : preventing duplicate registrations

// Disposal
// Show how DI handles disposal of IDisposable services.


// Unit Testing
// Show how to use DI for easier unit testing (mocking dependencies).


