using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Advanced;

public sealed partial class ChartJsAdvancedDataDecimationSample : ChartJsAdvancedDataDecimationSampleBase
{
}

public abstract class ChartJsAdvancedDataDecimationSampleBase : ChartJsDocsBaseComponent, IAsyncDisposable
{
    private const int PointCount = 100_000;
    private const long PointIntervalMilliseconds = 30000;
    private const string TimeAdapterModule = "./_content/pax.BlazorChartJs.samplelib/timeChart.js";
    private const string LargeDatasetId = "large-dataset";
    private const string Red = "rgb(255, 99, 132)";
    private static readonly DateTimeOffset Start = new(2021, 4, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly ChartJsConfig config = CreateDataDecimationConfig();
    private IJSObjectReference? timeAdapterModule;
    private IReadOnlyList<ChartJsDocsAction> actions = [];
    private bool loadingTimeAdapter;
    private bool timeAdapterReady;

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    [Inject]
    private IOptions<ChartJsSetupOptions> ChartJsSetupOptions { get; set; } = default!;

    protected ChartJsConfig Config => config;

    protected IReadOnlyList<ChartJsDocsAction> Actions => actions;

    protected bool RenderChart => timeAdapterReady;

    protected IReadOnlyList<SampleTab> Tabs =>
    [
        SampleTab.Config(Config),
        new("setup", "Setup", () => SetupCode),
        SampleTab.Update(() => SampleCode.Option("Plugins!.Decimation", "plugins.decimation", Config.Options!.Plugins!.Decimation)),
    ];

    private static readonly SampleCode SetupCode = new(
        """
        const int PointCount = 100000;
        const long PointIntervalMilliseconds = 30000;
        var start = new DateTimeOffset(2021, 4, 1, 0, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();
        var seed = 10u;
        var points = GC.AllocateUninitializedArray<ChartJsPoint>(PointCount);

        for (var i = 0; i < PointCount; i++)
        {
            var max = NextUnit(ref seed) < 0.001 ? 100 : 20;
            var x = start + (i * PointIntervalMilliseconds);
            var y = NextUnit(ref seed) * max;

            points[i] = new ChartJsPoint(x, y);
        }

        static double NextUnit(ref uint seed)
        {
            seed = unchecked((1664525u * seed) + 1013904223u);
            return seed / (double)uint.MaxValue;
        }

        var data = new ChartJsData
        {
            Datasets =
            [
                new LineDataset
                {
                    Id = "large-dataset",
                    Label = "Large Dataset",
                    BorderColor = "rgb(255, 99, 132)",
                    BorderWidth = 1,
                    PointRadius = 0,
                    Data = [],
                },
            ],
        };

        // In the ChartJsInitEvent handler, after creating config and rendering the chart
        config.SetDatasetBinaryData(ChartJsBinaryPayload.FromXY("large-dataset", points));
        """,
        """
        const NUM_POINTS = 100000;
        let seed = 10;
        function nextUnit() {
          seed = (Math.imul(1664525, seed) + 1013904223) >>> 0;
          return seed / 4294967295;
        }

        const start = Date.parse('2021-04-01T00:00:00Z');
        const data = {
          datasets: [{
            label: 'Large Dataset',
            borderColor: 'rgb(255, 99, 132)',
            borderWidth: 1,
            pointRadius: 0,
            data: Array.from({ length: NUM_POINTS }, (_, i) => {
              const max = nextUnit() < 0.001 ? 100 : 20;
              return { x: start + i * 30000, y: nextUnit() * max };
            })
          }]
        };
        """);

    protected override void OnInitialized()
    {
        actions =
        [
            CreateAction("no-decimation", "No decimation (default)", DisableDecimation),
            CreateAction("min-max", "min-max decimation", EnableMinMaxDecimation),
            CreateAction("lttb-50", "LTTB decimation (50 samples)", () => EnableLttbDecimation(50)),
            CreateAction("lttb-500", "LTTB decimation (500 samples)", () => EnableLttbDecimation(500)),
        ];
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && !timeAdapterReady && !loadingTimeAdapter)
        {
            loadingTimeAdapter = true;
            timeAdapterModule = await JSRuntime.InvokeAsync<IJSObjectReference>("import", TimeAdapterModule).ConfigureAwait(false);
            await timeAdapterModule.InvokeVoidAsync("registerPlugin", ChartJsSetupOptions.Value.ChartJsLocation).ConfigureAwait(false);
            timeAdapterReady = true;
            await InvokeAsync(StateHasChanged).ConfigureAwait(false);
        }

        await base.OnAfterRenderAsync(firstRender).ConfigureAwait(false);
    }

