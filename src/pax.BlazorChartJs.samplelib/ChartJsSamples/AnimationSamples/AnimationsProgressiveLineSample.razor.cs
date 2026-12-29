using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AnimationSamples;

public partial class AnimationsProgressiveLineSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Tabs = [SampleTab.Config(Config), AnimationTab(), new SampleTab("data", "Data", ProgressiveLine.Generator)];
    }

    private static ChartJsConfig CreateConfig()
    {
        return ProgressiveLine.ProgressiveLineConfig("linear");
    }

    private static readonly string AnimationProgressiveCallbacksCode = CallbackModuleCode(
        """
          animationProgressiveFromNaN() {
            return NaN;
          },
          animationProgressivePreviousY(context) {
            if (context.index === 0) {
              return context.chart.scales.y.getPixelForValue(100);
            }

            return context.chart.getDatasetMeta(context.datasetIndex).data[context.index - 1].getProps(['y'], true).y;
          },
          animationProgressiveDelay(context) {
            if (context.type !== 'data' || context.xStarted) {
              return 0;
            }

            context.xStarted = true;
            return context.index * (10000 / context.chart.data.datasets[0].data.length);
          },
          animationProgressiveYDelay(context) {
            if (context.type !== 'data' || context.yStarted) {
              return 0;
            }

            context.yStarted = true;
            return context.index * (10000 / context.chart.data.datasets[0].data.length);
          }
        """);

    private SampleTab AnimationTab() => new("animation", "Animation", () => new SampleCode(
        AnimationCode.CreateCSharpAnimationCode(Config, "Progressive Line"),
        AnimationCode.CreateJavaScriptAnimationCode(Config, "Progressive Line")));
}
