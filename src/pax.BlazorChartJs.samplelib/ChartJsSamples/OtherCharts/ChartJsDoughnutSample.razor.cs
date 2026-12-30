using static pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts.OtherChartData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts;

public partial class ChartJsDoughnutSample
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
            CreateAction("hide-dataset-0", "Hide(0)", HideDatasetZero),
            CreateAction("show-dataset-0", "Show(0)", ShowDatasetZero),
            CreateAction("hide-data-0-1", "Hide (0, 1)", HideDatasetZeroDataOne),
            CreateAction("show-data-0-1", "Show (0, 1)", ShowDatasetZeroDataOne),
            CreateAction("remove-dataset", "Remove Dataset", () => SampleUpdates.RemoveDataset(Config)),
            CreateAction("remove-data", "Remove Data", () => SampleUpdates.RemoveData(Config)),
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig() => CreateChart(
            ChartType.doughnut,
            "Chart.js Doughnut Chart",
            [CreateDoughnutDataset("Dataset 1", RandomNumbers(SliceCount, PositiveMin, PositiveMax), CreateIndexedColors(SliceCount, transparent: false))],
            [.. SliceLabels]);

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        RandomNumbers(Config.Data.Labels.Count, PositiveMin, PositiveMax));

    private void AddDataset()
    {
        var datasetIndex = Config.Data.Datasets.Count;
        var label = $"Dataset {datasetIndex + 1}";
        var labelCount = Config.Data.Labels.Count;
        Config.AddDataset(CreateDoughnutDataset(label, RandomNumbers(labelCount, PositiveMin, PositiveMax), CreateIndexedColors(labelCount, transparent: false)));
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

    private ChartComponent? chartComponent;

    protected Task CaptureChartComponent(ChartComponent component)
    {
        chartComponent = component;
        return Task.CompletedTask;
    }

    private async Task HideDatasetZero()
    {
        if (chartComponent is not null && Config.Data.Datasets.Count > 0)
        {
            await chartComponent.HideDataset(Config.Data.Datasets[0], null).ConfigureAwait(false);
        }
    }

    private async Task ShowDatasetZero()
    {
        if (chartComponent is not null && Config.Data.Datasets.Count > 0)
        {
            await chartComponent.ShowDataset(Config.Data.Datasets[0], null).ConfigureAwait(false);
        }
    }

    private async Task HideDatasetZeroDataOne()
    {
        if (chartComponent is not null && Config.Data.Datasets.Count > 0)
        {
            await chartComponent.HideDataset(Config.Data.Datasets[0], 1).ConfigureAwait(false);
        }
    }

    private async Task ShowDatasetZeroDataOne()
    {
        if (chartComponent is not null && Config.Data.Datasets.Count > 0)
        {
            await chartComponent.ShowDataset(Config.Data.Datasets[0], 1).ConfigureAwait(false);
        }
    }

    private SampleCode UpdateCode() => LatestAction switch
    {
        "hide-dataset-0" => new("await chartComponent.HideDataset(config.Data.Datasets[0], null);", "chart.hide(0);"),
        "show-dataset-0" => new("await chartComponent.ShowDataset(config.Data.Datasets[0], null);", "chart.show(0);"),
        "hide-data-0-1" => new("await chartComponent.HideDataset(config.Data.Datasets[0], 1);", "chart.hide(0, 1);"),
        "show-data-0-1" => new("await chartComponent.ShowDataset(config.Data.Datasets[0], 1);", "chart.show(0, 1);"),
        _ => SampleCode.DataUpdate(Config, LatestAction),
    };
}
