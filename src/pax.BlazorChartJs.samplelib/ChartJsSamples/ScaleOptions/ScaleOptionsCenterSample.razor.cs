using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;
using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleValueWriter;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.ScaleOptions;

public partial class ScaleOptionsCenterSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("default-positions", "Default Positions", () => SetScalePositions("bottom", "left")),
            CreateAction("position-center", "Position: center", () => SetScalePositions("center", "center")),
            CreateAction("position-values", "Position: Vertical: x=-60, Horizontal: y=30", () => SetScalePositions(new ChartJsScalePosition { Y = 30 }, new ChartJsScalePosition { X = -60 })),
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig()
    {
        return new()
        {
            Type = ChartType.scatter,
            Data = new ChartJsData
            {
                Datasets = [CreateScatter("Dataset 1", Red), CreateScatter("Dataset 2", Blue)],
            },
            Options = new ChartJsOptions
            {
                Responsive = true,
                Plugins = TitlePlugin("Axis Center Positioning"),
                Scales = new ChartJsOptionsScales
                {
                    X = new CartesianAxis { Min = -100, Max = 100 },
                    Y = new CartesianAxis { Min = -100, Max = 100 },
                },
            },
        };
    }

    private void SetScalePositions(object x, object y)
    {
        if (Config.Options?.Scales?.X is CartesianAxis xAxis && Config.Options.Scales.Y is CartesianAxis yAxis)
        {
            xAxis.Position = x;
            yAxis.Position = y;
            Config.UpdateChartOptions();
        }
    }

    private static ScatterDataset CreateScatter(string label, string color) => new() { Label = label, Data = ScatterPoints(6), BorderColor = color, BackgroundColor = ToTransparent(color), Fill = false };

    private static List<object> ScatterPoints(int count)
    {
        List<object> data = new(count);
        for (var i = 0; i < count; i++)
        {
            data.Add(new DataPoint { X = Random.Shared.Next(-100, 101), Y = Random.Shared.Next(-100, 101) });
        }

        return data;
    }

    private SampleCode UpdateCode()
    {
        var scales = Config.Options!.Scales!;
        var x = ((CartesianAxis)scales.X!).Position ?? "bottom";
        var y = ((CartesianAxis)scales.Y!).Position ?? "left";
        return new(
            $"var scales = config.Options!.Scales!;\n((CartesianAxis)scales.X!).Position = {Cs(x)};\n((CartesianAxis)scales.Y!).Position = {Cs(y)};\nconfig.UpdateChartOptions();",
            $"chart.options.scales.x.position = {Js(x)};\nchart.options.scales.y.position = {Js(y)};\nchart.update();");
    }
}
