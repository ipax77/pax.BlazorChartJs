using static pax.BlazorChartJs.samplelib.ChartJsSamples.Scales.ScaleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

public partial class ChartJsLinearMinMaxSample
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
            "Min and Max Settings",
            [
                CreateLineDataset("Dataset 1", Red, RedTransparent, [10, 30, 50, 20, 25, 44, -10]),
                CreateLineDataset("Dataset 2", Blue, BlueTransparent, [100, 33, 22, 19, 11, 49, 30]),
            ],
            new ChartJsOptionsScales
            {
                Y = new LinearAxis { Min = 10, Max = 50 },
            });
    }
}
