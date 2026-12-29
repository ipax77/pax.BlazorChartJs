using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Legends;

public partial class LegendEventsSample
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
        return new()
        {
            Type = ChartType.pie,
            Data = new ChartJsData
            {
                Labels = ["Red", "Blue", "Yellow", "Green", "Purple", "Orange"],
                Datasets =
                [
                    new PieDataset
                    {
                        Label = "# of Votes",
                        Data = [12, 19, 3, 5, 2, 3],
                        BorderWidth = 1,
                        BackgroundColor = PieColors.ToList(),
                    },
                ],
            },
            Options = new ChartJsOptions
            {
                Plugins = new Plugins
                {
                    Legend = new Legend
                    {
                        OnHover = ChartJsFunction.FromName("legendHandleHover"),
                        OnLeave = ChartJsFunction.FromName("legendHandleLeave"),
                    },
                },
            },
        };
    }

    private static readonly string LegendEventsCallbacksCode = CallbackModuleCode(
        """
          legendHandleHover(_event, item, legend) {
            legend.chart.data.datasets[0].backgroundColor.forEach((color, index, colors) => {
              colors[index] = index === item.index || color.length === 9 ? color : `${color}4D`;
            });
            legend.chart.update();
          },
          legendHandleLeave(_event, _item, legend) {
            legend.chart.data.datasets[0].backgroundColor.forEach((color, index, colors) => {
              colors[index] = color.length === 9 ? color.slice(0, -2) : color;
            });
            legend.chart.update();
          }
        """);
}
