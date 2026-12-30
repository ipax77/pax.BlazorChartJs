using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scriptable;

public partial class ScriptableBarSample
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
            Type = ChartType.bar,
            Data = new ChartJsData
            {
                Labels = MonthLabels(16),
                Datasets = [new BarDataset { Data = RandomNumbers(16, -100, 100) }],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    Legend = new Legend { Display = false },
                    Tooltip = new Tooltip { Enabled = true },
                },
                Elements = new ChartJsElementsOptions
                {
                    Bar = new ChartJsBarElementOptions
                    {
                        BackgroundColor = ChartJsFunction.FromName("scriptableBarBackgroundColor"),
                        BorderColor = ChartJsFunction.FromName("scriptableBarBorderColor"),
                        BorderWidth = 2,
                    },
                },
            },
        };
    }

    private static readonly string ScriptableBarCallbacksCode = CallbackModuleCode(
        """
          scriptableBarBackgroundColor(context) {
            const value = Number(context.parsed?.y ?? context.raw ?? 0);
            return transparentizeHex(scriptableBarColor(context), Math.min(Math.abs(value / 150), 1));
          },
          scriptableBarBorderColor(context) {
            return scriptableBarColor(context);
          }
        """,
        """
        function transparentizeHex(hex, alpha = 0.5) {
          const value = hex.replace('#', '');
          const r = parseInt(value.substring(0, 2), 16);
          const g = parseInt(value.substring(2, 4), 16);
          const b = parseInt(value.substring(4, 6), 16);
          return `rgba(${r}, ${g}, ${b}, ${alpha})`;
        }

        function scriptableBarColor(context) {
          const value = Number(context.parsed?.y ?? context.raw ?? 0);
          return value < -50 ? '#D60000' : value < 0 ? '#F46300' : value < 50 ? '#0358B6' : '#44DE28';
        }
        """);

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
    {
        var count = dataset.Data.Count == 0 ? 7 : dataset.Data.Count;
        return RandomNumbers(count, -100, 100);
    });

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
