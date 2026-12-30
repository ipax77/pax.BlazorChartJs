namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Titles;

public partial class TitleAlignmentSample
{
    private ChartJsConfig Config { get; } = new()
    {
        Type = ChartType.line,
        Data = new ChartJsData
        {
            Labels = ["January", "February", "March", "April", "May", "June", "July"],
            Datasets =
            [
                new LineDataset
                {
                    Label = "Dataset 1",
                    Data = Enumerable.Range(0, 7).Select(_ => (object)Random.Shared.Next(-100, 101)).ToList(),
                    BorderColor = "rgb(255, 99, 132)",
                    BackgroundColor = "rgba(255, 99, 132, 0.5)",
                },
            ],
        },
        Options = new ChartJsOptions
        {
            Plugins = new Plugins
            {
                Title = new Title { Display = true, Text = "Chart Title", Align = "center" },
            },
        },
    };

    private IReadOnlyList<ChartJsDocsAction> Actions { get; set; } = [];
    private IReadOnlyList<SampleTab> Tabs { get; set; } = [];

    protected override void OnInitialized()
    {
        Actions =
        [
            CreateAction("title-alignment-start", "Title Alignment: start", () => Align("start")),
            CreateAction("title-alignment-center", "Title Alignment: center (default)", () => Align("center")),
            CreateAction("title-alignment-end", "Title Alignment: end", () => Align("end")),
        ];
        Tabs = [SampleTab.Update(UpdateCode), SampleTab.Config(Config), SampleTab.Setup(Config)];
    }

    private void Align(string alignment)
    {
        Config.Options!.Plugins!.Title!.Align = alignment;
        Config.UpdateChartOptions();
    }

    private SampleCode UpdateCode() => SampleCode.Option(
        "Plugins!.Title!.Align", "plugins.title.align", Config.Options!.Plugins!.Title!.Align);
}
