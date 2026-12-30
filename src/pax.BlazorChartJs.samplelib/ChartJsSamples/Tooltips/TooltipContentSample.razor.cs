using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Tooltips;

public partial class TooltipContentSample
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
                Datasets =
                [
                    Line("Dataset 1", Red, RandomNumbers(7, 0, 100)),
                    Line("Dataset 2", Blue, RandomNumbers(7, 0, 100)),
                ],
            },
            Options = new ChartJsOptions
            {
                Interaction = new Interactions { Mode = "index", Intersect = false },
                Plugins = new Plugins
                {
                    Tooltip = new Tooltip
                    {
                        Mode = "index",
                        Callbacks = new TooltipCallbacks { Footer = ChartJsFunction.FromName("tooltipContentFooter") },
                    },
                    Title = new Title { Display = true, Text = "Tooltip Content" },
                },
            },
        };
    }

    private static readonly string TooltipContentCallbacksCode = CallbackModuleCode(
        """
          tooltipContentFooter(items) {
            return `Sum: ${getTooltipTotal(items)}`;
          }
        """,
        """
        function getTooltipTotal(items) {
          return items.reduce((total, item) => total + Number(item?.raw ?? item?.parsed?.y ?? 0), 0);
        }
        """);
}
