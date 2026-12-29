using static pax.BlazorChartJs.samplelib.ChartJsSamples.Scales.ScaleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

public partial class ChartJsTimeLineSample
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
                    CreateLineDataset("Dataset 1", Red, RedTransparent, RandomNumbers(DataCount, PositiveMin, PositiveMax)),
                    CreateLineDataset("Dataset 2", Blue, BlueTransparent, RandomNumbers(DataCount, PositiveMin, PositiveMax)),
                    CreateLineDataset("Dataset 3", Green, GreenTransparent, TimePointData([60, 45, 75, 70])),
                ],
            },
            Options = CreateTimeLineOptions(),
        };
    }

    private static ChartJsOptions CreateTimeLineOptions()
    {
        return new ChartJsOptions
        {
            Plugins = new Plugins
            {
                Title = new Title { Display = true, Text = "Chart.js Time Scale" },
            },
            Scales = new ChartJsOptionsScales
            {
                X = new TimeCartesianAxis
                {
                    Type = "time",
                    Time = new TimeCartesianAxisTime
                    {
                        TooltipFormat = "PP p",
                    },
                    Title = new Title { Display = true, Text = "Date" },
                },
                Y = new LinearAxis
                {
                    Title = new Title { Display = true, Text = "value" },
                },
            },
        };
    }

    private void Randomize() => SampleUpdates.SetData(Config, (_, index) =>
        index == 2 ? TimePointData([60, 45, 75, 70]) : RandomNumbers(Config.Data.Labels.Count, PositiveMin, PositiveMax));

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
