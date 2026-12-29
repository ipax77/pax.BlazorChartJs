using pax.BlazorChartJs.samplelib.ChartJsSamples;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.LineCharts;

public partial class ChartJsLineSegmentsSample
{
    private readonly ChartJsConfig config = new()
    {
        Type = ChartType.line,
        Data = new ChartJsData
        {
            Labels = [.. InitialMonthLabels],
            Datasets =
            [
                new LineDataset
                {
                    Label = "My First Dataset",
                    Data = [65, 59, null!, 48, 56, 57, 40],
                    BorderColor = "rgb(75, 192, 192)",
                    Segment = new
                    {
                        BorderColor = ChartJsFunction.FromName("lineSegmentBorderColor"),
                        BorderDash = ChartJsFunction.FromName("lineSegmentBorderDash"),
                    },
                    SpanGaps = true,
                    Fill = false,
                    PointRadius = 0,
                },
            ],
        },
        Options = new ChartJsOptions
        {
            Interaction = new Interactions { Intersect = false },
        },
    };

    protected override string SampleId => "segments";

    protected override string Title => "Line Segment Styling";

    protected override string DocsHref => "https://www.chartjs.org/docs/latest/samples/line/segments.html";

    protected override ChartJsConfig Config => config;

    protected override IReadOnlyList<ChartJsDocsAction> Actions => NoActions;

    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config)];
    }

    private const string Callbacks =
        """
        // Register this once with AddChartJs in the host app.
        options.ChartJsCallbacksModuleLocation = "/_content/pax.BlazorChartJs.samplelib/chartJsCallbacks.js";

        // chartJsCallbacks.js
        const callbacks = Object.assign(Object.create(null), {
          lineSegmentBorderColor(context) {
            if (context.p0.skip || context.p1.skip) {
              return 'rgb(0,0,0,0.2)';
            }

            return context.p0.parsed.y > context.p1.parsed.y
              ? 'rgb(192,75,75)'
              : undefined;
          },
          lineSegmentBorderDash(context) {
            return context.p0.skip || context.p1.skip
              ? [6, 6]
              : undefined;
          }
        });

        export const chartJsCallbacks = Object.freeze(callbacks);
        """;
}
