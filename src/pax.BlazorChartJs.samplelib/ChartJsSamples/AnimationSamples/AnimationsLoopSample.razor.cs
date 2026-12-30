using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AnimationSamples;

public partial class AnimationsLoopSample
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
        return new()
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
                        Data = RandomNumbers(7, -100, 100),
                        BorderColor = Red,
                        BackgroundColor = RedTransparent,
                        Tension = 0.4,
                    },
                    new LineDataset
                    {
                        Label = "Dataset 2",
                        Data = RandomNumbers(7, -100, 100),
                        BorderColor = Blue,
                        BackgroundColor = BlueTransparent,
                        Tension = 0.2,
                    },
                ],
            },
            Options = new ChartJsOptions
            {
                Animations = new Animations
                {
                    Radius = new Animations
                    {
                        Duration = 400,
                        Easing = "linear",
                        Loop = ChartJsFunction.FromName("animationLoopRadius"),
                    },
                },
                Elements = new ChartJsElementsOptions
                {
                    Point = new ChartJsPointElementOptions
                    {
                        HoverRadius = 12,
                        HoverBackgroundColor = "yellow",
                    },
                },
                Interaction = new Interactions { Mode = "nearest", Intersect = false, Axis = "x" },
                Plugins = new Plugins { Tooltip = new Tooltip { Enabled = false } },
            },
        };
    }

    private static readonly string AnimationLoopCallbacksCode = CallbackModuleCode(
        """
          animationLoopRadius(context) {
            return context.active;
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
        AnimationCode.CreateCSharpAnimationCode(Config, "Loop"),
        AnimationCode.CreateJavaScriptAnimationCode(Config, "Loop")));

    private SampleCode UpdateCode() => SampleCode.DataUpdate(Config, LatestAction);
}
