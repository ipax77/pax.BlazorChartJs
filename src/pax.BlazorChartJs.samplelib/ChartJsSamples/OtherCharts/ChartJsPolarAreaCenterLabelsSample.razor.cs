using static pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts.OtherChartData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts;

public partial class ChartJsPolarAreaCenterLabelsSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("randomize", "Randomize", Randomize),
            CreateAction("add-data", "Add Data", AddData),
            CreateAction("remove-data", "Remove Data", () => SampleUpdates.RemoveData(Config)),
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig() => CreateChart(
        ChartType.polarArea,
        "Chart.js Polar Area Chart With Centered Point Labels",
        [CreatePolarAreaDataset("Dataset 1", RandomNumbers(SliceCount, PositiveMin, PositiveMax), CreateIndexedColors(SliceCount, transparent: true))],
        [.. SliceLabels],
        scales: new ChartJsOptionsScales
        {
            R = new LinearRadialAxis
            {
                PointLabels = new PointLabels
                {
                    Display = true,
                    CenterPointLabels = true,
                    Font = new Font { Size = 18 },
                },
            },
        });

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        RandomNumbers(Config.Data.Labels.Count, PositiveMin, PositiveMax));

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
