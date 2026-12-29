using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Legends;

public partial class LegendHtmlSample : IAsyncDisposable
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Tabs =
        [
            SampleTab.Config(Config),
            new("registration", "Registration", () => RegistrationCode),
            SampleTab.Setup(Config),
        ];
    }

    private static ChartJsConfig CreateConfig()
    {
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = MonthLabels(7),
                Datasets =
                [
                    Line("Dataset: 1", Red, RandomNumbers(7, 0, 100)),
                    Line("Dataset: 2", Blue, RandomNumbers(7, 0, 100)),
                ],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    HtmlLegend = new HtmlLegendOptions { ContainerID = "legend-container" },
                    Legend = new Legend { Display = false },
                },
            },
        };
    }

    private static readonly SampleCode RegistrationCode = new(
        $$"""
        // Run once on ChartJsInitEvent and dispose the module with the component.
        var module = await JSRuntime.InvokeAsync<IJSObjectReference>("import", "{{HtmlLegendPluginModuleLocation}}");
        await module.InvokeVoidAsync("{{HtmlLegendPluginRegisterFunction}}");
        config.ReinitializeChart();
        """,
        $$"""
        // Load the gallery plugin after Chart.js and before creating the chart.
        const { registerHtmlLegendPlugin } = await import('{{HtmlLegendPluginModuleLocation}}');
        registerHtmlLegendPlugin();
        """);

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    private const string HtmlLegendPluginModuleLocation = "./_content/pax.BlazorChartJs.samplelib/htmlLegendPlugin.js";
    private const string HtmlLegendPluginRegisterFunction = "registerHtmlLegendPlugin";

    private IJSObjectReference? externalPluginModule;

    private async Task ChartEventTriggered(ChartJsEvent chartJsEvent)
    {
        if (chartJsEvent is not ChartJsInitEvent || externalPluginModule is not null)
        {
            return;
        }

        externalPluginModule = await JSRuntime.InvokeAsync<IJSObjectReference>("import", HtmlLegendPluginModuleLocation);
        await externalPluginModule.InvokeVoidAsync(HtmlLegendPluginRegisterFunction);
        Config.ReinitializeChart();
    }

    public async ValueTask DisposeAsync()
    {
        if (externalPluginModule is not null)
        {
            await externalPluginModule.DisposeAsync().ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }
}
