namespace ShowCase.InteractiveServer.Services;

public class CounterState
{
    public int Count { get; private set; }
    public int NavigationCount { get; set; }
    public DateTime LastUpdated { get; private set; } = DateTime.Now;

    public void Increment(int amount = 1)
    {
        Count += amount;
        LastUpdated = DateTime.Now;
    }

    public void Reset()
    {
        Count = 0;
        LastUpdated = DateTime.Now;
    }
}
