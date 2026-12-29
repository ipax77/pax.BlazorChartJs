using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.BarCharts;

public partial class ChartJsBarFloatingSample
{
    private readonly ChartJsConfig config = CreateConfig(
        "Chart.js Floating Bar Chart",
        "top",
        [
            new BarDataset
            {
                Label = "Dataset 1",
                Data = RandomFloatingBars(),
                BackgroundColor = Red,
            },
            new BarDataset
            {
                Label = "Dataset 2",
                Data = RandomFloatingBars(),
                BackgroundColor = Blue,
            },
        ]);

    private IReadOnlyList<ChartJsDocsAction> actions = [];

    protected override string SampleId => "floating";

    protected override string Title => "Floating Bars";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/bar/floating.html";

    protected override ChartJsConfig Config => config;

    protected override IReadOnlyList<ChartJsDocsAction> Actions => actions;

    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        actions = CreateRandomizeFloatingBarsActions();
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
