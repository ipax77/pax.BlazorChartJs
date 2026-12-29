using static pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts.OtherChartData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts;

public partial class ChartJsPieSample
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
            ChartType.pie,
            "Chart.js Pie Chart",
            [CreatePieDataset("Dataset 1", RandomNumbers(SliceCount, PositiveMin, PositiveMax), CreateIndexedColors(SliceCount, transparent: false))],
            [.. SliceLabels]);

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        RandomNumbers(Config.Data.Labels.Count, PositiveMin, PositiveMax));

    private void AddDataset()
    {
        var datasetIndex = Config.Data.Datasets.Count;
        var label = $"Dataset {datasetIndex + 1}";
        var labelCount = Config.Data.Labels.Count;
        Config.AddDataset(CreatePieDataset(label, RandomNumbers(labelCount, PositiveMin, PositiveMax), CreateIndexedColors(labelCount, transparent: false)));
    }

    private void AddData()
    {
        var datasets = Config.Data.Datasets;
        if (datasets.Count == 0)
        {
            return;
        }

        Dictionary<ChartJsDataset, AddDataObject> data = new(datasets.Count);
        var label = $"data #{Config.Data.Labels.Count + 1}";

        for (var i = 0; i < datasets.Count; i++)
        {
            data[datasets[i]] = new AddDataObject(Random.Shared.Next(PositiveMin, PositiveMax), null, GetTransparentColor(Config.Data.Labels.Count), null);
        }

        Config.AddData(label, null, data);
    }

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
