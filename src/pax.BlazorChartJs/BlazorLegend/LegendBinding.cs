using pax.BlazorChartJs.BlazorLegend;

namespace pax.BlazorChartJs;

// A config belongs to one mounted chart. Legend components may mount on either
// side of it, or be conditionally rendered after initialization.
internal sealed class LegendBinding
{
    private event Action<ChartJsLegendItem[]?, string?>? Changed;
    private int generation;

    internal ChartComponent? Chart { get; private set; }

    internal ValueTask AttachAsync(ChartComponent chart)
    {
        Chart = chart;
        if (Changed is null)
        {
            return ValueTask.CompletedTask;
        }

        Changed([], null);
        return chart.WatchLegendAsync(++generation, true);
    }

    internal void Detach(ChartComponent chart)
    {
        if (Chart == chart)
        {
            Chart = null;
            generation++;
            Changed?.Invoke([], null);
        }
    }

    internal ValueTask SubscribeAsync(Action<ChartJsLegendItem[]?, string?> listener)
    {
        Changed += listener;
        return Chart?.WatchLegendAsync(++generation, true) ?? ValueTask.CompletedTask;
    }

    internal ValueTask UnsubscribeAsync(Action<ChartJsLegendItem[]?, string?> listener)
    {
        Changed -= listener;
        return Changed is null && Chart != null
            ? Chart.WatchLegendAsync(++generation, false)
            : ValueTask.CompletedTask;
    }

    internal void Receive(int subscription, ChartJsLegendItem[]? items, string? chartKey)
    {
        if (subscription == generation)
        {
            Changed?.Invoke(items, chartKey);
        }
    }
}
