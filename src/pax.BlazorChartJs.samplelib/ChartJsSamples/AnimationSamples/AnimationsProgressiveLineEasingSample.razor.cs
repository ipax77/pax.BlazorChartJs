using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AnimationSamples;

public partial class AnimationsProgressiveLineEasingSample : IAsyncDisposable
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("easing-ease-out-quad", "easeOutQuad", () => SetProgressiveEasing("easeOutQuad")),
            CreateAction("easing-ease-out-cubic", "easeOutCubic", () => SetProgressiveEasing("easeOutCubic")),
            CreateAction("easing-ease-out-quart", "easeOutQuart", () => SetProgressiveEasing("easeOutQuart")),
            CreateAction("easing-ease-out-quint", "easeOutQuint", () => SetProgressiveEasing("easeOutQuint")),
            CreateAction("easing-ease-in-quad", "easeInQuad", () => SetProgressiveEasing("easeInQuad")),
            CreateAction("easing-ease-in-cubic", "easeInCubic", () => SetProgressiveEasing("easeInCubic")),
            CreateAction("easing-ease-in-quart", "easeInQuart", () => SetProgressiveEasing("easeInQuart")),
            CreateAction("easing-ease-in-quint", "easeInQuint", () => SetProgressiveEasing("easeInQuint")),
        ];
        Tabs = [SampleTab.Config(Config), AnimationTab(), new SampleTab("data", "Data", ProgressiveLine.Generator), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig()
    {
        return ProgressiveLine.ProgressiveLineConfig("easeOutQuad", includeTitle: true);
    }

    private static readonly string AnimationProgressiveEasingCallbacksCode = CallbackModuleCode(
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
          animationProgressiveEasingTitle(context) {
            return context.chart.options.animation?.easing ?? 'easeOutQuad';
          },
          animationProgressiveEasingDelay(context) {
            if (context.type !== 'data' || context.xStarted) {
              return 0;
            }

            context.xStarted = true;
            return progressiveDelay(context);
          },
          animationProgressiveEasingYDelay(context) {
            if (context.type !== 'data' || context.yStarted) {
              return 0;
            }

            context.yStarted = true;
            return progressiveDelay(context);
          }
        """,
        """
        function getProgressiveEasing(context) {
          const easingName = context.chart.options.animation?.easing ?? 'linear';
          const effects = Chart.helpers?.easingEffects ?? {};
          return effects[easingName] ?? effects.linear ?? (value => value);
        }

        function progressiveDelay(context) {
          const dataLength = context.chart.data.datasets[0]?.data?.length || 1;
          const totalDuration = context.chart.options.animation?.duration ?? 10000;
          return getProgressiveEasing(context)(context.index / dataLength) * totalDuration;
        }
        """,
        """
        export function restartProgressiveLineEasing(chartId, easingName) {
          const chart = Chart.getChart(chartId);
          if (!chart) {
            return;
          }

          chart.stop();
          chart.options.animation ??= {};
          chart.options.animation.easing = easingName;
          chart.options.animations ??= {};

          if (chart.options.animations.x) {
            chart.options.animations.x.easing = 'linear';
          }

          if (chart.options.animations.y) {
            chart.options.animations.y.easing = 'linear';
          }

          const length = chart.data.datasets[0]?.data?.length ?? 0;
          for (let datasetIndex = 0; datasetIndex < chart.data.datasets.length; datasetIndex++) {
            const meta = chart.getDatasetMeta(datasetIndex);
            for (let dataIndex = 0; dataIndex < length; dataIndex++) {
              const context = meta.controller.getContext(dataIndex);
              context.xStarted = false;
              context.yStarted = false;
            }
          }

          chart.update();
        }
        """);

    private SampleTab AnimationTab() => new("animation", "Animation", () => new SampleCode(
        AnimationCode.CreateCSharpAnimationCode(Config, "Progressive Line With Easing"),
        AnimationCode.CreateJavaScriptAnimationCode(Config, "Progressive Line With Easing")));

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    private IJSObjectReference? callbacksModule;

    private async Task SetProgressiveEasing(string easing)
    {
        ((Animation)Config.Options!.Animation!).Easing = easing;

        // Blazor resolves ./ imports against the app's base URI, including the GitHub Pages project path.
        callbacksModule ??= await JSRuntime.InvokeAsync<IJSObjectReference>("import", "." + CallbackModuleLocation).ConfigureAwait(false);
        await callbacksModule.InvokeVoidAsync("restartProgressiveLineEasing", Config.ChartJsConfigGuid.ToString(), easing).ConfigureAwait(false);
    }

    public async ValueTask DisposeAsync()
    {
        if (callbacksModule is not null)
        {
            await callbacksModule.DisposeAsync().ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }

    private SampleCode UpdateCode()
    {
        var easing = ((Animation)Config.Options!.Animation!).Easing;
        return new(
            $$"""
            var easing = {{SampleValueWriter.Cs(easing)}};
            ((Animation)config.Options!.Animation!).Easing = easing;
            await using var module = await JSRuntime.InvokeAsync<IJSObjectReference>(
                "import", ".{{CallbackModuleLocation}}");
            await module.InvokeVoidAsync("restartProgressiveLineEasing", config.ChartJsConfigGuid.ToString(), easing);
            """,
            $"restartProgressiveLineEasing(chart.canvas.id, {SampleValueWriter.Js(easing)});");
    }
}
