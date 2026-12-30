using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.ScaleOptions;

public partial class ScaleOptionsGridSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("randomize", "Randomize", Randomize),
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
                    Line("Dataset 1", Red, [10, 30, 39, 20, 25, 34, -10]),
                    Line("Dataset 2", Blue, [18, 33, 22, 19, 11, -39, 30]),
                ],
            },
            Options = new ChartJsOptions
            {
                Scales = new ChartJsOptionsScales
                {
                    X = new CartesianAxis
                    {
                        Border = new ChartJsAxisBorder { Display = true },
                        Grid = new ChartJsGrid { Display = true, DrawOnChartArea = true, DrawTicks = true },
                    },
                    Y = new CartesianAxis
                    {
                        Border = new ChartJsAxisBorder { Display = false },
                        Grid = new ChartJsGrid
                        {
                            Color = ChartJsFunction.FromName("scaleOptionsGridColor"),
                        },
                    },
                },
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = "Grid Line Settings" },
                },
            },
        };
    }

    private const string ScaleOptionsGridCallbacksCode =
        $$"""
        // Register this once with AddChartJs in the host app.
        options.ChartJsCallbacksModuleLocation = "{{CallbackModuleLocation}}";

        // chartJsCallbacks.js
        const callbacks = Object.assign(Object.create(null), {
          scaleOptionsGridColor(context) {
            if (context.tick.value > 0) {
              return '#4bc0c0';
            }

            if (context.tick.value < 0) {
              return '#ff6384';
            }

            return '#000000';
          }
        });

        export const chartJsCallbacks = Object.freeze(callbacks);
        """;

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
    {
        var count = dataset.Data.Count == 0 ? 7 : dataset.Data.Count;
        return RandomNumbers(count, -100, 100);
    });

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
