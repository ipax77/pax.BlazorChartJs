using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.ScaleOptions;

public partial class ScaleOptionsTitlesSample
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
                Labels = MonthLabels(7),
                Datasets = [Line("Dataset 1", Red, RandomNumbers(7, -100, 100))],
            },
            Options = new ChartJsOptions
            {
                Scales = new ChartJsOptionsScales
                {
                    X = new CartesianAxis
                    {
                        Title = new Title
                        {
                            Display = true,
                            Text = "Month",
                            Color = Blue,
                            Font = new Font { Size = 18, Weight = "bold" },
                            Padding = new Padding { Top = 20 },
                        },
                    },
                    Y = new CartesianAxis
                    {
                        Title = new Title
                        {
                            Display = true,
                            Text = "Value",
                            Color = Red,
                            Font = new Font { Size = 18, Style = "italic" },
                            Padding = new Padding { Bottom = 10 },
                        },
                    },
                },
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = "Scale Title Configuration" },
                },
            },
        };
    }
}
