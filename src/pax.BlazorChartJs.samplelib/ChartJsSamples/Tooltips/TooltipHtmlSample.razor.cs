using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Tooltips;

public partial class TooltipHtmlSample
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
                        Enabled = false,
                        Position = "nearest",
                        External = ChartJsFunction.FromName("renderExternalTooltip"),
                    },
                    Title = new Title { Display = true, Text = "External Tooltip" },
                },
            },
        };
    }

    private static readonly string TooltipHtmlCallbacksCode = CallbackModuleCode(
        """
          renderExternalTooltip(context) {
            const { chart, tooltip } = context;
            const tooltipElement = getOrCreateExternalTooltip(chart);

            if (!tooltip || tooltip.opacity === 0) {
              tooltipElement.style.opacity = '0';
              return;
            }

            const title = tooltip.title?.join(' ') ?? '';
            const body = tooltip.body?.map(item => item.lines.join(' ')).join(' | ') ?? '';
            const footer = tooltip.footer?.join(' ') ?? '';
            tooltipElement.textContent = [title, body, footer].filter(Boolean).join(' - ');
            tooltipElement.style.left = `${tooltip.caretX}px`;
            tooltipElement.style.top = `${tooltip.caretY}px`;
            tooltipElement.style.opacity = '1';
          }
        """,
        """
        const externalTooltipCache = new WeakMap();

        function getOrCreateExternalTooltip(chart) {
          let tooltipElement = externalTooltipCache.get(chart);
          if (tooltipElement) {
            return tooltipElement;
          }

          tooltipElement = document.createElement('div');
          tooltipElement.className = 'chartjs-external-tooltip';
          tooltipElement.style.opacity = '0';
          tooltipElement.style.pointerEvents = 'none';
          tooltipElement.style.position = 'absolute';
          tooltipElement.style.transform = 'translate(-50%, calc(-100% - 10px))';

          const parent = chart.canvas.parentNode;
          if (parent instanceof HTMLElement) {
            if (getComputedStyle(parent).position === 'static') {
              parent.style.position = 'relative';
            }
            parent.appendChild(tooltipElement);
          }

          externalTooltipCache.set(chart, tooltipElement);
          return tooltipElement;
        }
        """);
}
