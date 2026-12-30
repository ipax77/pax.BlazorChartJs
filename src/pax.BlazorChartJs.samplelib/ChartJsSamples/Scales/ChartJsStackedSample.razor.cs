using static pax.BlazorChartJs.samplelib.ChartJsSamples.Scales.ScaleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

public partial class ChartJsStackedSample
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
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = CreateMonthLabels(DataCount),
                Datasets =
                [
                    CreateLineDataset("Dataset 1", Red, RedTransparent, [10, 30, 50, 20, 25, 44, -10], yAxisId: "y"),
                    new LineDataset
                    {
                        Label = "Dataset 2",
                        Data = ["ON", "ON", "OFF", "ON", "OFF", "OFF", "ON"],
                        BorderColor = Blue,
                        BackgroundColor = BlueTransparent,
                        Stepped = true,
                        YAxisID = "y2",
                    },
                ],
            },
            Options = new ChartJsOptions
            {
                Responsive = true,
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = "Stacked scales" },
                },
                Scales = new ChartJsOptionsScales
                {
                    Y = new CartesianAxis
                    {
                        Type = "linear",
                        Position = "left",
                        Stack = "demo",
                        StackWeight = 2,
                        Border = new ChartJsAxisBorder { Color = Red },
                    },
                    Y2 = new CartesianAxis
                    {
                        Type = "category",
                        Labels = ["ON", "OFF"],
                        Offset = true,
                        Position = "left",
                        Stack = "demo",
                        StackWeight = 1,
                        Border = new ChartJsAxisBorder { Color = Blue },
                    },
                },
            },
        };
    }
}
