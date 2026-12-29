using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.BarCharts;

public partial class ChartJsBarBorderRadiusSample
{
    private readonly ChartJsConfig config = CreateConfig(
        "Chart.js Bar Chart",
        "top",
        [
            new BarDataset
            {
                Label = "Fully Rounded",
                Data = RandomNumbers(),
                BorderColor = Red,
                BackgroundColor = RedTransparent,
                BorderWidth = 2,
                BorderRadius = double.MaxValue,
                BorderSkipped = new IndexableOption<object>(false),
            },
            new BarDataset
            {
                Label = "Small Radius",
                Data = RandomNumbers(),
                BorderColor = Blue,
                BackgroundColor = BlueTransparent,
                BorderWidth = 2,
                BorderRadius = 5,
                BorderSkipped = new IndexableOption<object>(false),
            },
        ]);

    private IReadOnlyList<ChartJsDocsAction> actions = [];

    protected override string SampleId => "border-radius";

    protected override string Title => "Bar Chart Border Radius";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/bar/border-radius.html";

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
