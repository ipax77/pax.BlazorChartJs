using pax.BlazorChartJs.BlazorLegend;

namespace pax.BlazorChartJs;

// A config belongs to one mounted chart. Legend components may mount on either
// side of it, or be conditionally rendered after initialization.
internal sealed class LegendBinding
{
    private readonly HashSet<LegendComponentBase> listeners = [];
    private int generation;
    private bool highlightFromChart;

    internal ChartComponent? Chart { get; private set; }

    internal ValueTask AttachAsync(ChartComponent chart)
    {
        Chart = chart;
        Receive(generation, [], null);
        return RefreshAsync(force: listeners.Count != 0);
    }

    internal void Detach(ChartComponent chart)
    {
        if (Chart == chart)
        {
            Chart = null;
            Receive(++generation, [], null);
        }
    }

    internal ValueTask SubscribeAsync(LegendComponentBase listener) =>
        RefreshAsync(force: listeners.Add(listener));

    internal ValueTask UnsubscribeAsync(LegendComponentBase listener)
    {
        listeners.Remove(listener);
        return RefreshAsync(force: listeners.Count == 0);
    }

    private ValueTask RefreshAsync(bool force)
    {
        bool enabled = listeners.Any(listener => listener.HighlightFromChart);
        if (!force && enabled == highlightFromChart)
        {
            return ValueTask.CompletedTask;
        }

        highlightFromChart = enabled;
        return Chart?.WatchLegendAsync(++generation, listeners.Count != 0, enabled) ?? ValueTask.CompletedTask;
    }

    internal void Receive(int subscription, ChartJsLegendItem[]? items, string? chartKey)
    {
        if (subscription != generation)
        {
            return;
        }

        foreach (var listener in listeners)
        {
            if (items != null || listener.HighlightFromChart)
            {
                listener.ReceiveLegend(items, listener.HighlightFromChart ? chartKey : null);
            }
        }
    }
}
