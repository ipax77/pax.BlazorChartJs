using static pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts.OtherChartData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts;

public partial class ChartJsScatterMultiAxisSample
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

    private static ChartJsConfig CreateConfig()
    {
        return CreateChart(
            ChartType.scatter,
            "Chart.js Scatter Multi Axis Chart",
            [
                CreateScatterDataset("Dataset 1", Red, RedTransparent, CreateBubbleData(DataCount, MixedMin, MixedMax, ScatterRadius, ScatterRadius), yAxisId: "y"),
                CreateScatterDataset("Dataset 2", Orange, OrangeTransparent, CreateBubbleData(DataCount, MixedMin, MixedMax, ScatterRadius, ScatterRadius), yAxisId: "y2"),
            ],
            scales: new ChartJsOptionsScales
            {
                Y = new CartesianAxis
                {
                    Type = "linear",
                    Axis = "y",
                    Position = "left",
                    Ticks = new ChartJsAxisTick { Color = Red },
                },
                Y2 = new CartesianAxis
                {
                    Type = "linear",
                    Axis = "y",
                    Position = "right",
                    Reverse = true,
                    Ticks = new ChartJsAxisTick { Color = Blue },
                    Grid = new ChartJsGrid { DrawOnChartArea = false },
                },
            });
    }

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        CreateBubbleData(DataCount, MixedMin, MixedMax, ScatterRadius, ScatterRadius));

    private void AddDataset()
    {
        var datasetIndex = Config.Data.Datasets.Count;
        var label = $"Dataset {datasetIndex + 1}";
        var color = GetColor(datasetIndex);
        var transparentColor = GetTransparentColor(datasetIndex);
        Config.AddDataset(CreateScatterDataset(label, color, transparentColor, CreateBubbleData(DataCount, MixedMin, MixedMax, ScatterRadius, ScatterRadius)));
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
            data[datasets[i]] = new AddDataObject(CreateBubblePoint(MixedMin, MixedMax, ScatterRadius, ScatterRadius), null, GetTransparentColor(Config.Data.Labels.Count), null);
        }

        Config.AddData(label, null, data);
    }

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
