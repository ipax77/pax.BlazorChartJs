using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scriptable;

public partial class ScriptableBubbleSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("randomize", "Randomize", Randomize),
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig()
    {
        return new()
        {
            Type = ChartType.bubble,
            Data = new ChartJsData
            {
                Datasets =
                [
                    new BubbleDataset { Data = BubbleScriptableData(16) },
                    new BubbleDataset { Data = BubbleScriptableData(16) },
                ],
            },
            Options = new ChartJsOptions
            {
                AspectRatio = 1,
                Plugins = new Plugins
                {
                    Legend = new Legend { Display = false },
                    Tooltip = new Tooltip { Enabled = false },
                },
                Elements = new ChartJsElementsOptions
                {
                    Point = new ChartJsPointElementOptions
                    {
                        BackgroundColor = ChartJsFunction.FromName("scriptableBubbleBackgroundColor"),
                        BorderColor = ChartJsFunction.FromName("scriptableBubbleBorderColor"),
                        BorderWidth = ChartJsFunction.FromName("scriptableBubbleBorderWidth"),
                        HoverBackgroundColor = "transparent",
                        HoverBorderColor = ChartJsFunction.FromName("scriptableBubbleHoverBorderColor"),
                        HoverBorderWidth = ChartJsFunction.FromName("scriptableBubbleHoverBorderWidth"),
                        Radius = ChartJsFunction.FromName("scriptableBubbleRadius"),
                    },
                },
            },
        };
    }

    private static readonly string ScriptableBubbleCallbacksCode = CallbackModuleCode(
        """
          scriptableBubbleRadius(context) {
            const size = context.chart.width;
            const base = Math.abs(Number(context.raw?.v ?? context.raw?.r ?? 5)) / 1000;
            return (size / 24) * base;
          },
          scriptableBubbleBackgroundColor(context) {
            return scriptableBubbleColor(false, context);
          },
          scriptableBubbleBorderColor(context) {
            return scriptableBubbleColor(true, context);
          },
          scriptableBubbleBorderWidth(context) {
            return Math.min(Math.max(1, (context.datasetIndex ?? 0) + 1), 8);
          },
          scriptableBubbleHoverBorderColor(context) {
            return colorByDataset(context.datasetIndex ?? 0);
          },
          scriptableBubbleHoverBorderWidth(context) {
            return Math.round(8 * Number(context.raw?.v ?? 0) / 1000);
          }
        """,
        """
        function colorByDataset(datasetIndex) {
          const colors = ['#ff6384', '#36a2eb', '#ffcd56', '#4bc0c0', '#9966ff', '#ff9f40'];
          return colors[datasetIndex % colors.length];
        }

        function scriptableBubbleColor(opaque, context) {
          const value = context.raw ?? {};
          const x = Number(value.x ?? 0) / 100;
          const y = Number(value.y ?? 0) / 100;
          const r = x < 0 && y < 0 ? 250 : x < 0 ? 150 : y < 0 ? 50 : 0;
          const g = x < 0 && y < 0 ? 0 : x < 0 ? 50 : y < 0 ? 150 : 250;
          const b = x < 0 && y < 0 ? 0 : x < 0 ? 150 : y < 0 ? 150 : 250;
          const alpha = opaque ? 1 : 0.5 * Number(value.v ?? 0) / 1000;
          return `rgba(${r}, ${g}, ${b}, ${alpha})`;
        }
        """);

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
    {
        var count = dataset.Data.Count == 0 ? 7 : dataset.Data.Count;
        return BubbleScriptableData(count);
    });

    private static List<object> BubbleScriptableData(int count)
    {
        List<object> data = new(count);
        for (var i = 0; i < count; i++)
        {
            data.Add(new BubbleScriptablePoint { X = Random.Shared.Next(-150, 101), Y = Random.Shared.Next(-150, 101), V = Random.Shared.Next(0, 1001) });
        }

        return data;
    }

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
