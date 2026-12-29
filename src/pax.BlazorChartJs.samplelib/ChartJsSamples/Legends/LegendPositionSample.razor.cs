using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Legends;

public partial class LegendPositionSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("position-top", "Position: top", () => SetLegendPosition("top")),
            CreateAction("position-left", "Position: left", () => SetLegendPosition("left")),
            CreateAction("position-bottom", "Position: bottom", () => SetLegendPosition("bottom")),
            CreateAction("position-right", "Position: right", () => SetLegendPosition("right")),
            CreateAction("position-chart-area", "Position: chartArea", () => SetLegendPosition("chartArea")),
        ];
        Tabs = [SampleTab.Update(UpdateCode), SampleTab.Config(Config), SampleTab.Setup(Config)];
    }

    private static ChartJsConfig CreateConfig()
    {
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = MonthLabels(7),
                Datasets =
                [
                    Line("Dataset 1", Red, RandomNumbers(7, -100, 100)),
                    Line("Dataset 2", Blue, RandomNumbers(7, -100, 100)),
                ],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    Legend = new Legend { Position = "top" },
                    Title = new Title { Display = true, Text = "Legend Position" },
                },
            },
        };
    }

    private void SetLegendPosition(string position)
    {
        Config.Options!.Plugins!.Legend!.Position = position;
        Config.UpdateChartOptions();
    }

    private SampleCode UpdateCode() => SampleCode.Option("Plugins!.Legend!.Position", "plugins.legend.position", Config.Options!.Plugins!.Legend!.Position);
}
