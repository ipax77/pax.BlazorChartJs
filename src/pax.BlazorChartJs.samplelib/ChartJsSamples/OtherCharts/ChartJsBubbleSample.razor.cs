using static pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts.OtherChartData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts;

public partial class ChartJsBubbleSample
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
            ChartType.bubble,
            "Chart.js Bubble Chart",
            [
                CreateBubbleDataset("Dataset 1", Red, RedTransparent, CreateBubbleData(DataCount, PositiveMin, PositiveMax, BubbleMinRadius, BubbleMaxRadius)),
                CreateBubbleDataset("Dataset 2", Orange, OrangeTransparent, CreateBubbleData(DataCount, PositiveMin, PositiveMax, BubbleMinRadius, BubbleMaxRadius)),
            ]);

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        CreateBubbleData(DataCount, PositiveMin, PositiveMax, BubbleMinRadius, BubbleMaxRadius));

    private void AddDataset()
    {
        var datasetIndex = Config.Data.Datasets.Count;
        var label = $"Dataset {datasetIndex + 1}";
        var color = GetColor(datasetIndex);
        var transparentColor = GetTransparentColor(datasetIndex);
        Config.AddDataset(CreateBubbleDataset(label, color, transparentColor, CreateBubbleData(DataCount, PositiveMin, PositiveMax, BubbleMinRadius, BubbleMaxRadius)));
    }

    private void AddData()
    {
        var datasets = Config.Data.Datasets;
        if (datasets.Count == 0)
        {
            return;
        }

        Dictionary<ChartJsDataset, AddDataObject> data = new(datasets.Count);
        string? label = null;

        for (var i = 0; i < datasets.Count; i++)
        {
            data[datasets[i]] = new AddDataObject(CreateBubblePoint(PositiveMin, PositiveMax, BubbleMinRadius, BubbleMaxRadius), null, GetTransparentColor(Config.Data.Labels.Count), null);
        }

        Config.AddData(label, null, data);
    }

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
