using static pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts.OtherChartData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts;

public partial class ChartJsMultiSeriesPieSample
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
        var config = CreateChart(
            ChartType.pie,
            String.Empty,
            [
                CreatePieDataset(null, [21, 79], ["#AAA", "#777"]),
                CreatePieDataset(null, [33, 67], ["hsl(0, 100%, 60%)", "hsl(0, 100%, 35%)"]),
                CreatePieDataset(null, [20, 80], ["hsl(100, 100%, 60%)", "hsl(100, 100%, 35%)"]),
                CreatePieDataset(null, [10, 90], ["hsl(180, 100%, 60%)", "hsl(180, 100%, 35%)"]),
            ],
            ["Overall Yay", "Overall Nay", "Group A Yay", "Group A Nay", "Group B Yay", "Group B Nay", "Group C Yay", "Group C Nay"],
            legendPosition: null);

        config.Options!.Plugins!.Legend = new Legend
        {
            Labels = new Labels { GenerateLabels = ChartJsFunction.FromName("multiSeriesPieGenerateLabels") },
            OnClick = ChartJsFunction.FromName("multiSeriesPieLegendClick"),
        };
        config.Options.Plugins.Tooltip = new Tooltip
        {
            Callbacks = new TooltipCallbacks { Title = ChartJsFunction.FromName("multiSeriesPieTooltipTitle") },
        };

        return config;
    }

    private const string MultiSeriesPieCallbacks =
        """
        // Register this once with AddChartJs in the host app.
        options.ChartJsCallbacksModuleLocation = "/_content/pax.BlazorChartJs.samplelib/chartJsCallbacks.js";

        // chartJsCallbacks.js
        const callbacks = Object.assign(Object.create(null), {
          multiSeriesPieGenerateLabels(chart) {
            const original = Chart.overrides.pie.plugins.legend.labels.generateLabels;
            const labelsOriginal = original.call(this, chart);
            const datasetColors = chart.data.datasets.flatMap(dataset => dataset.backgroundColor);

            labelsOriginal.forEach(label => {
              label.datasetIndex = (label.index - label.index % 2) / 2;
              label.hidden = !chart.isDatasetVisible(label.datasetIndex);
              label.fillStyle = datasetColors[label.index];
            });

            return labelsOriginal;
          },
          multiSeriesPieLegendClick(mouseEvent, legendItem, legend) {
            const meta = legend.chart.getDatasetMeta(legendItem.datasetIndex);
            meta.hidden = legend.chart.isDatasetVisible(legendItem.datasetIndex);
            legend.chart.update();
          },
          multiSeriesPieTooltipTitle(context) {
            const first = context?.[0];
            if (!first) {
              return '';
            }

            const labelIndex = first.datasetIndex * 2 + first.dataIndex;
            return `${first.chart.data.labels[labelIndex]}: ${first.formattedValue}`;
          }
        });

        export const chartJsCallbacks = Object.freeze(callbacks);
        """;
}
