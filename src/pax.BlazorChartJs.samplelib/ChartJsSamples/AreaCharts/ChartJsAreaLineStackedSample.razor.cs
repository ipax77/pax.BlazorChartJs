using static pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts.AreaData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts;

public partial class ChartJsAreaLineStackedSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("stacked-true", "Stacked: true", () => SetStacked(true)),
            CreateAction("stacked-false", "Stacked: false (default)", () => SetStacked(false)),
            CreateAction("stacked-single", "Stacked Single", () => SetStacked("single")),
            CreateAction("randomize", "Randomize", Randomize),
            CreateAction("add-dataset", "Add Dataset", AddStackedLineDataset),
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
                Labels = CreateMonthLabels(StackedDataCount),
                Datasets =
                [
                    CreateStackedLineDataset("My First dataset", Red),
                    CreateStackedLineDataset("My Second dataset", Blue),
                    CreateStackedLineDataset("My Third dataset", Green),
                    CreateStackedLineDataset("My Fourth dataset", Yellow),
                ],
            },
            Options = new ChartJsOptions
            {
                Responsive = true,
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = ChartJsFunction.FromName("areaStackedTitle") },
                    Tooltip = new Tooltip { Mode = "index" },
                },
                Interaction = new Interactions { Mode = "nearest", Axis = "x", Intersect = false },
                Scales = new ChartJsOptionsScales
                {
                    X = new ChartJsAxis { Title = new Title { Display = true, Text = "Month" } },
                    Y = new ChartJsAxis { Stacked = true, Title = new Title { Display = true, Text = "Value" } },
                },
            },
        };
    }

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        RandomNumbers(Config.Data.Labels.Count, RandomMin, RandomMax));

    private void SetStacked(object stacked)
    {
        var scales = Config.Options?.Scales ?? throw new InvalidOperationException("Sample options must define scales.");
        var yAxis = scales.Y ??= new ChartJsAxis();
        yAxis.Stacked = stacked;
        Config.UpdateChartOptions();
    }

    private void AddStackedLineDataset()
    {
        var datasetIndex = Config.Data.Datasets.Count;
        var color = ColorPalette[datasetIndex % ColorPalette.Length];
        Config.AddDataset(new LineDataset
        {
            Label = $"Dataset {datasetIndex + 1}",
            BackgroundColor = color,
            BorderColor = color,
            Fill = true,
            Data = RandomNumbers(Config.Data.Labels.Count, RandomMin, RandomMax),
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
            data[datasets[i]] = new AddDataObject(Random.Shared.Next(RandomMin, RandomMax + 1));
        }

        Config.AddData(GetMonthLabel(Config.Data.Labels.Count), null, data);
    }

    private static LineDataset CreateStackedLineDataset(string label, string color)
    {
        return new LineDataset
        {
            Label = label,
            Data = RandomNumbers(StackedDataCount, RandomMin, RandomMax),
            BorderColor = color,
            BackgroundColor = color,
            Fill = true,
        };
    }

    private static readonly string AreaCallbacksCode = SampleData.CallbackModuleCode(
        """
          areaStackedTitle(context) {
            return `Chart.js Line Chart - stacked=${context.chart.options.scales.y.stacked}`;
          }
        """);

    private SampleCode UpdateCode() => LatestAction switch
    {
        null or "stacked-true" or "stacked-false" or "stacked-single" =>
            SampleCode.Option("Scales!.Y!.Stacked", "scales.y.stacked", Config.Options!.Scales!.Y!.Stacked),
        _ => SampleCode.DataUpdate(Config, LatestAction),
    };
}
