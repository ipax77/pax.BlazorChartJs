using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.PluginSamples;

public sealed partial class ChartJsPluginDoughnutEmptyStateSample : ChartJsPluginDoughnutEmptyStateSampleBase
{
}

public abstract class ChartJsPluginDoughnutEmptyStateSampleBase : ChartJsPluginSampleBase
{
    private readonly PluginSampleChartJsConfig config = CreateConfig();

    protected PluginSampleChartJsConfig Config => config;

    protected override string PluginId => "emptyDoughnut";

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
            "emptyDoughnut");
        """,
        """
        const emptyDoughnut = {
          id: 'emptyDoughnut',
          afterDraw(chart, _args, options) {
            const {datasets} = chart.data;
            let hasData = false;
            for (let i = 0; i < datasets.length; i += 1) {
              hasData |= datasets[i].data.length > 0;
            }

            if (!hasData) {
              const {chartArea: {left, top, right, bottom}, ctx} = chart;
              const centerX = (left + right) / 2;
              const centerY = (top + bottom) / 2;
              const radius = Math.min(right - left, bottom - top) / 2;
              ctx.beginPath();
              ctx.lineWidth = options.width || 2;
              ctx.strokeStyle = options.color || 'rgba(255, 128, 0, 0.5)';
              ctx.arc(centerX, centerY, radius - (options.radiusDecrease || 0), 0, 2 * Math.PI);
              ctx.stroke();
            }
          }
        };
        """);

    protected static string PluginModuleCode => ChartJsPluginCode.EmptyDoughnut;

    private static PluginSampleChartJsConfig CreateConfig()
    {
        return new PluginSampleChartJsConfig
        {
            Type = ChartType.doughnut,
            Data = new ChartJsData
            {
                Labels = [],
                Datasets =
                [
                    new DoughnutDataset
                    {
                        Label = "Dataset 1",
                        Data = [],
                    },
                ],
            },
            Options = new PluginSampleChartJsOptions
            {
                Plugins = new PluginSamplePlugins
                {
                    EmptyDoughnut = new EmptyDoughnutOptions
                    {
                        Color = "rgba(255, 128, 0, 0.5)",
                        Width = 2,
                        RadiusDecrease = 20,
                    },
                },
            },
        };
    }
}
