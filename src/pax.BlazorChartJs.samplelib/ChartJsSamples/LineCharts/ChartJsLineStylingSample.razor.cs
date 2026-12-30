using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.LineCharts;

public partial class ChartJsLineStylingSample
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
                    Label = "Unfilled",
                    Fill = false,
                    BackgroundColor = Blue,
                    BorderColor = Blue,
                    Data = RandomNumbers(),
                },
                new LineDataset
                {
                    Label = "Dashed",
                    Fill = false,
                    BackgroundColor = Green,
                    BorderColor = Green,
                    BorderDash = new List<double> { 5, 5 },
                    Data = RandomNumbers(),
                },
                new LineDataset
                {
                    Label = "Filled",
                    BackgroundColor = Red,
                    BorderColor = Red,
                    Data = RandomNumbers(),
                    Fill = true,
                },
            ],
        },
        Options = new ChartJsOptions
        {
            Responsive = true,
            Plugins = new Plugins
            {
                Title = new Title { Display = true, Text = "Chart.js Line Chart" },
            },
            Interaction = new Interactions { Mode = "index", Intersect = false },
            Scales = new ChartJsOptionsScales
            {
                X = new ChartJsAxis
                {
                    Display = true,
                    Title = new Title { Display = true, Text = "Month" },
                },
                Y = new ChartJsAxis
                {
                    Display = true,
                    Title = new Title { Display = true, Text = "Value" },
                },
            },
        },
    };

    protected override string SampleId => "styling";

    protected override string Title => "Line Styling";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/line/styling.html";

    protected override ChartJsConfig Config => config;

    protected override IReadOnlyList<ChartJsDocsAction> Actions => NoActions;

    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config)];
    }
}
