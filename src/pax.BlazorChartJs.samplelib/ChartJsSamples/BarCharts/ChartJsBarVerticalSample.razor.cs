using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.BarCharts;

public partial class ChartJsBarVerticalSample
{
    private readonly ChartJsConfig config = CreateConfig(
        "Chart.js Bar Chart",
        "top",
        [
            new BarDataset
            {
                Label = "Dataset 1",
                Data = RandomNumbers(),
                BorderColor = Red,
                BackgroundColor = RedTransparent,
            },
            new BarDataset
            {
                Label = "Dataset 2",
                Data = RandomNumbers(),
                BorderColor = Blue,
                BackgroundColor = BlueTransparent,
            },
        ]);

    private IReadOnlyList<ChartJsDocsAction> actions = [];

    protected override string SampleId => "vertical";

    protected override string Title => "Vertical Bar Chart";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/bar/vertical.html";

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
