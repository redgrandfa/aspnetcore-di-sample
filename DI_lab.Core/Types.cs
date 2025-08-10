namespace DI_lab.Core;

public class LifetimeChecker
{
    static int i = 0;
    protected int id;
    protected LifetimeChecker() => id = i++;
    public virtual void ShowId(string name) => Console.WriteLine($"{name} instance: {id}");
}

public interface I1 { public void ShowId(); }
public class C1 : LifetimeChecker, I1
{
    public void ShowId() => base.ShowId(nameof(C1));
}

public interface I2 { public void ShowId(); }
public class C2 : LifetimeChecker, I2
{
    public void ShowId() => base.ShowId(nameof(C2));
}

public interface I3 { public void ShowId(); }
public class C3 : LifetimeChecker, I3
{
    public void ShowId() => base.ShowId(nameof(C3));
}

public interface I4 { public void ShowId(); }
public class C4 : LifetimeChecker, I4
{
    public void ShowId() => base.ShowId(nameof(C4));
}

public interface I5 { public void ShowId(); }
public class C5 : LifetimeChecker, I5
{
    public void ShowId() => base.ShowId(nameof(C5));
}

public interface I6 { public void ShowId(); }
public class C6 : LifetimeChecker, I6
{
    public void ShowId() => base.ShowId(nameof(C6));
}
public class C66 : LifetimeChecker, I6
{
    public void ShowId() => base.ShowId(nameof(C66));
}

public interface IG<T> { public void ShowId(); }
public class G<T> : LifetimeChecker, IG<T>
{
    public void ShowId() => base.ShowId($"{nameof(G<T>)}<{typeof(T).Name}>");
}

// Options pattern
public class MyOptions : LifetimeChecker
{
    public void ShowId() => base.ShowId($"{nameof(MyOptions)}");

    public string S { get; set; }
}

// -----------

public interface I7_Scoped { public void ShowId(); }
public class C7withDependency : LifetimeChecker, I7_Scoped
{
    public C8_Singleton c8;
    public C9_Scoped c9;
    public C10_Transient c10;

    public C7withDependency(C8_Singleton c8, C9_Scoped c9, C10_Transient c10) // Injection via constructor 
    {
        this.c8 = c8;
        this.c9 = c9;
        this.c10 = c10;
    }

    public void ShowId() => base.ShowId(nameof(C7withDependency));
}
public class C8_Singleton { }
public class C9_Scoped { }
public class C10_Transient { }



