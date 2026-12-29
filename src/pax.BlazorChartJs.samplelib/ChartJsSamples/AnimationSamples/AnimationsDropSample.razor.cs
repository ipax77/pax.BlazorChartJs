using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AnimationSamples;

public partial class AnimationsDropSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("randomize", "Randomize", Randomize),
            CreateAction("add-dataset", "Add Dataset", AddDataset),
            CreateAction("add-data", "Add Data", AddData),
            CreateAction("remove-dataset", "Remove Dataset", RemoveDataset),
            CreateAction("remove-data", "Remove Data", RemoveData),
        ];
        Tabs = [SampleTab.Config(Config), AnimationTab(), SampleTab.Setup(Config), SampleTab.Update(UpdateCode)];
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
                    new LineDataset
                    {
                        Label = "Dataset 1",
                        Animations = new Animations { Y = new Animations { Duration = 2000, Delay = 500 } },
                        Data = RandomNumbers(7, -100, 100),
                        BorderColor = Red,
                        BackgroundColor = RedTransparent,
                        Fill = 1,
                        Tension = 0.5,
                    },
                    Line("Dataset 2", Blue, RandomNumbers(7, -100, 100)),
                ],
            },
            Options = new ChartJsOptions
            {
                Interaction = new Interactions { Mode = "index", Intersect = false },
                Animations = new Animations
                {
                    Y = new Animations
                    {
                        Easing = "easeInOutElastic",
                        From = ChartJsFunction.FromName("animationDropFrom"),
                    },
                },
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = "Drop Animation" },
                },
            },
        };
    }

    private static readonly string AnimationDropCallbacksCode = CallbackModuleCode(
        """
          animationDropFrom(context) {
            if (context.type === 'data' && context.mode === 'default' && !context.dropped) {
              context.dropped = true;
              return 0;
            }

            return undefined;
          }
        """);

    private void Randomize() => SampleUpdates.SetData(Config, (dataset, _) =>
    {
        var count = dataset.Data.Count == 0 ? 7 : dataset.Data.Count;
        return RandomNumbers(count, -100, 100);
    });

    private void AddDataset()
    {
        var index = Config.Data.Datasets.Count;
        Config.AddDataset(new LineDataset
        {
            Label = $"Dataset {index + 1}",
            Data = RandomNumbers(Config.Data.Labels.Count == 0 ? 7 : Config.Data.Labels.Count, -100, 100),
            BorderColor = Palette[index % Palette.Length],
            BackgroundColor = ToTransparent(Palette[index % Palette.Length]),
        });
    }

    private void AddData()
    {
        if (Config.Data.Datasets.Count == 0)
        {
            return;
        }

        Dictionary<ChartJsDataset, AddDataObject> data = new(Config.Data.Datasets.Count);
        foreach (var dataset in Config.Data.Datasets)
        {
            data[dataset] = new AddDataObject(Random.Shared.Next(-100, 101));
        }

        Config.AddData(Months[Math.Min(Config.Data.Labels.Count, Months.Length - 1)], null, data);
    }

    private void RemoveDataset()
    {
        if (Config.Data.Datasets.Count > 0)
        {
            Config.RemoveDataset(Config.Data.Datasets[^1]);
        }
    }

    private void RemoveData()
    {
        if (Config.Data.Labels.Count > 0)
        {
            Config.RemoveData();
        }
    }

    private SampleTab AnimationTab() => new("animation", "Animation", () => new SampleCode(
        AnimationCode.CreateCSharpAnimationCode(Config, "Drop"),
        AnimationCode.CreateJavaScriptAnimationCode(Config, "Drop")));

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
