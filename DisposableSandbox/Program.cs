using DisposableSandbox;

var disposable = DisposableUnion<SomeDisposable>.Create(new(42));
// or
// var disposable = DisposableUnion<SomeDisposable>.Disposed();

var res = disposable switch
{
    NotDisposed<SomeDisposable> val => val.D.Num.ToString(),
    Disposed => "disposed"
};
Console.WriteLine(res);

disposable.Dispose();
if (disposable is NotDisposed<SomeDisposable> notDisposed)
{
    Console.WriteLine(notDisposed.D.Num);
    Console.WriteLine(disposable.IsDisposed);
}

if (disposable.TryUnwrap(out var result))
{
    Console.WriteLine(result?.Num);
}

internal record SomeDisposable(int Num) : IDisposable
{
    public void Dispose()
    {
    }
}