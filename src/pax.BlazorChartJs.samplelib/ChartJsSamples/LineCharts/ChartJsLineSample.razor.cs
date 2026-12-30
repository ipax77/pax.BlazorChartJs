using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.LineCharts;

public partial class ChartJsLineSample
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
                },
                new LineDataset
                {
                    Label = "Dataset 2",
                    Data = RandomNumbers(),
                    BorderColor = Blue,
                    BackgroundColor = BlueTransparent,
                },
            ],
        },
        Options = new ChartJsOptions
        {
            Responsive = true,
            Plugins = new Plugins
            {
                Legend = new Legend { Position = "top" },
                Title = new Title { Display = true, Text = "Chart.js Line Chart" },
            },
        },
    };

    private IReadOnlyList<ChartJsDocsAction> actions = [];

    protected override string SampleId => "line";

    protected override string Title => "Line Chart";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/line/line.html";

    protected override ChartJsConfig Config => config;

    protected override IReadOnlyList<ChartJsDocsAction> Actions => actions;

    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        actions = CreateFullDatasetActions();
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
