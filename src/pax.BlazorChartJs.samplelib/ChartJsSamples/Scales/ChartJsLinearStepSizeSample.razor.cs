using static pax.BlazorChartJs.samplelib.ChartJsSamples.Scales.ScaleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

public partial class ChartJsLinearStepSizeSample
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
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = CreateMonthLabels(DataCount),
                Datasets =
                [
                    CreateLineDataset("Dataset 1", Red, RedTransparent, RandomNumbers(DataCount, PositiveMin, PositiveMax)),
                    CreateLineDataset("Dataset 2", Blue, BlueTransparent, RandomNumbers(DataCount, PositiveMin, PositiveMax)),
                ],
            },
            Options = new ChartJsOptions
            {
                Responsive = true,
                Interaction = new Interactions { Mode = "index", Intersect = false },
                Hover = new Interactions { Mode = "index", Intersect = false },
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = "Chart.js Line Chart" },
                },
                Scales = new ChartJsOptionsScales
                {
                    X = new CartesianAxis { Title = new Title { Display = true, Text = "Month" } },
                    Y = new LinearAxis
                    {
                        Title = new Title { Display = true, Text = "Value" },
                        Min = 0,
                        Max = 100,
                        Ticks = new LinearAxisTick { StepSize = 50 },
                    },
                },
            },
        };
    }

    private void AddDataset()
    {
        var datasetIndex = Config.Data.Datasets.Count;
        var color = ColorPalette[datasetIndex % ColorPalette.Length];
        var transparentColor = TransparentColorPalette[datasetIndex % TransparentColorPalette.Length];

        Config.AddDataset(new LineDataset
        {
            Label = $"Dataset {datasetIndex + 1}",
            Data = RandomNumbers(Config.Data.Labels.Count, PositiveMin, PositiveMax),
            BorderColor = color,
            BackgroundColor = transparentColor,
        });
    }

    private void AddData()
    {
        var datasets = Config.Data.Datasets;
        if (datasets.Count == 0)
        {
            return;
        }

        Dictionary<ChartJsDataset, AddDataObject> data = new(datasets.Count);
        for (var i = 0; i < datasets.Count; i++)
        {
            data[datasets[i]] = new AddDataObject(Random.Shared.Next(PositiveMin, PositiveMax + 1));
        }

        Config.AddData(GetMonthLabel(Config.Data.Labels.Count), null, data);
    }

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
        RandomNumbers(dataset.Data.Count, PositiveMin, PositiveMax));

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
