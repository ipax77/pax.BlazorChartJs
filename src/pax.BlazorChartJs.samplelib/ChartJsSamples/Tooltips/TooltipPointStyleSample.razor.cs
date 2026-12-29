using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Tooltips;

public partial class TooltipPointStyleSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("toggle-use-point-style", "Toggle Use Point Style", ToggleTooltipPointStyle),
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
                Interaction = new Interactions { Mode = "index", Intersect = false },
                Plugins = new Plugins
                {
                    Tooltip = new Tooltip { UsePointStyle = true },
                    Title = new Title { Display = true, Text = "Tooltip Point Style" },
                },
            },
        };
    }

    private void ToggleTooltipPointStyle()
    {
        var tooltip = Config.Options!.Plugins!.Tooltip!;
        tooltip.UsePointStyle = !(tooltip.UsePointStyle?.SingleValue ?? false);
        Config.UpdateChartOptions();
    }

    private SampleCode UpdateCode() => SampleCode.Option("Plugins!.Tooltip!.UsePointStyle", "plugins.tooltip.usePointStyle", Config.Options!.Plugins!.Tooltip!.UsePointStyle);
}
