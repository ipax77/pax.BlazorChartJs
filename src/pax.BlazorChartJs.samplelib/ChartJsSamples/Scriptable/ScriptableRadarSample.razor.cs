using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scriptable;

public partial class ScriptableRadarSample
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
            Type = ChartType.radar,
            Data = new ChartJsData
            {
                Labels = MonthLabels(12),
                Datasets = [new RadarDataset { Data = RandomNumbers(12, 0, 100) }],
            },
            Options = new ChartJsOptions
            {
                Elements = new ChartJsElementsOptions
                {
                    Line = new ChartJsLineElementOptions
                    {
                        BackgroundColor = ChartJsFunction.FromName("scriptableTransparentColor"),
                        BorderColor = ChartJsFunction.FromName("scriptableColor"),
                    },
                    Point = new ChartJsPointElementOptions
                    {
                        BackgroundColor = ChartJsFunction.FromName("scriptableColor"),
                        Radius = ChartJsFunction.FromName("scriptableRadius"),
                        PointStyle = ChartJsFunction.FromName("scriptablePointStyle"),
                    },
                },
            },
        };
    }

    private static readonly string ScriptableRadarCallbacksCode = CallbackModuleCode(
        """
          scriptableTransparentColor(context) {
            return transparentizeHex(colorByDataset(context.datasetIndex ?? 0), 0.5);
          },
          scriptableColor(context) {
            return colorByDataset(context.datasetIndex ?? 0);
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
