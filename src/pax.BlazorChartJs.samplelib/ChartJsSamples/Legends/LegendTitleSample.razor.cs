using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;
using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleValueWriter;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Legends;

public partial class LegendTitleSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("title-start", "Align start / title start", () => SetLegendTitle("start", "start")),
            CreateAction("title-center", "Align center / title center", () => SetLegendTitle("center", "center")),
            CreateAction("title-end", "Align end / title end", () => SetLegendTitle("end", "end")),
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
                    Line("Dataset 1", Red, RandomNumbers(7, -100, 100)),
                    Line("Dataset 2", Blue, RandomNumbers(7, -100, 100)),
                ],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    Legend = new Legend
                    {
                        Align = "center",
                        Title = new Title { Display = true, Text = "Legend Title", Position = "center" },
                    },
                    Title = new Title { Display = true, Text = "Legend Title Position" },
                },
            },
        };
    }

    private void SetLegendTitle(string align, string titlePosition)
    {
        var legend = Config.Options!.Plugins!.Legend!;
        legend.Align = align;
        legend.Title!.Position = titlePosition;
        Config.UpdateChartOptions();
    }

    private SampleCode UpdateCode()
    {
        var legend = Config.Options!.Plugins!.Legend!;
        return new(
            $"var legend = config.Options!.Plugins!.Legend!;\nlegend.Align = {Cs(legend.Align)};\nlegend.Title!.Position = {Cs(legend.Title!.Position)};\nconfig.UpdateChartOptions();",
            $"const legend = chart.options.plugins.legend;\nlegend.align = {Js(legend.Align)};\nlegend.title.position = {Js(legend.Title!.Position)};\nchart.update();");
    }
}
