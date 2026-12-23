namespace DisposableSandbox;

public record Disposed;

public record NotDisposed<T>(T D) where T : IDisposable;

public union DisposableUnion<T>(Disposed, NotDisposed<T>) : IDisposable
    where T : IDisposable
{
    public static DisposableUnion<T> Create(T val) => new NotDisposed<T>(val);
    public static DisposableUnion<T> Disposed() => new Disposed();

    public bool IsDisposed => this is Disposed;

    public bool TryUnwrap(out T? result)
    {
        if (this is NotDisposed<T> notDisposed)
        {
            result = notDisposed.D;
            return true;
        }

        result = default;
        return false;
    }

    public void Dispose()
    {
        if (this is NotDisposed<T> notDisposed)
        {
            notDisposed.D.Dispose();
            this = new Disposed();
        }
    }
}