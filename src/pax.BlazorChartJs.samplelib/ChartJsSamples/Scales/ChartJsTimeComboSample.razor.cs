using static pax.BlazorChartJs.samplelib.ChartJsSamples.Scales.ScaleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

public partial class ChartJsTimeComboSample
{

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

    protected override ChartJsConfig CreateTimeConfig()
    {
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = CreateDateLabels(DataCount),
                Datasets =
                [
                    CreateBarDataset("Dataset 1", Red, RedTransparent, RandomNumbers(DataCount, PositiveMin, PositiveMax)),
                    CreateBarDataset("Dataset 2", Blue, BlueTransparent, RandomNumbers(DataCount, PositiveMin, PositiveMax)),
                    CreateLineDataset("Dataset 3", Green, GreenTransparent, RandomNumbers(DataCount, PositiveMin, PositiveMax), type: ChartType.line),
                ],
            },
            Options = CreateTimeComboOptions(),
        };
    }

    private static ChartJsOptions CreateTimeComboOptions()
    {
        return new ChartJsOptions
        {
            Plugins = new Plugins
            {
                Title = new Title { Display = true, Text = "Chart.js Combo Time Scale" },
            },
            Scales = new ChartJsOptionsScales
            {
                X = new TimeCartesianAxis
                {
                    Type = "time",
                    Display = true,
                    Offset = true,
                    Ticks = new TimeCartesianAxisTicks { Source = "data" },
                    Time = new TimeCartesianAxisTime { Unit = "day" },
                },
            },
        };
    }

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
        RandomNumbers(dataset.Data.Count, PositiveMin, PositiveMax));

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
