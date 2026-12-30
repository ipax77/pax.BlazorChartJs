using static pax.BlazorChartJs.samplelib.ChartJsSamples.Scales.ScaleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

public partial class ChartJsLinearSuggestedSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config)];
    }

    private static ChartJsConfig CreateConfig()
    {
        return CreateLineChart(
            "Suggested Min and Max Settings",
            [
                CreateLineDataset("Dataset 1", Red, RedTransparent, [10, 30, 39, 20, 25, 34, -10]),
                CreateLineDataset("Dataset 2", Blue, BlueTransparent, [18, 33, 22, 19, 11, 39, 30]),
            ],
            new ChartJsOptionsScales
            {
                Y = new LinearAxis { SuggestedMin = 30, SuggestedMax = 50 },
            });
    }
}
