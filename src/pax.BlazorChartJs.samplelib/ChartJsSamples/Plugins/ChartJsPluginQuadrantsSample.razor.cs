using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.PluginSamples;

public sealed partial class ChartJsPluginQuadrantsSample : ChartJsPluginQuadrantsSampleBase
{
}

public abstract class ChartJsPluginQuadrantsSampleBase : ChartJsPluginSampleBase
{
    private const int DataCount = 7;
    private const string Red = "rgb(255, 99, 132)";
    private const string RedTransparent = "rgba(255, 99, 132, 0.5)";
    private const string Blue = "rgb(54, 162, 235)";
    private const string BlueTransparent = "rgba(54, 162, 235, 0.5)";
    private const string Green = "rgb(75, 192, 192)";
    private const string Yellow = "rgb(255, 205, 86)";

    private readonly PluginSampleChartJsConfig config = CreateConfig();

    protected PluginSampleChartJsConfig Config => config;

    protected override string PluginId => "quadrants";

    protected IReadOnlyList<SampleTab> Tabs =>
    [
        PluginConfigTab(Config),
        new("plugin", "Plugin", () => PluginCode),
        new("data", "Data", () => SampleCode.Data(Config)),
    ];

    private static readonly SampleCode PluginCode = new(
        """
        var module = await JSRuntime.InvokeAsync<IJSObjectReference>(
            "import",
            "./_content/pax.BlazorChartJs.samplelib/chartJsSamplePlugins.js");

        await module.InvokeVoidAsync(
            "registerPlugin",
            ChartJsSetupOptions.Value.ChartJsLocation,
            "quadrants");
        """,
        """
        const quadrants = {
          id: 'quadrants',
          beforeDraw(chart, _args, options) {
            const {ctx, chartArea: {left, top, right, bottom}, scales: {x, y}} = chart;
            const midX = x.getPixelForValue(0);
            const midY = y.getPixelForValue(0);
            ctx.save();
            ctx.fillStyle = options.topLeft;
            ctx.fillRect(left, top, midX - left, midY - top);
            ctx.fillStyle = options.topRight;
            ctx.fillRect(midX, top, right - midX, midY - top);
            ctx.fillStyle = options.bottomRight;
            ctx.fillRect(midX, midY, right - midX, bottom - midY);
            ctx.fillStyle = options.bottomLeft;
            ctx.fillRect(left, midY, midX - left, bottom - midY);
            ctx.restore();
          }
        };
        """);

    protected static string PluginModuleCode => ChartJsPluginCode.Quadrants;

    private static PluginSampleChartJsConfig CreateConfig()
    {
        return new PluginSampleChartJsConfig
        {
            Type = ChartType.scatter,
            Data = new ChartJsData
            {
                Datasets =
                [
                    CreateScatterDataset("Dataset 1", Red, RedTransparent),
                    CreateScatterDataset("Dataset 2", Blue, BlueTransparent),
                ],
            },
            Options = new PluginSampleChartJsOptions
            {
                Plugins = new PluginSamplePlugins
                {
                    Quadrants = new QuadrantsOptions
                    {
                        TopLeft = Red,
                        TopRight = Blue,
                        BottomRight = Green,
                        BottomLeft = Yellow,
                    },
                },
            },
        };
    }

    private static ScatterDataset CreateScatterDataset(string label, string borderColor, string backgroundColor)
    {
        return new ScatterDataset
        {
            Label = label,
            Data = RandomPoints(),
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
        };
    }

    private static List<object> RandomPoints()
    {
        List<object> points = new(DataCount);

        for (var i = 0; i < DataCount; i++)
        {
            points.Add(new DataPoint
            {
                X = Random.Shared.Next(-100, 101),
                Y = Random.Shared.Next(-100, 101),
            });
        }

        return points;
    }
}
