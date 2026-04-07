namespace ShowCase.InteractiveServer.Services;

public interface ISingletonCounter
{
    int Count { get; }
    void Increment();
}

public class SingletonCounter : ISingletonCounter
{
    private int _count;
    public int Count => _count;
    public void Increment() => Interlocked.Increment(ref _count);
}
