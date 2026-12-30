using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using pax.BlazorChartJs.BlazorLegend;

namespace pax.BlazorChartJs;

/// <summary>
/// ChartJsInterop
/// </summary>
/// <remarks>
/// ChartJsInterop
/// </remarks>
public sealed class ChartJsInterop(IJSRuntime jsRuntime, IOptions<ChartJsSetupOptions>? options) : IAsyncDisposable
{
    private const string ChartJsInteropVersion = "0.9.4.1";
    private readonly ChartJsSetupOptions? setupOptions = options?.Value;
    private readonly Lazy<Task<IJSObjectReference>> moduleTask = new(() => jsRuntime.InvokeAsync<IJSObjectReference>(
            "import", $"./_content/pax.BlazorChartJs/chartJsInterop.js?v={ChartJsInteropVersion}").AsTask());
    private SerializedChartJsPayload? serializedSetupDefaults;

    public IJSRuntime JsRuntime { get; } = jsRuntime;

    /// <summary>
    /// (Re-)initializes chart
    /// </summary>
    public async ValueTask<ChartJsInitResult> InitChart(ChartJsConfig config, DotNetObjectReference<ChartComponent> dotnetRef)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(dotnetRef);

        try
        {
            var module = await moduleTask.Value.ConfigureAwait(false);
            var serializedConfig = ChartJsSerializer.SerializeConfig(config);
            var serializedDefaults = SerializeSetupDefaults();
            return await module.InvokeAsync<ChartJsInitResult>(
                "initChart",
                setupOptions,
                config.ChartJsConfigGuid,
                serializedConfig.Json,
                serializedConfig.HasChartJsFunctions,
                dotnetRef,
                serializedDefaults.Json,
                serializedDefaults.HasChartJsFunctions,
                serializedDefaults.Json ?? String.Empty)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return new ChartJsInitResult { Success = false };
        }
        catch (JSDisconnectedException)
        {
            return new ChartJsInitResult { Success = false };
        }
    }

    /// <summary>
    /// Update Chart options
    /// </summary>
    public async ValueTask UpdateChartOptions(ChartJsConfig config, DotNetObjectReference<ChartComponent> dotnetRef)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(dotnetRef);

        var module = await moduleTask.Value.ConfigureAwait(false);
        var serializedOptions = ChartJsSerializer.SerializeOptions(config);
        await module.InvokeVoidAsync("updateChartOptions", config.ChartJsConfigGuid, setupOptions, serializedOptions.Json, serializedOptions.HasChartJsFunctions)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// SetDatasetsData
    /// </summary>
    public async ValueTask SetDatasetsData(Guid configGuid, Dictionary<ChartJsDataset, IList<object>> data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var module = await moduleTask.Value.ConfigureAwait(false);

        List<object> jsData = [];
        foreach (var ent in data)
        {
            jsData.Add(new
            {
                datasetId = ent.Key.Id,
                data = ent.Value
            });
        }

        await module.InvokeVoidAsync("setDatasetsData", configGuid, jsData)
            .ConfigureAwait(false);
    }

    public async ValueTask SetDatasetBinaryData(Guid configGuid, ChartJsBinaryDatasetPayload payload, string updateMode = "none")
    {
        ArgumentNullException.ThrowIfNull(payload);

        await SetDatasetsBinaryData(configGuid, [payload], updateMode).ConfigureAwait(false);
    }

    public async ValueTask SetDatasetsBinaryData(Guid configGuid, IReadOnlyList<ChartJsBinaryDatasetPayload> payloads, string updateMode = "none")
    {
        ArgumentNullException.ThrowIfNull(payloads);
        ArgumentNullException.ThrowIfNull(updateMode);

        if (payloads.Count == 0)
        {
            return;
        }

        ChartJsConfig.ValidateBinaryDatasetPayloads(payloads);

        var module = await moduleTask.Value.ConfigureAwait(false);
        object[] metadata = new object[payloads.Count];
        object?[] args = new object?[3 + payloads.Count];
        args[0] = configGuid;
        args[1] = metadata;
        args[2] = updateMode;

        for (int i = 0; i < payloads.Count; i++)
        {
            var payload = payloads[i];
            metadata[i] = new
            {
                datasetId = payload.DatasetId,
                count = payload.Count,
                format = payload.Format.ToString(),
                xOffset = payload.XOffset,
                yOffset = ChartJsConfig.GetEffectiveYOffset(payload),
                byteStride = payload.ByteStride
            };
            args[3 + i] = payload.Bytes;
        }

        await module.InvokeVoidAsync("setDatasetsBinaryData", args).ConfigureAwait(false);
    }

    /// <summary>
    /// Add last data to all datasets
    /// </summary>
    public async ValueTask AddDataToDataset(Guid configGuid, string? label, IList<object> data, IList<string>? backgroundColors, IList<string>? borderColors, int? atPosition)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("addChartDataToDatasets", configGuid, label, data, backgroundColors, borderColors, atPosition)
            .ConfigureAwait(false);
    }



    /// <summary>
    /// AddDataset
    /// </summary>
    public async ValueTask AddDataset(Guid configGuid, object dataset, string? afterDatasetId)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        var serializedDataset = ChartJsSerializer.Serialize(dataset);
        await module.InvokeVoidAsync("addChartDataset", configGuid, setupOptions, serializedDataset.Json, serializedDataset.HasChartJsFunctions, afterDatasetId)
                .ConfigureAwait(false);
    }


    /// <summary>
    /// RemoveDataset
    /// </summary>
    public async ValueTask RemoveDataset(Guid configGuid, string datasetId)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("removeDataset", configGuid, datasetId)
                .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes last data from all datasets
    /// </summary>
    public async ValueTask RemoveDataFromDatasets(Guid configGuid, int? atPosition)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("removeData", configGuid, atPosition)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Set chart labels
    /// </summary>
    public async ValueTask SetLabels(Guid configGuid, IList<string> labels)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("setLabels", configGuid, labels)
            .ConfigureAwait(false);
    }


    public async ValueTask ResizeChart(Guid configGuid, double? width = null, double? height = null)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("resizeChart", configGuid, width, height)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// returns png/jpeg data url of the image on the canvas <see href="https://www.chartjs.org/docs/latest/developers/api.html#tobase64image-type-quality">ChartJs docs</see>
    /// </summary>
    /// <param name="configGuid"></param>
    /// <param name="imageType"></param>
    /// <param name="quality"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <returns></returns>
    public async ValueTask<string> GetChartImage(Guid configGuid, string? imageType = null, int? quality = null, double? width = null, double? height = null)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        return await module.InvokeAsync<string>("getChartImage", configGuid, imageType, quality, width, height)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reset the chart to its state before the initial animation. 
    /// </summary>
    /// <param name="configGuid"></param>
    /// <returns></returns>
    public async ValueTask ResetChart(Guid configGuid)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("resetChart", configGuid)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Triggers a redraw of all chart elements. Note, this does not update elements for new data. Use .update() in that case.
    /// </summary>
    /// <param name="configGuid"></param>
    /// <returns></returns>
    public async ValueTask RenderChart(Guid configGuid)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("renderChart", configGuid)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Use this to stop any current animation. This will pause the chart during any current animation frame.
    /// Call .render() to re-animate.
    /// </summary>
    /// <param name="configGuid"></param>
    /// <returns></returns>
    public async ValueTask StopChart(Guid configGuid)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("stopChart", configGuid)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Sets the visibility for a given dataset. This can be used to build a chart legend in HTML.
    /// During click on one of the HTML items, you can call setDatasetVisibility to change the appropriate dataset.
    /// </summary>
    /// <param name="configGuid"></param>
    /// <param name="datasetIndex"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public async ValueTask SetDatasetVisibility(Guid configGuid, int datasetIndex, bool value)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("setDatasetVisibility", configGuid, datasetIndex, value)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Toggles the visibility of an item in all datasets. A dataset needs to explicitly support this feature for it to have an effect.
    /// From internal chart types, doughnut / pie, polar area, and bar use this.
    /// </summary>
    /// <param name="configGuid"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public async ValueTask ToggleDataVisibility(Guid configGuid, int index)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("toggleDataVisibility", configGuid, index)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Returns the stored visibility state of a data index for all datasets. Set by toggleDataVisibility.
    /// A dataset controller should use this method to determine if an item should not be visible.
    /// </summary>
    /// <param name="configGuid"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public async ValueTask<bool> GetDataVisibility(Guid configGuid, int index)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        return await module.InvokeAsync<bool>("getDataVisibility", configGuid, index)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// If dataIndex is not specified, sets the visibility for the given dataset to false. Updates the chart and animates the dataset with 'hide' mode.
    /// If dataIndex is specified, sets the hidden flag of that element to true and updates the chart.
    /// </summary>
    /// <param name="configGuid"></param>
    /// <param name="dataset"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public async ValueTask HideDataset(Guid configGuid, ChartJsDataset dataset, int? index)
    {
        ArgumentNullException.ThrowIfNull(dataset);

        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("hideDataset", configGuid, dataset.Id, index)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// If dataIndex is not specified, sets the visibility for the given dataset to true. Updates the chart and animates the dataset with 'show' mode.
    /// If dataIndex is specified, sets the hidden flag of that element to false and updates the chart.
    /// </summary>
    /// <param name="configGuid"></param>
    /// <param name="dataset"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public async ValueTask ShowDataset(Guid configGuid, ChartJsDataset dataset, int? index)
    {
        ArgumentNullException.ThrowIfNull(dataset);

        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("showDataset", configGuid, dataset.Id, index)
            .ConfigureAwait(false);
    }

    internal async ValueTask AddData(Guid configGuid, string? label, int? atPosition, Dictionary<string, AddDataObject> datas)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("addData", configGuid, label, atPosition, datas).ConfigureAwait(false);
    }

    internal async ValueTask RemoveData(Guid configGuid)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("removeData", configGuid).ConfigureAwait(false);
    }

    internal async ValueTask SetData(Guid configGuid, IList<string>? labels, Dictionary<string, SetDataObject> datas)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        // Only color updates need our converters. Blazor treats IndexableOption as a collection.
        foreach (var update in datas.Values)
        {
            if (update.BackgroundColor != null || update.BorderColor != null)
            {
                var payload = ChartJsSerializer.Serialize(datas);
                await module.InvokeVoidAsync("setData", configGuid, labels, payload.Json, setupOptions, payload.HasChartJsFunctions)
                    .ConfigureAwait(false);
                return;
            }
        }

        await module.InvokeVoidAsync("setData", configGuid, labels, datas).ConfigureAwait(false);
    }

    internal async ValueTask AddDatasets(Guid configGuid, IList<ChartJsDataset> datasets)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        var serializedDatasets = ChartJsSerializer.Serialize(datasets);
        await module.InvokeVoidAsync("addDatasets", configGuid, setupOptions, serializedDatasets.Json, serializedDatasets.HasChartJsFunctions).ConfigureAwait(false);
    }

    internal async ValueTask RemoveDatasets(Guid configGuid, IList<string> datasetIds)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("removeDatasets", configGuid, datasetIds).ConfigureAwait(false);
    }

    internal async ValueTask UpdateDatasets(Guid configGuid, IList<ChartJsDataset> datasets, bool smooth = false)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        var serializedDatasets = ChartJsSerializer.Serialize(datasets);
        if (smooth)
        {
            await module.InvokeVoidAsync("updateDatasetsSmooth", configGuid, setupOptions, serializedDatasets.Json, serializedDatasets.HasChartJsFunctions)
                .ConfigureAwait(false);
        }
        else
        {
            await module.InvokeVoidAsync("updateDatasets", configGuid, setupOptions, serializedDatasets.Json, serializedDatasets.HasChartJsFunctions)
                .ConfigureAwait(false);

        }
    }

    internal async ValueTask ApplyDatasetChangesSmooth(ChartJsConfig config, DatasetsSmoothChangeSet changeSet)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(changeSet);

        var module = await moduleTask.Value.ConfigureAwait(false);
        var datasetsToAdd = changeSet.DatasetsToAdd ?? [];
        var datasetsToUpdateSmooth = changeSet.DatasetsToUpdateSmooth ?? [];
        var datasetIdsToRemove = changeSet.DatasetIdsToRemove ?? [];
        var serializedDatasetsToAdd = ChartJsSerializer.Serialize(datasetsToAdd);
        var serializedDatasetsToUpdateSmooth = ChartJsSerializer.Serialize(datasetsToUpdateSmooth);
        var serializedOptions = changeSet.UpdateOptions
            ? ChartJsSerializer.SerializeOptions(config)
            : default;

        await module.InvokeVoidAsync(
            "applyDatasetChangesSmooth",
            config.ChartJsConfigGuid,
            setupOptions,
            changeSet.DesiredDatasetIds,
            serializedDatasetsToAdd.Json,
            serializedDatasetsToUpdateSmooth.Json,
            datasetIdsToRemove,
            changeSet.Labels,
            serializedOptions.Json,
            changeSet.UpdateAnimation,
            serializedDatasetsToAdd.HasChartJsFunctions || serializedDatasetsToUpdateSmooth.HasChartJsFunctions || serializedOptions.HasChartJsFunctions)
            .ConfigureAwait(false);
    }

    internal async ValueTask SetDatasets(Guid configGuid, IList<ChartJsDataset> datasets)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        var serializedDatasets = ChartJsSerializer.Serialize(datasets);
        await module.InvokeVoidAsync("setDatasets", configGuid, setupOptions, serializedDatasets.Json, serializedDatasets.HasChartJsFunctions).ConfigureAwait(false);
    }

    internal async ValueTask<List<ChartJsLegendItem>> GetLegendItems(Guid configGuid)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        return await module.InvokeAsync<List<ChartJsLegendItem>>("getLabels", configGuid).ConfigureAwait(false);
    }

    /// <summary>
    /// Returns a boolean if a dataset at the given index is currently visible.
    /// </summary>
    /// <param name="configGuid"></param>
    /// <param name="datasetIndex"></param>
    /// <returns></returns>
    public async ValueTask<bool> IsDatasetVisible(Guid configGuid, int datasetIndex)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        return await module.InvokeAsync<bool>("isDatasetVisible", configGuid, datasetIndex).ConfigureAwait(false);
    }

    /// <summary>
    /// Sets the active (hovered) elements for the chart. See the "Programmatic Events" sample file to see this in action.
    /// </summary>
    /// <param name="configGuid"></param>
    /// <param name="datasetIndex"></param>
    /// <returns></returns>
    public async ValueTask SetDatasetPointsActive(Guid configGuid, int datasetIndex)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("setDatasetPointsActive", configGuid, datasetIndex).ConfigureAwait(false);
    }

    internal async ValueTask WatchLegend(Guid configGuid, int generation, bool enabled, bool highlightFromChart)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("watchLegend", configGuid, generation, enabled, highlightFromChart).ConfigureAwait(false);
    }

    internal async ValueTask LegendInteraction(Guid configGuid, string key, string action)
    {
        var module = await moduleTask.Value.ConfigureAwait(false);
        await module.InvokeVoidAsync("legendInteraction", configGuid, key, action).ConfigureAwait(false);
    }

    internal async ValueTask DisposeChart(Guid configGuid)
    {
        // Prerendered components never import the module. A failed import has already
        // been reported by the operation that requested it; do not report it again here.
        if (!moduleTask.IsValueCreated)
        {
            return;
        }

        var pendingModule = moduleTask.Value;
        IJSObjectReference module;
        try
        {
            module = await pendingModule.ConfigureAwait(false);
        }
#pragma warning disable CA1031 // The operation awaiting this same import already reports its failure.
        catch (Exception) when (!pendingModule.IsCompletedSuccessfully)
        {
            return;
        }
#pragma warning restore CA1031

        try
        {
            await module.InvokeVoidAsync("disposeChart", configGuid).ConfigureAwait(false);
        }
        catch (AggregateException) { }
        catch (OperationCanceledException) { }
        catch (JSDisconnectedException) { }
        catch (InvalidOperationException)
        {
            // catch disposed exception for statically rendered components (e.g. RenderMode.Auto)
        }
    }

    private SerializedChartJsPayload SerializeSetupDefaults()
    {
        // Only publish the cached payload after serialization succeeds.
        return serializedSetupDefaults ??= setupOptions?.Defaults is { } defaults
            ? ChartJsSerializer.Serialize<object>(defaults)
            : default(SerializedChartJsPayload);
    }

    /// <summary>
    /// DisposeAsync
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);

        if (moduleTask.IsValueCreated)
        {
            var pendingModule = moduleTask.Value;
            IJSObjectReference module;
            try
            {
                module = await pendingModule.ConfigureAwait(false);
            }
#pragma warning disable CA1031 // The operation awaiting this same import already reports its failure.
            catch (Exception) when (!pendingModule.IsCompletedSuccessfully)
            {
                return;
            }
#pragma warning restore CA1031

            try
            {
                await module.DisposeAsync().ConfigureAwait(false);
            }
            catch (JSDisconnectedException)
            {
            }
        }
    }
}
