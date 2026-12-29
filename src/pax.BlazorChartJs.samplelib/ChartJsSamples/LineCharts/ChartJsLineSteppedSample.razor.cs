using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.LineCharts;

public partial class ChartJsLineSteppedSample
{
    private readonly ChartJsConfig config = new()
    {
        Type = ChartType.line,
        Data = new ChartJsData
        {
            Labels = [.. DayLabels],
            Datasets =
            [
                new LineDataset
                {
                    Label = "Dataset",
                    Data = RandomNumbers(DayLabels.Length),
                    BorderColor = Red,
                    Fill = false,
                    Stepped = true,
                },
            ],
        },
        Options = new ChartJsOptions
        {
            Responsive = true,
            Interaction = new Interactions { Intersect = false, Axis = "x" },
            Plugins = new Plugins
            {
                Title = new Title
                {
                    Display = true,
                    Text = ChartJsFunction.FromName("lineSteppedTitle"),
                },
            },
        },
    };

    private IReadOnlyList<ChartJsDocsAction> actions = [];

    protected override string SampleId => "stepped";

    protected override string Title => "Stepped Line Charts";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/line/stepped.html";

    protected override ChartJsConfig Config => config;

    protected override IReadOnlyList<ChartJsDocsAction> Actions => actions;

    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        actions = CreateSteppedActions();
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private SampleCode UpdateCode() => SampleCode.DatasetProperty(Config, "Stepped", ((LineDataset)Config.Data.Datasets[0]).Stepped);

    private ChartJsDocsAction[] CreateSteppedActions()
    {
        return
        [
            CreateAction("step-false", "Step: false (default)", () => SetStepped(false)),
            CreateAction("step-true", "Step: true", () => SetStepped(true)),
            CreateAction("step-before", "Step: before", () => SetStepped("before")),
            CreateAction("step-after", "Step: after", () => SetStepped("after")),
            CreateAction("step-middle", "Step: middle", () => SetStepped("middle")),
        ];
    }

    private void SetStepped(object stepped)
    {
        UpdateLineDatasets(dataset => dataset.Stepped = stepped);
    }

    private const string Callbacks =
        """
        // Register this once with AddChartJs in the host app.
        options.ChartJsCallbacksModuleLocation = "/_content/pax.BlazorChartJs.samplelib/chartJsCallbacks.js";

        // chartJsCallbacks.js
        const callbacks = Object.assign(Object.create(null), {
          lineSteppedTitle(context) {
            return `Step ${context.chart.data.datasets[0].stepped} Interpolation`;
          }
        });

        export const chartJsCallbacks = Object.freeze(callbacks);
        """;
}
