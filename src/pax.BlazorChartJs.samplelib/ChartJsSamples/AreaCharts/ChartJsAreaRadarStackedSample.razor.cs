using static pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts.AreaData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts;

public partial class ChartJsAreaRadarStackedSample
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
            Type = ChartType.radar,
            Data = new ChartJsData
            {
                Labels = CreateMonthLabels(DataCount),
                Datasets =
                [
                    CreateRadarDataset("D0", Red, RedTransparent, null),
                    CreateRadarDataset("D1", Orange, OrangeTransparent, "-1", hidden: true),
                    CreateRadarDataset("D2", Yellow, YellowTransparent, 1),
                    CreateRadarDataset("D3", Green, GreenTransparent, false),
                    CreateRadarDataset("D4", Blue, BlueTransparent, "-1"),
                    CreateRadarDataset("D5", Purple, PurpleTransparent, "-1"),
                    CreateRadarDataset("D6", Grey, GreyTransparent, new { value = 85 }),
                ],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    Filler = new FillerOptions { Propagate = false },
                },
                Interaction = new Interactions { Intersect = false },
            },
        };
    }

    private void Randomize() => SampleUpdates.SetData(Config, (_, _) =>
        RandomNumbers(Config.Data.Labels.Count, RadarMin, RadarMax));

    private void ToggleSmooth()
    {
        var smooth = ((RadarDataset)Config.Data.Datasets[0]).Tension?.SingleValue != 0.4;
        SetLines(line => line.Tension = smooth ? 0.4 : 0);
    }

    private void SetLines(Action<RadarDataset> update)
    {
        foreach (var line in Config.Data.Datasets.OfType<RadarDataset>())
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

    private static RadarDataset CreateRadarDataset(string label, string borderColor, string backgroundColor, object? fill, bool hidden = false)
    {
        RadarDataset dataset = new()
        {
            Label = label,
            Data = RandomNumbers(DataCount, RadarMin, RadarMax),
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
        "smooth" => SampleCode.DatasetProperty(Config, "Tension", ((RadarDataset)Config.Data.Datasets[0]).Tension),
        "propagate" => SampleCode.Option("Plugins!.Filler!.Propagate", "plugins.filler.propagate", Config.Options!.Plugins!.Filler!.Propagate),
        _ => SampleCode.DataUpdate(Config, LatestAction),
    };
}
