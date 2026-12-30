using static pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts.AreaData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts;

public partial class ChartJsAreaLineBoundariesSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("fill-false", "Fill: false (default)", () => SetFill(false)),
            CreateAction("fill-origin", "Fill: origin", () => SetFill("origin")),
            CreateAction("fill-start", "Fill: start", () => SetFill("start")),
            CreateAction("fill-end", "Fill: end", () => SetFill("end")),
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
                        Label = "Dataset",
                        Data = RandomNumbers(DataCount, RandomMin, RandomMax),
                        BorderColor = Red,
                        BackgroundColor = RedTransparent,
                        Fill = false,
                    },
                ],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    Filler = new FillerOptions { Propagate = false },
                    Title = new Title { Display = true, Text = ChartJsFunction.FromName("areaFillTitle") },
                },
                Interaction = new Interactions { Intersect = false },
            },
        };
    }

    private void SetFill(object fill) => SetLines(line => line.Fill = fill);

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

    private static readonly string AreaCallbacksCode = SampleData.CallbackModuleCode(
        """
          areaFillTitle(context) {
            return `Fill: ${context.chart.data.datasets[0].fill}`;
          }
        """);

    private SampleCode UpdateCode() => LatestAction switch
    {
        "smooth" => SampleCode.DatasetProperty(Config, "Tension", ((LineDataset)Config.Data.Datasets[0]).Tension),
        null or "fill-false" or "fill-start" or "fill-end" or "fill-origin" =>
            SampleCode.DatasetProperty(Config, "Fill", ((LineDataset)Config.Data.Datasets[0]).Fill),
        _ => SampleCode.DataUpdate(Config, LatestAction),
    };
}
