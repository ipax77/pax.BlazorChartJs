using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scriptable;

public partial class ScriptablePolarSample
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
            Type = ChartType.polarArea,
            Data = new ChartJsData
            {
                Labels = ["Red", "Blue", "Yellow", "Green", "Purple"],
                Datasets = [new PolarAreaDataset { Data = RandomNumbers(5, 0, 100) }],
            },
            Options = new ChartJsOptions
            {
                Elements = new ChartJsElementsOptions
                {
                    Arc = new ChartJsArcElementOptions
                    {
                        BackgroundColor = ChartJsFunction.FromName("scriptableArcColor"),
                    },
                },
            },
        };
    }

    private static readonly string ScriptableArcCallbacksCode = CallbackModuleCode(
        """
          scriptableArcColor(context) {
            return colorByDataset(context.dataIndex ?? 0);
          }
        """,
        """
        function colorByDataset(datasetIndex) {
          const colors = ['#ff6384', '#36a2eb', '#ffcd56', '#4bc0c0', '#9966ff', '#ff9f40'];
          return colors[datasetIndex % colors.length];
        }
        """);

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
    {
        var count = dataset.Data.Count == 0 ? 7 : dataset.Data.Count;
        return RandomNumbers(count, -100, 100);
    });

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
