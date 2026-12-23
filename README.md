# Union Type based Disposable Design Sandbox

[![dotnet](https://github.com/drumath2237/DisposableSandbox/actions/workflows/dotnet.yaml/badge.svg)](https://github.com/drumath2237/DisposableSandbox/actions/workflows/dotnet.yaml)

## About

Toy implementation of a Disposable type that can check strictly wheather it has already disposed when it is used.

Example of existing `IDisposable`

```cs
public void Handler() {
    // no dispose check, but no compile error.
    // if(IsDisposed) return;
    // or
    // if(_someDisposable == null) return;
    // or ...
    
    _someDisposable.SomeOps();
}

public void Dispose() {
    _someDisposable?.Dispose();

    // forgot set null, but no error
    // _someDisposable = null;
}
```

Suggested Union Type based `DisposableUnion<T>`

```cs
public void Handler() {
    // _someDisposable.SomeOps() <-- error!

    // need dispose-check before use
    var str = _someDisposable switch {
        NotDisposed<AnotherDisposable> val => val.D.SomeOps(),
        Disposed => "already disposed",
    }
}

public void Dispose() {
    _someDisposable.Dispose();
    // _someDisposable is changed `NotDisposed<T>` -> `Disposed`
}
```

API Design

```cs
public record Disposed;
public record NotDisposed<T>(T D) where T : IDisposable;
public union DisposableUnion<T>(Disposed, NotDisposed<T>) : IDisposable
    where T : IDisposable
{
    public static DisposableUnion<T> Create(T val);
    public static DisposableUnion<T> Disposed();
    public bool IsDisposed { get; }
    public bool TryUnwrap(out T? result);
    public void Dispose();
}
```

## Tested Environment

- Windows 11 Home
- .NET SDK 11.0.101 / C# 15

## Install & Usage

```sh
# build
dotnet build

# run
dotnet run --project DisposableSandbox
```

## Author

[@drumath2237](https://x.com/ninisan_drumath)
