using static pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts.AreaData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts;

public partial class ChartJsAreaLineDatasetsSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("randomize", "Randomize", Randomize),
            CreateAction("propagate", "Propagate", TogglePropagate),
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
                    CreateLineDataset("D0", Red, RedTransparent, null, hidden: true),
                    CreateLineDataset("D1", Orange, OrangeTransparent, "-1"),
                    CreateLineDataset("D2", Yellow, YellowTransparent, 1, hidden: true),
                    CreateLineDataset("D3", Green, GreenTransparent, "-1"),
                    CreateLineDataset("D4", Blue, BlueTransparent, "-1"),
                    CreateLineDataset("D5", Grey, GreyTransparent, "+2"),
                    CreateLineDataset("D6", Purple, PurpleTransparent, false),
                    CreateLineDataset("D7", Red, RedTransparent, 8),
                    CreateLineDataset("D8", Orange, OrangeTransparent, "end", hidden: true),
                    CreateLineDataset(
                        "D9",
                        Yellow,
                        YellowTransparent,
                        new ChartJsFillOptions { Above = "blue", Below = "red", Target = new ChartJsFillTarget { Value = 350 } }),
                ],
            },
            Options = new ChartJsOptions
            {
                Scales = new ChartJsOptionsScales
                {
                    Y = new ChartJsAxis { Stacked = true },
                },
                Plugins = new Plugins
                {
                    Filler = new FillerOptions { Propagate = false },
                },
                Interaction = new Interactions { Intersect = false },
            },
        };
    }

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        RandomNumbers(Config.Data.Labels.Count, PositiveMin, PositiveMax));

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

    private void TogglePropagate()
    {
        var filler = Config.Options!.Plugins!.Filler!;
        filler.Propagate = !(filler.Propagate ?? false);
        Config.UpdateChartOptions();
    }

    private static LineDataset CreateLineDataset(string label, string borderColor, string backgroundColor, object? fill, bool hidden = false)
    {
        LineDataset dataset = new()
        {
            Label = label,
            Data = RandomNumbers(DataCount, PositiveMin, PositiveMax),
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
            Hidden = hidden ? true : null,
        };

        if (fill != null)
        {
            dataset.Fill = fill;
        }

        return dataset;
    }

    private SampleCode UpdateCode() => LatestAction switch
    {
        "smooth" => SampleCode.DatasetProperty(Config, "Tension", ((LineDataset)Config.Data.Datasets[0]).Tension),
        "propagate" => SampleCode.Option("Plugins!.Filler!.Propagate", "plugins.filler.propagate", Config.Options!.Plugins!.Filler!.Propagate),
        _ => SampleCode.DataUpdate(Config, LatestAction),
    };
}
