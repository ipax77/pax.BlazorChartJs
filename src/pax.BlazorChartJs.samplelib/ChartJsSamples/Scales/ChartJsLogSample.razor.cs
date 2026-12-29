using static pax.BlazorChartJs.samplelib.ChartJsSamples.Scales.ScaleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

public partial class ChartJsLogSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("randomize", "Randomize", Randomize)
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig()
    {
        return CreateLineChart(
            "Chart.js Line Chart - Logarithmic",
            [
                CreateLineDataset("Dataset 1", Red, RedTransparent, LogScaleData()),
            ],
            new ChartJsOptionsScales
            {
                X = new CartesianAxis { Display = true },
                Y = new LinearAxis { Display = true, Type = "logarithmic" },
            });
    }

    private static List<object> LogScaleData()
    {
        return [1, 10, 100, 1000, 10000, 100000, 1000000];
    }

    private static List<object> RandomLogScaleData(int count)
    {
        List<object> data = new(count);
        for (var i = 0; i < count; i++)
        {
            data.Add(Random.Shared.Next(LogMin, LogMax + 1));
        }

        return data;
    }

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
        RandomLogScaleData(dataset.Data.Count));

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
