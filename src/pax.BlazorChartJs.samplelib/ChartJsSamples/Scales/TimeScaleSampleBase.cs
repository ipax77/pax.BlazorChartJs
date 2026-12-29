using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using static pax.BlazorChartJs.samplelib.ChartJsSamples.Scales.ScaleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

public abstract class TimeScaleSampleBase : ChartJsDocsBaseComponent, IAsyncDisposable
{
    private const string TimeAdapterModule = "./_content/pax.BlazorChartJs.samplelib/timeChart.js";

    private IJSObjectReference? timeAdapterModule;
    private bool loadingTimeAdapter;
    private bool timeAdapterReady;

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    protected ChartJsConfig Config { get; } = CreateTimeAdapterBootstrapConfig();

    protected abstract ChartJsConfig CreateTimeConfig();

    protected async Task HandleChartEvent(ChartJsEvent chartJsEvent)
    {
        if (timeAdapterReady || loadingTimeAdapter || chartJsEvent is not ChartJsInitEvent)
        {
            return;
        }

        loadingTimeAdapter = true;
        timeAdapterModule = await JSRuntime.InvokeAsync<IJSObjectReference>("import", TimeAdapterModule).ConfigureAwait(false);
        await timeAdapterModule.InvokeVoidAsync("registerPlugin").ConfigureAwait(false);
        CopyConfig(CreateTimeConfig(), Config);
        timeAdapterReady = true;
        QueueCodeHighlight();
        Config.ReinitializeChart();
    }

    public async ValueTask DisposeAsync()
    {
        if (timeAdapterModule is not null)
        {
            await timeAdapterModule.DisposeAsync().ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }

    private static ChartJsConfig CreateTimeAdapterBootstrapConfig()
    {
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = ["Loading"],
                Datasets =
                [
                    CreateLineDataset("Loading", Grey, "rgba(201, 203, 207, 0.5)", [0]),
                ],
            },
            Options = new ChartJsOptions
            {
                Responsive = true,
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = "Loading time adapter" },
                },
            },
        };
    }

    private static void CopyConfig(ChartJsConfig source, ChartJsConfig target)
    {
        target.Type = source.Type;
        target.Data = source.Data;
        target.Options = source.Options;
    }
}