    public async ValueTask DisposeAsync()
    {
        if (timeAdapterModule is not null)
        {
            await timeAdapterModule.DisposeAsync().ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }

    protected async Task ChartEventTriggered(ChartJsEvent chartEvent)
    {
        if (chartEvent is not ChartJsInitEvent initEvent
            || initEvent.ChartJsConfigGuid != Config.ChartJsConfigGuid)
        {
            return;
        }

        Config.SetDatasetBinaryData(ChartJsBinaryPayload.FromXY(LargeDatasetId, CreatePointData()));

        await Task.CompletedTask.ConfigureAwait(false);
    }

    private void DisableDecimation()
    {
        var decimation = GetDecimationConfig();
        decimation.Enabled = false;
        Config.UpdateChartOptions();
    }

    private void EnableMinMaxDecimation()
    {
        var decimation = GetDecimationConfig();
        decimation.Enabled = true;
        decimation.Algorithm = "min-max";
        decimation.Samples = null;
        Config.UpdateChartOptions();
    }

    private void EnableLttbDecimation(double samples)
    {
        var decimation = GetDecimationConfig();
        decimation.Enabled = true;
        decimation.Algorithm = "lttb";
        decimation.Samples = samples;
        Config.UpdateChartOptions();
    }

    private DecimationConfig GetDecimationConfig()
    {
        Config.Options ??= new ChartJsOptions();
        Config.Options.Plugins ??= new Plugins();
        Config.Options.Plugins.Decimation ??= new DecimationConfig();
        return Config.Options.Plugins.Decimation;
    }

    private static ChartJsConfig CreateDataDecimationConfig()
    {
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Datasets =
                [
                    new LineDataset
                    {
                        Id = LargeDatasetId,
                        Label = "Large Dataset",
                        BorderColor = Red,
                        BorderWidth = 1,
                        PointRadius = 0,
                        Data = [],
                    },
                ],
            },
            Options = new ChartJsOptions
            {
                Animation = false,
                Parsing = false,
                Interaction = new Interactions
                {
                    Mode = "nearest",
                    Axis = "x",
                    Intersect = false,
                },
                Plugins = new Plugins
                {
                    Decimation = new DecimationConfig
                    {
                        Enabled = false,
                        Algorithm = "min-max",
                    },
                },
                Scales = new ChartJsOptionsScales
                {
                    X = new TimeCartesianAxis
                    {
                        Type = "time",
                        Ticks = new TimeCartesianAxisTicks
                        {
                            Source = "auto",
                            MaxRotation = 0,
                            AutoSkip = true,
                        },
                    },
                },
            },
        };
    }

    private static ChartJsPoint[] CreatePointData()
    {
        var start = Start.ToUnixTimeMilliseconds();
        var seed = 10u;
        var points = GC.AllocateUninitializedArray<ChartJsPoint>(PointCount);

        for (var i = 0; i < PointCount; i++)
        {
            var max = NextUnit(ref seed) < 0.001 ? 100 : 20;
            var x = start + (i * PointIntervalMilliseconds);
            var y = NextUnit(ref seed) * max;

            points[i] = new ChartJsPoint(x, y);
        }

        return points;
    }

    private static double NextUnit(ref uint seed)
    {
        seed = unchecked((1664525u * seed) + 1013904223u);
        return seed / (double)uint.MaxValue;
    }
}
