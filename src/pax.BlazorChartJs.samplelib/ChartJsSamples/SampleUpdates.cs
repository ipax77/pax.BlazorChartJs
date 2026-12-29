namespace pax.BlazorChartJs.samplelib.ChartJsSamples;

internal static class SampleUpdates
{
    internal static void SetData(ChartJsConfig config, Func<ChartJsDataset, int, IList<object>> createValues)
    {
        var datasets = config.Data.Datasets;
        Dictionary<ChartJsDataset, SetDataObject> values = new(datasets.Count);
        for (var i = 0; i < datasets.Count; i++)
        {
            values[datasets[i]] = new SetDataObject(createValues(datasets[i], i));
        }

        config.SetData(values);
    }

    internal static void RemoveDataset(ChartJsConfig config)
    {
        if (config.Data.Datasets.Count > 0)
        {
            config.RemoveDataset(config.Data.Datasets[^1]);
        }
    }

    internal static void RemoveData(ChartJsConfig config)
    {
        if (config.Data.Datasets.Any(dataset => dataset.Data.Count > 0))
        {
            config.RemoveData();
        }
    }
}
