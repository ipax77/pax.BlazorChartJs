using static pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts.AreaData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts;

public partial class ChartJsAreaLineDrawTimeSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("drawtime-before-dataset-draw", "drawTime: beforeDatasetDraw (default)", () => SetDrawTime("beforeDatasetDraw")),
            CreateAction("drawtime-before-datasets-draw", "drawTime: beforeDatasetsDraw", () => SetDrawTime("beforeDatasetsDraw")),
            CreateAction("drawtime-before-draw", "drawTime: beforeDraw", () => SetDrawTime("beforeDraw")),
            CreateAction("randomize", "Randomize", Randomize),
            CreateAction("smooth", "Smooth", ToggleSmooth),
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
                    new LineDataset
                    {
                        Label = "Dataset 1",
                        Data = RandomNumbers(DataCount, RandomMin, RandomMax),
                        BorderColor = Red,
                        BackgroundColor = Red,
                        PointBackgroundColor = "#fff",
                        PointRadius = 10,
                        Fill = true,
                    },
                    new LineDataset
                    {
                        Label = "Dataset 2",
                        Data = RandomNumbers(DataCount, RandomMin, RandomMax),
                        BorderColor = Blue,
                        BackgroundColor = BlueTransparent,
                        PointBackgroundColor = "#fff",
                        PointRadius = 10,
                        Fill = true,
                    },
                ],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    Filler = new FillerOptions { Propagate = false, DrawTime = "beforeDatasetDraw" },
                    Title = new Title { Display = true, Text = ChartJsFunction.FromName("areaDrawTimeTitle") },
                },
                Interaction = new Interactions { Intersect = false },
            },
        };
    }

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        RandomNumbers(Config.Data.Labels.Count, RandomMin, RandomMax));

    private void ToggleSmooth()
    {
        var smooth = ((LineDataset)Config.Data.Datasets[0]).Tension?.SingleValue != 0.4;
        SetLines(line => line.Tension = smooth ? 0.4 : 0);
    }

    private void SetLines(Action<LineDataset> update)
    {
        foreach (var line in Config.Data.Datasets.OfType<LineDataset>())
        {
            update(line);
        }

        Config.UpdateDatasets(Config.Data.Datasets);
    }

    private void SetDrawTime(string drawTime)
    {
        Config.Options!.Plugins!.Filler!.DrawTime = drawTime;
        Config.UpdateChartOptions();
    }

    private static readonly string AreaCallbacksCode = SampleData.CallbackModuleCode(
        """
          areaDrawTimeTitle(context) {
            return `drawTime: ${context.chart.options.plugins.filler.drawTime}`;
          }
        """);

    private SampleCode UpdateCode() => LatestAction switch
    {
        "smooth" => SampleCode.DatasetProperty(Config, "Tension", ((LineDataset)Config.Data.Datasets[0]).Tension),
        null or "drawtime-before-dataset-draw" or "drawtime-before-datasets-draw" or "drawtime-before-draw" =>
            SampleCode.Option("Plugins!.Filler!.DrawTime", "plugins.filler.drawTime", Config.Options!.Plugins!.Filler!.DrawTime),
        _ => SampleCode.DataUpdate(Config, LatestAction),
    };
}
