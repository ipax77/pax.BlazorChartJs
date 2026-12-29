using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.LineCharts;

public partial class ChartJsLineInterpolationSample
{
    private readonly ChartJsConfig config = new()
    {
        Type = ChartType.line,
        Data = new ChartJsData
        {
            Labels = [.. InterpolationLabels],
            Datasets =
            [
                new LineDataset
                {
                    Label = "Cubic interpolation (monotone)",
                    Data = InterpolationData(),
                    BorderColor = Red,
                    Fill = false,
                    CubicInterpolationMode = "monotone",
                    Tension = 0.4,
                },
                new LineDataset
                {
                    Label = "Cubic interpolation",
                    Data = InterpolationData(),
                    BorderColor = Blue,
                    Fill = false,
                    Tension = 0.4,
                },
                new LineDataset
                {
                    Label = "Linear interpolation (default)",
                    Data = InterpolationData(),
                    BorderColor = Green,
                    Fill = false,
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
                    Text = "Chart.js Line Chart - Cubic interpolation mode",
                },
            },
            Interaction = new Interactions { Intersect = false },
            Scales = new ChartJsOptionsScales
            {
                X = new ChartJsAxis
                {
                    Display = true,
                    Title = new Title { Display = true },
                },
                Y = new ChartJsAxis
                {
                    Display = true,
                    Title = new Title { Display = true, Text = "Value" },
                    SuggestedMin = -10,
                    SuggestedMax = 200,
                },
            },
        },
    };

    protected override string SampleId => "interpolation";

    protected override string Title => "Interpolation Modes";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/line/interpolation.html";

    protected override ChartJsConfig Config => config;

    protected override IReadOnlyList<ChartJsDocsAction> Actions => NoActions;

    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config)];
    }
}
