using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scriptable;

public partial class ScriptableLineSample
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
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = MonthLabels(12),
                Datasets = [new LineDataset { Data = RandomNumbers(12, 0, 100) }],
            },
            Options = new ChartJsOptions
            {
                Interaction = new Interactions { Mode = "index", Intersect = false },
                Plugins = new Plugins
                {
                    Legend = new Legend { Display = false },
                    Tooltip = new Tooltip { Enabled = true },
                },
                Elements = new ChartJsElementsOptions
                {
                    Line = new ChartJsLineElementOptions
                    {
                        BackgroundColor = ChartJsFunction.FromName("scriptableColor"),
                        BorderColor = ChartJsFunction.FromName("scriptableColor"),
                        Fill = false,
                    },
                    Point = new ChartJsPointElementOptions
                    {
                        BackgroundColor = ChartJsFunction.FromName("scriptableColor"),
                        HoverBackgroundColor = ChartJsFunction.FromName("scriptableTransparentColor"),
                        Radius = ChartJsFunction.FromName("scriptableRadius"),
                        PointStyle = ChartJsFunction.FromName("scriptablePointStyle"),
                        HoverRadius = 15,
                    },
                },
            },
        };
    }

    private static readonly string ScriptableLineCallbacksCode = CallbackModuleCode(
        """
          scriptableColor(context) {
            return colorByDataset(context.datasetIndex ?? 0);
          },
          scriptableTransparentColor(context) {
            return transparentizeHex(colorByDataset(context.datasetIndex ?? 0), 0.5);
          },
          scriptableRadius(context) {
            const value = Number(context.parsed?.y ?? context.raw?.v ?? context.raw ?? 0);
            return value < 10 ? 5 : value < 25 ? 7 : value < 50 ? 9 : value < 75 ? 11 : 15;
          },
          scriptablePointStyle(context) {
            return context.dataIndex % 2 === 0 ? 'circle' : 'rect';
          }
        """,
        ScriptableColors.ScriptableColorHelpersCode);

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
    {
        var count = dataset.Data.Count == 0 ? 7 : dataset.Data.Count;
        return RandomNumbers(count, -100, 100);
    });

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
