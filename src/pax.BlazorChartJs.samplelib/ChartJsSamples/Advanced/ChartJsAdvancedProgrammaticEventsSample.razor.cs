using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Advanced;

public sealed partial class ChartJsAdvancedProgrammaticEventsSample : ChartJsAdvancedProgrammaticEventsSampleBase
{
}

public abstract class ChartJsAdvancedProgrammaticEventsSampleBase : ChartJsDocsBaseComponent, IAsyncDisposable
{
    private const int DataCount = 7;
    private const int RandomMin = -100;
    private const int RandomMax = 100;
    private const string ProgrammaticEventsModule = "./_content/pax.BlazorChartJs.samplelib/programmaticEvents.js";
    private const string Red = "rgb(255, 99, 132)";
    private const string RedTransparent = "rgba(255, 99, 132, 0.5)";
    private const string Blue = "rgb(54, 162, 235)";
    private const string BlueTransparent = "rgba(54, 162, 235, 0.5)";

    private static readonly string[] MonthLabels =
    [
        "January",
        "February",
        "March",
        "April",
        "May",
        "June",
        "July",
    ];

    private readonly ChartJsConfig config = CreateProgrammaticEventsConfig();
    private IJSObjectReference? programmaticEventsModule;
    private IReadOnlyList<ChartJsDocsAction> actions = [];

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    protected ChartJsConfig Config => config;

    protected IReadOnlyList<ChartJsDocsAction> Actions => actions;

    protected override void OnInitialized()
    {
        actions =
        [
            CreateAction("trigger-hover", "Trigger Hover", TriggerHover),
            CreateAction("trigger-tooltip", "Trigger Tooltip", TriggerTooltip),
        ];
    }

    protected IReadOnlyList<SampleTab> Tabs =>
    [
        SampleTab.Config(Config),
        new("hover", "Hover", () => HoverCode),
        new("tooltip", "Tooltip", () => TooltipCode),
        new("setup", "Setup", SetupCode),
        SampleTab.Update(UpdateCode),
    ];

    private static readonly SampleCode HoverCode = new(
        """
        async Task TriggerHover()
        {
            await module.InvokeVoidAsync(
                "triggerHover",
                config.ChartJsConfigGuid.ToString());
        }
        """,
        """
        function triggerHover(chart) {
          if (chart.getActiveElements().length > 0) {
            chart.setActiveElements([]);
          } else {
            chart.setActiveElements([
              { datasetIndex: 0, index: 0 },
              { datasetIndex: 1, index: 0 }
            ]);
          }

          chart.update();
        }
        """);

    private static readonly SampleCode TooltipCode = new(
        """
        async Task TriggerTooltip()
        {
            await module.InvokeVoidAsync(
                "triggerTooltip",
                config.ChartJsConfigGuid.ToString());
        }
        """,
        """
        function triggerTooltip(chart) {
          const tooltip = chart.tooltip;
          if (tooltip.getActiveElements().length > 0) {
            tooltip.setActiveElements([], {x: 0, y: 0});
          } else {
            const chartArea = chart.chartArea;
            tooltip.setActiveElements([
              { datasetIndex: 0, index: 2 },
              { datasetIndex: 1, index: 2 }
            ], {
              x: (chartArea.left + chartArea.right) / 2,
              y: (chartArea.top + chartArea.bottom) / 2
            });
          }

          chart.update();
        }
        """);

    private SampleCode UpdateCode() => LatestAction == "trigger-tooltip"
        ? new("await TriggerTooltip();", "triggerTooltip(chart);")
        : new("await TriggerHover();", "triggerHover(chart);");

    private SampleCode SetupCode()
    {
        var data = SampleCode.Data(Config);
        return data with
        {
            CSharp = data.CSharp + "\n\nvar module = await JSRuntime.InvokeAsync<IJSObjectReference>(" +
                $"\"import\", \"{ProgrammaticEventsModule}\");",
        };
    }

    public async ValueTask DisposeAsync()
    {
        if (programmaticEventsModule is not null)
        {
            await programmaticEventsModule.DisposeAsync().ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }

    private static ChartJsConfig CreateProgrammaticEventsConfig()
    {
        return new ChartJsConfig
        {
            Type = ChartType.bar,
            Data = new ChartJsData
            {
                Labels = [.. MonthLabels],
                Datasets =
                [
                    CreateDataset("Dataset 1", Red, RedTransparent),
                    CreateDataset("Dataset 2", Blue, BlueTransparent),
                ],
            },
            Options = new ChartJsOptions(),
        };
    }

    private async Task TriggerHover()
    {
        var module = await GetProgrammaticEventsModule().ConfigureAwait(false);
        await module.InvokeVoidAsync("triggerHover", config.ChartJsConfigGuid.ToString()).ConfigureAwait(false);
    }

    private async Task TriggerTooltip()
    {
        var module = await GetProgrammaticEventsModule().ConfigureAwait(false);
        await module.InvokeVoidAsync("triggerTooltip", config.ChartJsConfigGuid.ToString()).ConfigureAwait(false);
    }

    private async ValueTask<IJSObjectReference> GetProgrammaticEventsModule()
    {
        programmaticEventsModule ??= await JSRuntime.InvokeAsync<IJSObjectReference>("import", ProgrammaticEventsModule).ConfigureAwait(false);
        return programmaticEventsModule;
    }

    private static BarDataset CreateDataset(string label, string borderColor, string backgroundColor)
    {
        return new BarDataset
        {
            Label = label,
            Data = RandomNumbers(),
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
            HoverBorderWidth = 5,
            HoverBorderColor = "green",
        };
    }

    private static List<object> RandomNumbers()
    {
        List<object> data = new(DataCount);

        for (var i = 0; i < DataCount; i++)
        {
            data.Add(Random.Shared.Next(RandomMin, RandomMax + 1));
        }

        return data;
    }
}
