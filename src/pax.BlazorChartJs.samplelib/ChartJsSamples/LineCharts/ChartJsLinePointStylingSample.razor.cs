using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.LineCharts;

public partial class ChartJsLinePointStylingSample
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
                    BackgroundColor = RedTransparent,
                    PointStyle = "circle",
                    PointRadius = 10,
                    PointHoverRadius = 15,
                },
            ],
        },
        Options = new ChartJsOptions
        {
            Responsive = true,
            Plugins = new Plugins
            {
                Title = new Title
                {
                    Display = true,
                    Text = ChartJsFunction.FromName("linePointStyleTitle"),
                },
            },
        },
    };

    private IReadOnlyList<ChartJsDocsAction> actions = [];

    protected override string SampleId => "point-styling";

    protected override string Title => "Point Styling";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/line/point-styling.html";

    protected override ChartJsConfig Config => config;

    protected override IReadOnlyList<ChartJsDocsAction> Actions => actions;

    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        actions = CreatePointStyleActions();
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private SampleCode UpdateCode() => SampleCode.DatasetProperty(Config, "PointStyle", ((LineDataset)Config.Data.Datasets[0]).PointStyle);

    private ChartJsDocsAction[] CreatePointStyleActions()
    {
        return
        [
            CreateAction("point-style-circle", "pointStyle: circle (default)", () => SetPointStyle("circle")),
            CreateAction("point-style-cross", "pointStyle: cross", () => SetPointStyle("cross")),
            CreateAction("point-style-cross-rot", "pointStyle: crossRot", () => SetPointStyle("crossRot")),
            CreateAction("point-style-dash", "pointStyle: dash", () => SetPointStyle("dash")),
            CreateAction("point-style-line", "pointStyle: line", () => SetPointStyle("line")),
            CreateAction("point-style-rect", "pointStyle: rect", () => SetPointStyle("rect")),
            CreateAction("point-style-rect-rounded", "pointStyle: rectRounded", () => SetPointStyle("rectRounded")),
            CreateAction("point-style-rect-rot", "pointStyle: rectRot", () => SetPointStyle("rectRot")),
            CreateAction("point-style-star", "pointStyle: star", () => SetPointStyle("star")),
            CreateAction("point-style-triangle", "pointStyle: triangle", () => SetPointStyle("triangle")),
            CreateAction("point-style-false", "pointStyle: false", () => SetPointStyle(false)),
        ];
    }

    private void SetPointStyle(object pointStyle)
    {
        UpdateLineDatasets(dataset => dataset.PointStyle = pointStyle);
    }

    private const string Callbacks =
        """
        // Register this once with AddChartJs in the host app.
        options.ChartJsCallbacksModuleLocation = "/_content/pax.BlazorChartJs.samplelib/chartJsCallbacks.js";

        // chartJsCallbacks.js
        const callbacks = Object.assign(Object.create(null), {
          linePointStyleTitle(context) {
            return `Point Style: ${context.chart.data.datasets[0].pointStyle}`;
          }
        });

        export const chartJsCallbacks = Object.freeze(callbacks);
        """;
}
