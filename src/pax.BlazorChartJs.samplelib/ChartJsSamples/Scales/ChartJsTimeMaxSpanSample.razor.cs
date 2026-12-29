using static pax.BlazorChartJs.samplelib.ChartJsSamples.Scales.ScaleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

public partial class ChartJsTimeMaxSpanSample
{

    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("randomize", "Randomize", Randomize)
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    protected override ChartJsConfig CreateTimeConfig()
    {
        var config = new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Datasets =
                [
                    CreateLineDataset("Dataset 1", Red, RedTransparent, TimePointData([60, 55, 80, 81], [0, 2, 4, 6])),
                    CreateLineDataset("Dataset 2", Blue, BlueTransparent, TimePointData([40, 45, 55, 75], [0, 2, 5, 6])),
                ],
            },
            Options = CreateTimeMaxSpanOptions(),
        };

        if (config.Options.Scales?.X is TimeCartesianAxis timeAxis)
        {
            timeAxis.Ticks!.Font = ChartJsFunction.FromName("timeMaxSpanMajorTickFont");
        }

        return config;
    }

    private static ChartJsOptions CreateTimeMaxSpanOptions()
    {
        return new ChartJsOptions
        {
            SpanGaps = 172800000,
            Responsive = true,
            Interaction = new Interactions { Mode = "nearest" },
            Plugins = new Plugins
            {
                Title = new Title { Display = true, Text = "Chart.js Time - spanGaps: 172800000 (2 days in ms)" },
            },
            Scales = new ChartJsOptionsScales
            {
                X = new TimeCartesianAxis
                {
                    Type = "time",
                    Display = true,
                    Title = new Title { Display = true, Text = "Date" },
                    Ticks = new TimeCartesianAxisTicks
                    {
                        AutoSkip = false,
                        MaxRotation = 0,
                        Major = new { enabled = true },
                    },
                },
                Y = new LinearAxis
                {
                    Display = true,
                    Title = new Title { Display = true, Text = "value" },
                },
            },
        };
    }

    private const string TimeCallbacksCode =
        """
        // Register this once with AddChartJs in the host app.
        options.ChartJsCallbacksModuleLocation = "/_content/pax.BlazorChartJs.samplelib/chartJsCallbacks.js";

        // chartJsCallbacks.js
        const callbacks = Object.assign(Object.create(null), {
          timeMaxSpanMajorTickFont(context) {
            return context.tick && context.tick.major
              ? { weight: 'bold' }
              : undefined;
          }
        });

        export const chartJsCallbacks = Object.freeze(callbacks);
        """;

    private void Randomize() => SampleUpdates.SetData(Config, (_, index) =>
        TimePointData(index == 0 ? [60, 55, 80, 81] : [40, 45, 55, 75], index == 0 ? [0, 2, 4, 6] : [0, 2, 5, 6]));

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
