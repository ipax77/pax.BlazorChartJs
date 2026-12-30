using Microsoft.AspNetCore.Components;

namespace pax.BlazorChartJs.samplelib;

public partial class HtmlLegendChartComp : ComponentBase
{
    private bool showLegend = true;
    private ChartJsConfig chartJsConfig = null!;
    private bool toggleOnClick = true;
    private string? lastClicked;
    private string? hoveredTeam;

    protected override void OnInitialized()
    {
        chartJsConfig = new()
        {
            Type = ChartType.line,
            Data = new ChartJsData()
            {
                Labels = [
                    "Red", "Blue", "Yellow", "Green", "Purple", "Orange"
                ],
                Datasets = [
                    new LineDataset()
                    {
                        Label = "Team 1",
                        Data = [ 1, 2, 3, 4, 5, 6 ],
                        BackgroundColor = "lightblue",
                        BorderColor = "blue",
                        BorderWidth = 5,
                        PointRadius = 6,
                        PointBorderWidth = 3,
                        PointHitRadius = 6,
                        PointHoverRadius = 8,
                        PointHoverBorderWidth = 4,
                    },
                    new LineDataset()
                    {
                        Label = "Team 2",
                        Data = [ 6, 5, 4, 3, 2, 1 ],
                        BackgroundColor = "lightgreen",
                        BorderColor = "green",
                        BorderWidth = 5,
                        PointRadius = 6,
                        PointBorderWidth = 3,
                        PointHitRadius = 6,
                        PointHoverRadius = 8,
                        PointHoverBorderWidth = 4,
                    }
                ]
            },
            Options = new ChartJsOptions()
            {
                Responsive = true,
                Plugins = new Plugins()
                {
                    Legend = new Legend()
                    {
                        Display = false
                    }
                }
            }
        };

        base.OnInitialized();
    }

    private void Randomize()
    {
        var data = ChartUtils.GetRandomData(chartJsConfig.Data.Datasets.Count, chartJsConfig.Data.Labels.Count, -100, 100);

        Dictionary<ChartJsDataset, SetDataObject> chartData = [];

        for (int i = 0; i < chartJsConfig.Data.Datasets.Count; i++)
        {
            var dataset = chartJsConfig.Data.Datasets.ElementAt(i);
            var dataList = data.ElementAt(i);
            chartData.Add(dataset, new SetDataObject(dataList));
        }
        chartJsConfig.SetData(chartData);
    }

    private void AddDataset()
    {
        var dataset = ChartUtils.GetRandomDataset(chartJsConfig.Type == null ? ChartType.bar : chartJsConfig.Type.Value, chartJsConfig.Data.Datasets.Count + 1, chartJsConfig.Data.Labels.Count);
        if (dataset is LineDataset lineDataset)
        {
            lineDataset.BorderWidth = 3;
            lineDataset.PointHitRadius = 6;
            lineDataset.PointHoverRadius = 8;
            lineDataset.PointHoverBorderWidth = 4;
        }
        chartJsConfig.AddDataset(dataset);
    }

    private void RemoveLastDataset()
    {
        if (chartJsConfig.Data.Datasets.Count > 0)
        {
            chartJsConfig.RemoveDataset(chartJsConfig.Data.Datasets.Last());
        }
    }
}
