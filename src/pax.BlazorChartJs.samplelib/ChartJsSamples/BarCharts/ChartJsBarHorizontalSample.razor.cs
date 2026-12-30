using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.BarCharts;

public partial class ChartJsBarHorizontalSample
{
    private readonly ChartJsConfig config = CreateConfig(
        "Chart.js Horizontal Bar Chart",
        "right",
        [
            new BarDataset
            {
                Label = "Dataset 1",
                Data = RandomNumbers(),
                BorderColor = Red,
                BackgroundColor = RedTransparent,
                BorderWidth = 2,
            },
            new BarDataset
            {
                Label = "Dataset 2",
                Data = RandomNumbers(),
                BorderColor = Blue,
                BackgroundColor = BlueTransparent,
                BorderWidth = 2,
            },
        ],
        indexAxis: "y");

    private IReadOnlyList<ChartJsDocsAction> actions = [];

    protected override string SampleId => "horizontal";

    protected override string Title => "Horizontal Bar Chart";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/bar/horizontal.html";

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
