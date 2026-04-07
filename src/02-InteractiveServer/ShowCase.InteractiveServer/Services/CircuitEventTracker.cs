using Microsoft.AspNetCore.Components.Server.Circuits;

namespace ShowCase.InteractiveServer.Services;

public class CircuitEventRecord
{
    public string Name { get; set; } = string.Empty;
    public DateTime Time { get; set; } = DateTime.Now;
}

public class CircuitEventTracker
{
    public List<CircuitEventRecord> Events { get; } = [];

    public void Track(string eventName) =>
        Events.Add(new CircuitEventRecord { Name = eventName });
}

public class ShowCaseCircuitHandler(CircuitEventTracker tracker) : CircuitHandler
{
    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        tracker.Track($"OnCircuitOpened — Id: {circuit.Id[..8]}...");
        return Task.CompletedTask;
    }

    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        tracker.Track("OnConnectionUp (connesso)");
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        tracker.Track("OnConnectionDown (connessione persa)");
        return Task.CompletedTask;
    }

    public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        tracker.Track("OnCircuitClosed (circuito chiuso)");
        return Task.CompletedTask;
    }
}
