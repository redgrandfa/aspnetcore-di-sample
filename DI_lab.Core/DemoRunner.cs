using DI_lab.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;                 // -i Microsoft.Extensions.Options 8.0.2

namespace DI_lab.Web;


// Sample usage in a console app or test method
public static class DemoRunner
{
    public static void Run()
    {
        //ServiceCollection本質上是個 List<ServiceDescriptor> ，是用來建構 DI 容器的註冊清單
        //services.BuildServiceProvider(); // 建立 DI 容器
        //(菜單 vs 廚房)
        var services = new ServiceCollection();
        services.AddAllDemoServices();
        // 容器=負責解析你註冊過的服務的實體
        var provider = services.BuildServiceProvider(); // 根 DI 容器，Singleton 實例放這裡

        // Note:
        // Using IServiceProvider directly (e.g., provider.GetService<T>()) is considered an anti-pattern in production code.

        // It breaks the principle of explicit dependencies.
        // Makes code harder to test and maintain.
        // Prefer constructor injection or method injection.


        Console.WriteLine("---- Lifetime demo: ----");
        Console.WriteLine("---- Singleton: ----");
        var a1 = provider.GetRequiredService<I1>(); a1.ShowId();
        var b1 = provider.GetRequiredService<I1>(); b1.ShowId();
        var c1 = provider.GetRequiredService<C1>(); c1.ShowId();
        //Console.WriteLine($"1: Same instance? {ReferenceEquals(a1, b1)}");

        Console.WriteLine("---- Transient: ----");
        var a2 = provider.GetRequiredService<I2>(); a2.ShowId();
        var b2 = provider.GetRequiredService<I2>(); b2.ShowId();

        Console.WriteLine("---- Scoped: ----");
        // 在「root provider」中，也是一個 scope
        var a3 = provider.GetRequiredService<I3>(); a3.ShowId();
        var b3 = provider.GetRequiredService<I3>(); b3.ShowId();

        // 建立了一個 新的 scope 
        using (IServiceScope scope = provider.CreateScope()) 
        {
            // IServiceScope 是容器的「子空間」，實現 Scoped 的物件隔離
            // 作用域限定的 DI resolver
            // 想像成 root container 的一個「作用域快照」加上作用域管理功能。
            var c3 = scope.ServiceProvider.GetRequiredService<I3>(); c3.ShowId();
            var d3 = scope.ServiceProvider.GetRequiredService<I3>(); d3.ShowId();
        }

        Console.WriteLine("---- Different registry way: ----");
        Console.WriteLine("---- .AddSingleton<T>(inctance)  ----");
        provider.GetRequiredService<I4>().ShowId();

        Console.WriteLine("---- .Add__<T>( Func<IServiceProvider, T> )  ----");
        provider.GetRequiredService<I5>().ShowId();

        Console.WriteLine("---- Generic  ----");
        provider.GetRequiredService<IG<string>>().ShowId();

        Console.WriteLine("---- Options Pattern ----");
        var options1 = provider.GetRequiredService<IOptions<MyOptions>>().Value; options1.ShowId();
        var options2 = provider.GetRequiredService<IOptions<MyOptions>>().Value; options2.ShowId();
        Console.WriteLine($"MyOptions.S: {options1.S}");

        // var optionsSnapshot = provider.GetRequiredService<IOptionsSnapshot<MyOptions>>().Value;
        // optionsSnapshot.ShowId();

        // var optionsMonitor = provider.GetRequiredService<IOptionsMonitor<MyOptions>>().CurrentValue;
        // optionsMonitor.ShowId();

        Console.WriteLine("---- Inject IEnumerable<T> ----");
        var _ = (IServiceProvider sp) =>
        {
            IEnumerable<I6> i6s = sp.GetServices<I6>();
            foreach (var svc in i6s) //The order in IEnumerable<T> matches the registration order in ServiceCollection.
            {
                svc.ShowId();
            }

            // To resolve a specific implementation:
            var c66 = i6s.OfType<C66>().FirstOrDefault();
            c66?.ShowId();
        };


        _(provider);
        using (var scope = provider.CreateScope())
        {
            _(scope.ServiceProvider);
        }


        Console.WriteLine("---- Injection via constructor  ----");
        provider.GetRequiredService<I7_Scoped>().ShowId();
    }
}
