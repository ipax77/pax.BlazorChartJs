using System.Collections.Concurrent;
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace pax.BlazorChartJs.servertest;

public sealed class CircuitObservations
{
    public ConcurrentDictionary<string, ProbeState> States { get; } = new();
}

public sealed record ProbeState(int Connections, int DisconnectUpdates);

public sealed class DisconnectProbe(CircuitObservations observations) : CircuitHandler
{
    public string Id { get; } = Guid.NewGuid().ToString("N");
    public Func<Task>? Update { get; set; }

    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        observations.States.AddOrUpdate(Id, new ProbeState(1, 0), (_, state) => state with { Connections = state.Connections + 1 });
        return Task.CompletedTask;
    }

    public override async Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        if (Update is { } update)
        {
            await update();
            observations.States.AddOrUpdate(Id, new ProbeState(0, 1), (_, state) => state with { DisconnectUpdates = state.DisconnectUpdates + 1 });
        }
    }
}
