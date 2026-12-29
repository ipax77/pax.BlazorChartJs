using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.LineCharts;

public partial class ChartJsLineMultiAxisSample
{
    private readonly ChartJsConfig config = new()
    {
        Type = ChartType.line,
        Data = new ChartJsData
        {
            Labels = [.. InitialMonthLabels],
            Datasets =
            [
                new LineDataset
                {
                    Label = "Dataset 1",
                    Data = RandomNumbers(),
                    BorderColor = Red,
                    BackgroundColor = RedTransparent,
                    YAxisID = "y",
                },
                new LineDataset
                {
                    Label = "Dataset 2",
                    Data = RandomNumbers(),
                    BorderColor = Blue,
                    BackgroundColor = BlueTransparent,
                    YAxisID = "y1",
                },
            ],
        },
        Options = new ChartJsOptions
        {
            Responsive = true,
            Interaction = new Interactions { Mode = "index", Intersect = false },
            Stacked = false,
            Plugins = new Plugins
            {
                Title = new Title { Display = true, Text = "Chart.js Line Chart - Multi Axis" },
            },
            Scales = new ChartJsOptionsScales
            {
                Y = new CartesianAxis { Type = "linear", Display = true, Position = "left" },
                Y1 = new CartesianAxis
                {
                    Type = "linear",
                    Display = true,
                    Position = "right",
                    Grid = new ChartJsGrid { DrawOnChartArea = false },
                },
            },
        },
    };

    private IReadOnlyList<ChartJsDocsAction> actions = [];

    protected override string SampleId => "multi-axis";

    protected override string Title => "Multi Axis Line Chart";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/line/multi-axis.html";

    protected override ChartJsConfig Config => config;

    protected override IReadOnlyList<ChartJsDocsAction> Actions => actions;

    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        actions = CreateRandomizeNumbersActions();
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
