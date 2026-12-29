using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Tooltips;

public partial class TooltipPositionSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("position-average", "Position: average", () => SetTooltipPosition("average")),
            CreateAction("position-nearest", "Position: nearest", () => SetTooltipPosition("nearest")),
            CreateAction("position-bottom", "Position: bottom (custom)", () => SetTooltipPosition("bottom")),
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
                Interaction = new Interactions { Mode = "index", Intersect = false },
                Plugins = new Plugins
                {
                    Tooltip = new Tooltip { Position = "average" },
                    Title = new Title
                    {
                        Display = true,
                        Text = ChartJsFunction.FromName("tooltipPositionTitle"),
                    },
                },
            },
        };
    }

    private void SetTooltipPosition(string position)
    {
        Config.Options!.Plugins!.Tooltip ??= new Tooltip();
        Config.Options.Plugins.Tooltip.Position = position;
        Config.UpdateChartOptions();
    }

    private static readonly string TooltipPositionCallbacksCode = CallbackModuleCode(
        """
          tooltipPositionTitle(context) {
            ensureBottomTooltipPositioner();
            return `Tooltip position mode: ${context.chart.options.plugins.tooltip.position}`;
          }
        """,
        """
        function ensureBottomTooltipPositioner() {
          if (!globalThis.Chart?.Tooltip?.positioners || globalThis.Chart.Tooltip.positioners.bottom) {
            return;
          }

          globalThis.Chart.Tooltip.positioners.bottom = function (items) {
            const pos = globalThis.Chart.Tooltip.positioners.average(items);
            return pos === false
              ? false
              : { x: pos.x, y: this.chart.chartArea.bottom, xAlign: 'center', yAlign: 'bottom' };
          };
        }
        """);

    private SampleCode UpdateCode() => SampleCode.Option("Plugins!.Tooltip!.Position", "plugins.tooltip.position", Config.Options!.Plugins!.Tooltip!.Position);
}
