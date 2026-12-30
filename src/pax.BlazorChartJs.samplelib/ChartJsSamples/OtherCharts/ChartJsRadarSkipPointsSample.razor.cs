using static pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts.OtherChartData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts;

public partial class ChartJsRadarSkipPointsSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("randomize", "Randomize", Randomize),
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig() => CreateChart(
            ChartType.radar,
            "Chart.js Radar Skip Points Chart",
            [
                CreateRadarDataset("Skip first dataset", Red, RedTransparent, CreateRadarSkipData(0, DataCount)),
                CreateRadarDataset("Skip mid dataset", Blue, BlueTransparent, CreateRadarSkipData(1, DataCount)),
                CreateRadarDataset("Skip last dataset", Green, GreenTransparent, CreateRadarSkipData(2, DataCount)),
            ],
            MonthLabels[..DataCount],
            legendPosition: null);

    private static List<object> CreateRadarSkipData(int datasetIndex, int count)
    {
        var data = RandomNumbers(count, PositiveMin, PositiveMax);
        if (data.Count == 0)
        {
            return data;
        }

        var skipIndex = datasetIndex switch
        {
            0 => 0,
            1 => data.Count / 2,
            _ => data.Count - 1,
        };
        data[skipIndex] = null!;

        return data;
    }

    private void Randomize() => SampleUpdates.SetData(Config, (_, index) =>
        CreateRadarSkipData(index, Config.Data.Labels.Count));

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
