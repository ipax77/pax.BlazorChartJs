using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;
using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleValueWriter;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.ScaleOptions;

public partial class ScaleOptionsTicksSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("align-start", "Tick Alignment: start", () => SetTickAlign("start")),
            CreateAction("align-center", "Tick Alignment: center (default)", () => SetTickAlign("center")),
            CreateAction("align-end", "Tick Alignment: end", () => SetTickAlign("end")),
        ];
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig()
    {
        var labels = new List<string> { "June\n2015", "July", "August", "September", "October", "November", "December", "January\n2016", "February", "March", "April", "May" };
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = labels,
                Datasets =
                [
                    Line("Dataset 1", Red, RandomNumbers(labels.Count, 0, 100)),
                    Line("Dataset 2", Blue, RandomNumbers(labels.Count, 0, 100)),
                ],
            },
            Options = new ChartJsOptions
            {
                Scales = new ChartJsOptionsScales
                {
                    X = new CartesianAxis
                    {
                        Ticks = new CartesianAxisTick
                        {
                            Callback = ChartJsFunction.FromName("scaleOptionsTickLabel"),
                            Color = "red",
                            Align = "center",
                        },
                    },
                },
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = "Chart with Tick Configuration" },
                },
            },
        };
    }

    private void SetTickAlign(string align)
    {
        if (Config.Options?.Scales?.X?.Ticks is CartesianAxisTick ticks)
        {
            ticks.Align = align;
            Config.UpdateChartOptions();
        }
    }

    private const string ScaleOptionsTicksCallbacksCode =
        $$"""
        // Register this once with AddChartJs in the host app.
        options.ChartJsCallbacksModuleLocation = "{{CallbackModuleLocation}}";

        // chartJsCallbacks.js
        const callbacks = Object.assign(Object.create(null), {
          scaleOptionsTickLabel(value, index) {
            const label = this.getLabelForValue(value);
            return index % 2 === 0
              ? (Array.isArray(label) ? label : `${label}`.split('\n'))
              : '';
          }
        });

        export const chartJsCallbacks = Object.freeze(callbacks);
        """;

    private SampleCode UpdateCode()
    {
        var align = ((CartesianAxisTick)Config.Options!.Scales!.X!.Ticks!).Align;
        return new(
            $"((CartesianAxisTick)config.Options!.Scales!.X!.Ticks!).Align = {Cs(align)};\nconfig.UpdateChartOptions();",
            $"chart.options.scales.x.ticks.align = {Js(align)};\nchart.update();");
    }
}
