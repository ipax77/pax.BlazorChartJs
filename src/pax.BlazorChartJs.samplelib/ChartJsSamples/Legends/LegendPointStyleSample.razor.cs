using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Legends;

public partial class LegendPointStyleSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("toggle-point-style", "Toggle Point Style", TogglePointStyle)
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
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
                    Line("Dataset 1", Red, RandomNumbers(7, -100, 100), pointStyle: "circle"),
                    Line("Dataset 2", Blue, RandomNumbers(7, -100, 100), pointStyle: "rectRot"),
                ],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    Legend = new Legend
                    {
                        Labels = new Labels { UsePointStyle = true, PointStyle = "circle" },
                    },
                    Title = new Title { Display = true, Text = "Legend Point Style" },
                },
            },
        };
    }

    private void TogglePointStyle()
    {
        var labels = Config.Options!.Plugins!.Legend!.Labels!;
        labels.UsePointStyle = !(labels.UsePointStyle ?? false);
        Config.UpdateChartOptions();
    }

    private SampleCode UpdateCode() => SampleCode.Option("Plugins!.Legend!.Labels!.UsePointStyle", "plugins.legend.labels.usePointStyle", Config.Options!.Plugins!.Legend!.Labels!.UsePointStyle);
}
