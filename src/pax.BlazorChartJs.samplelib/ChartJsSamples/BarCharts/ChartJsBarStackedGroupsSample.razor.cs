using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.BarCharts;

public partial class ChartJsBarStackedGroupsSample
{
    private readonly ChartJsConfig config = CreateConfig(
        "Chart.js Bar Chart - Stacked",
        null,
        [
            new BarDataset { Label = "Dataset 1", Data = RandomNumbers(), BackgroundColor = Red, Stack = "Stack 0" },
            new BarDataset { Label = "Dataset 2", Data = RandomNumbers(), BackgroundColor = Blue, Stack = "Stack 0" },
            new BarDataset { Label = "Dataset 3", Data = RandomNumbers(), BackgroundColor = Green, Stack = "Stack 1" },
        ],
        stacked: true,
        interactionIntersect: false);

    private IReadOnlyList<ChartJsDocsAction> actions = [];

    protected override string SampleId => "stacked-groups";

    protected override string Title => "Stacked Bar Chart with Groups";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/bar/stacked-groups.html";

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
