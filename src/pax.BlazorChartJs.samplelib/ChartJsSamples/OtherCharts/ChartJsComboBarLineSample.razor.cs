using static pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts.OtherChartData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts;

public partial class ChartJsComboBarLineSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("randomize", "Randomize", Randomize),
            CreateAction("add-dataset", "Add Dataset", AddDataset),
            CreateAction("add-data", "Add Data", AddData),
            CreateAction("remove-dataset", "Remove Dataset", () => SampleUpdates.RemoveDataset(Config)),
            CreateAction("remove-data", "Remove Data", () => SampleUpdates.RemoveData(Config)),
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig() => CreateChart(
            ChartType.bar,
            "Chart.js Combined Line/Bar Chart",
            [
                CreateBarDataset("Dataset 1", Red, RedTransparent, RandomNumbers(DataCount, MixedMin, MixedMax), type: null),
                CreateLineDataset("Dataset 2", Blue, BlueTransparent, RandomNumbers(DataCount, MixedMin, MixedMax), type: ChartType.line),
            ],
            MonthLabels[..DataCount]);

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        RandomNumbers(Config.Data.Labels.Count, MixedMin, MixedMax));

    private void AddDataset()
    {
        var datasetIndex = Config.Data.Datasets.Count;
        var label = $"Dataset {datasetIndex + 1}";
        var color = GetColor(datasetIndex);
        var transparentColor = GetTransparentColor(datasetIndex);
        var labelCount = Config.Data.Labels.Count;
        Config.AddDataset(CreateBarDataset(label, color, transparentColor, RandomNumbers(labelCount, MixedMin, MixedMax), borderWidth: 1));
    }

    private void AddData()
    {
        var datasets = Config.Data.Datasets;
        if (datasets.Count == 0)
        {
            return;
        }

        Dictionary<ChartJsDataset, AddDataObject> data = new(datasets.Count);
        var label = GetMonthLabel(Config.Data.Labels.Count);

        for (var i = 0; i < datasets.Count; i++)
        {
            data[datasets[i]] = new AddDataObject(Random.Shared.Next(MixedMin, MixedMax), null, GetTransparentColor(Config.Data.Labels.Count), null);
        }

        Config.AddData(label, null, data);
    }

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
