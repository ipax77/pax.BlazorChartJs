using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;
using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleValueWriter;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Tooltips;

public partial class TooltipInteractionsSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("mode-index", "Mode: index", () => SetTooltipMode("index", "xy")),
            CreateAction("mode-dataset", "Mode: dataset", () => SetTooltipMode("dataset", "xy")),
            CreateAction("mode-point", "Mode: point", () => SetTooltipMode("point", "xy")),
            CreateAction("mode-nearest-xy", "Mode: nearest, axis: xy", () => SetTooltipMode("nearest", "xy")),
            CreateAction("mode-nearest-x", "Mode: nearest, axis: x", () => SetTooltipMode("nearest", "x")),
            CreateAction("mode-nearest-y", "Mode: nearest, axis: y", () => SetTooltipMode("nearest", "y")),
            CreateAction("mode-x", "Mode: x", () => SetTooltipMode("x")),
            CreateAction("mode-y", "Mode: y", () => SetTooltipMode("y")),
            CreateAction("toggle-intersect", "Toggle Intersect", ToggleTooltipIntersect),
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
                Labels = MonthLabels(7),
                Datasets =
                [
                    Line("Dataset 1", Red, RandomNumbers(7, -100, 100)),
                    Line("Dataset 2", Blue, RandomNumbers(7, -100, 100)),
                ],
            },
            Options = new ChartJsOptions
            {
                Interaction = new Interactions { Mode = "index", Intersect = false },
                Plugins = new Plugins
                {
                    Title = new Title
                    {
                        Display = true,
                        Text = ChartJsFunction.FromName("tooltipInteractionTitle"),
                    },
                },
            },
        };
    }

    private void SetTooltipMode(string mode, string? axis = null)
    {
        Config.Options!.Interaction ??= new Interactions { Intersect = false };
        Config.Options.Interaction.Mode = mode;
        Config.Options.Interaction.Axis = axis;
        Config.UpdateChartOptions();
    }

    private void ToggleTooltipIntersect()
    {
        Config.Options!.Interaction ??= new Interactions { Mode = "index", Intersect = false };
        Config.Options.Interaction.Intersect = !(Config.Options.Interaction.Intersect ?? false);
        Config.UpdateChartOptions();
    }

    private static readonly string TooltipInteractionsCallbacksCode = CallbackModuleCode(
        """
          tooltipInteractionTitle(context) {
            const { axis = 'xy', intersect, mode } = context.chart.options.interaction;
            return `Mode: ${mode}, axis: ${axis}, intersect: ${intersect}`;
          }
        """);

    private SampleCode UpdateCode()
    {
        var interaction = Config.Options!.Interaction!;
        if (LatestAction == "toggle-intersect")
        {
            return SampleCode.Option("Interaction!.Intersect", "interaction.intersect", interaction.Intersect);
        }

        return new(
            $"var interaction = config.Options!.Interaction!;\ninteraction.Mode = {Cs(interaction.Mode)};\ninteraction.Axis = {Cs(interaction.Axis)};\nconfig.UpdateChartOptions();",
            $"chart.options.interaction.mode = {Js(interaction.Mode)};\nchart.options.interaction.axis = {Js(interaction.Axis)};\nchart.update();");
    }
}
