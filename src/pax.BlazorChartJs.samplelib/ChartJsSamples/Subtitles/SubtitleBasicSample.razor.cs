using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Subtitles;

public partial class SubtitleBasicSample
{
    private ChartJsConfig Config { get; } = CreateConfig();
    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Tabs = [SampleTab.Config(Config), SampleTab.Setup(Config)];
    }

    private static ChartJsConfig CreateConfig()
    {
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = MonthLabels(7),
                Datasets = [Line("Dataset 1", Red, RandomNumbers(7, -100, 100))],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = "Chart Title" },
                    Subtitle = new Title
                    {
                        Display = true,
                        Text = "Chart Subtitle",
                        Color = "blue",
                        Font = new Font
                        {
                            Size = 12,
                            Family = "tahoma",
                            Weight = "normal",
                            Style = "italic",
                        },
                        Padding = new Padding { Bottom = 10 },
                    },
                },
            },
        };
    }
}
