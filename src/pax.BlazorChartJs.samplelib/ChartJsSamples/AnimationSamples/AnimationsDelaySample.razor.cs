using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AnimationSamples;

public partial class AnimationsDelaySample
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
        Tabs = [SampleTab.Config(Config), AnimationTab(), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
    }

    private static ChartJsConfig CreateConfig()
    {
        return new()
        {
            Type = ChartType.bar,
            Data = new ChartJsData
            {
                Labels = MonthLabels(7),
                Datasets =
                [
                    new BarDataset
                    {
                        Label = "Dataset 1",
                        Data = RandomNumbers(7, -100, 100),
                        BackgroundColor = Red,
                    },
                    new BarDataset
                    {
                        Label = "Dataset 2",
                        Data = RandomNumbers(7, -100, 100),
                        BackgroundColor = Blue,
                    },
                    new BarDataset
                    {
                        Label = "Dataset 3",
                        Data = RandomNumbers(7, -100, 100),
                        BackgroundColor = Green,
                    },
                ],
            },
            Options = new ChartJsOptions
            {
                Animation = new Animation
                {
                    Delay = ChartJsFunction.FromName("animationDelay"),
                    OnComplete = ChartJsFunction.FromName("animationComplete"),
                },
                Scales = new ChartJsOptionsScales
                {
                    X = new CartesianAxis { Stacked = true },
                    Y = new CartesianAxis { Stacked = true },
                },
            },
        };
    }

    private static readonly string AnimationDelayCallbacksCode = CallbackModuleCode(
        """
          animationDelay(context) {
            let delay = 0;
            if (context.type === 'data' && context.mode === 'default' && !context.chart.$delayStarted) {
              delay = context.dataIndex * 300 + context.datasetIndex * 100;
            }
            return delay;
          },
          animationComplete(context) {
            context.chart.$delayStarted = true;
          }
        """);

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
    {
        var count = dataset.Data.Count == 0 ? 7 : dataset.Data.Count;
        return RandomNumbers(count, -100, 100);
    });

    private SampleTab AnimationTab() => new("animation", "Animation", () => new SampleCode(
        AnimationCode.CreateCSharpAnimationCode(Config, "Delay"),
        AnimationCode.CreateJavaScriptAnimationCode(Config, "Delay")));

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
