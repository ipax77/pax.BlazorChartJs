using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;

namespace PlaywrightTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class UpdateDatasetTests : PageTest
{
    [Test]
    public async Task UpdateChartTest()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/udpatechart");

        // Expect a title "to contain" a substring.
        await Expect(Page).ToHaveTitleAsync(new Regex("UpdateDatset Chart"),
            new PageAssertionsToHaveTitleOptions() { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        // GetCanvasId
        var canvas = Page.Locator("canvas");

        var canvasId = await canvas.GetAttributeAsync("id");
        Assert.That(Guid.TryParse(canvasId, out Guid canvasGuid), Is.True);

        // wait for ChartJs to load
        await Task.Delay(Startup.ChartJsLoadDelay);

        // create a locator
        var updateDataset = Page.GetByText("UpdateDataset", new PageGetByTextOptions() { Exact = true });

        // Expect an attribute "to be strictly equal" to the value.
        await Expect(updateDataset).ToHaveAttributeAsync("type", "button");

        // Click the button.
        await updateDataset.ClickAsync();

        // wait for Chartjs
        await Task.Delay(Startup.ChartJsComputeDelay);

        var borderWidthUpdate = await GetBorderWidth(canvasId);

        Assert.That(borderWidthUpdate, Is.EqualTo(3));

        // create a locator
        var resetDataset = Page.GetByText("ResetDataset", new PageGetByTextOptions() { Exact = true });

        // Expect an attribute "to be strictly equal" to the value.
        await Expect(resetDataset).ToHaveAttributeAsync("type", "button");

        // Click the button.
        await resetDataset.ClickAsync();

        // wait for Chartjs
        await Task.Delay(Startup.ChartJsComputeDelay);

        var borderWidthReset = await GetBorderWidth(canvasId);

        Assert.That(borderWidthReset, Is.EqualTo(1));
    }

    [Test]
    public async Task UpdateChartNullTest()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/udpatechart");

        // Expect a title "to contain" a substring.
        await Expect(Page).ToHaveTitleAsync(new Regex("UpdateDatset Chart"),
            new PageAssertionsToHaveTitleOptions() { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        // GetCanvasId
        var canvas = Page.Locator("canvas");

        var canvasId = await canvas.GetAttributeAsync("id");
        Assert.That(Guid.TryParse(canvasId, out Guid canvasGuid), Is.True);

        // wait for ChartJs to load
        await Task.Delay(Startup.ChartJsLoadDelay);

        // create a locator
        var updateDataset = Page.GetByText("UpdateDataset2", new PageGetByTextOptions() { Exact = true });

        // Expect an attribute "to be strictly equal" to the value.
        await Expect(updateDataset).ToHaveAttributeAsync("type", "button");

        // Click the button.
        await updateDataset.ClickAsync();

        // wait for Chartjs
        await Task.Delay(Startup.ChartJsComputeDelay);

        var barThicknessUpdate = await GetBarThickness(canvasId);

        Assert.That(barThicknessUpdate, Is.EqualTo(22));

        // create a locator
        var resetDataset = Page.GetByText("ResetDataset", new PageGetByTextOptions() { Exact = true });

        // Expect an attribute "to be strictly equal" to the value.
        await Expect(resetDataset).ToHaveAttributeAsync("type", "button");

        // Click the button.
        await resetDataset.ClickAsync();

        // wait for Chartjs
        await Task.Delay(Startup.ChartJsComputeDelay);

        var barThicknessReset = await GetBorderWidth(canvasId);

        Assert.That(barThicknessReset, Is.EqualTo(1));
    }

    [Test]
    public async Task ApplyDatasetChangesSmoothBatchesDatasetsLabelsAndOptions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/udpatechart");

        await Expect(Page).ToHaveTitleAsync(new Regex("UpdateDatset Chart"),
            new PageAssertionsToHaveTitleOptions() { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("canvas").GetAttributeAsync("id");
        Assert.That(Guid.TryParse(canvasId, out _), Is.True);

        await Page.WaitForFunctionAsync(
            @"(chartId) => typeof Chart !== 'undefined' && Chart.getChart(chartId) != undefined",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.EvaluateAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                chart.__applyChangesUpdateCount = 0;
                const originalUpdate = chart.update.bind(chart);
                chart.update = (...args) => {
                    chart.__applyChangesUpdateCount++;
                    return originalUpdate(...args);
                };
            }",
            canvasId);

        var applyDatasetChangesSmooth = Page.GetByText("ApplyDatasetChangesSmooth", new PageGetByTextOptions() { Exact = true });
        await Expect(applyDatasetChangesSmooth).ToHaveAttributeAsync("type", "button");
        await applyDatasetChangesSmooth.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.length === 2
                    && chart.data.datasets[0].id === 'upsert-added'
                    && chart.data.datasets[1].id === 'upsert-primary'
                    && chart.data.datasets[1].borderWidth === 5
                    && chart.options.responsive === false
                    && chart.__applyChangesUpdateCount === 1;
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var snapshot = await Page.EvaluateAsync<string>(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return [
                    chart.data.datasets.map(dataset => dataset.id).join(','),
                    chart.data.labels.join(','),
                    chart.data.datasets[1].label,
                    chart.data.datasets[1].borderWidth,
                    chart.data.datasets[1].barThickness,
                    chart.options.responsive,
                    chart.options.maintainAspectRatio,
                    chart.__applyChangesUpdateCount
                ].join('|');
            }",
            canvasId);

        Assert.That(snapshot, Is.EqualTo("upsert-added,upsert-primary|Apr,May,Jun,Jul|Dataset 1 Upserted|5|18|False|False|1").IgnoreCase);
    }

    [Test]
    public async Task SetDatasetsSmoothBatchesDerivedAddsUpdatesRemovesLabelsAndOptions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/udpatechart");

        await Expect(Page).ToHaveTitleAsync(new Regex("UpdateDatset Chart"),
            new PageAssertionsToHaveTitleOptions() { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("canvas").GetAttributeAsync("id");
        Assert.That(Guid.TryParse(canvasId, out _), Is.True);

        await Page.WaitForFunctionAsync(
            @"(chartId) => typeof Chart !== 'undefined' && Chart.getChart(chartId) != undefined",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.EvaluateAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                chart.__setSmoothUpdateCount = 0;
                chart.__setSmoothUpdateArgs = [];
                const originalUpdate = chart.update.bind(chart);
                chart.update = (...args) => {
                    chart.__setSmoothUpdateCount++;
                    chart.__setSmoothUpdateArgs.push(args);
                    return originalUpdate(...args);
                };
            }",
            canvasId);

        var setDatasetsSmooth = Page.GetByText("SetDatasetsSmooth", new PageGetByTextOptions() { Exact = true });
        await Expect(setDatasetsSmooth).ToHaveAttributeAsync("type", "button");
        await setDatasetsSmooth.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.length === 2
                    && chart.data.datasets[0].id === 'upsert-added'
                    && chart.data.datasets[1].id === 'upsert-primary'
                    && chart.data.datasets[1].borderWidth === 6
                    && chart.options.responsive === false
                    && chart.__setSmoothUpdateCount === 1
                    && chart.__setSmoothUpdateArgs[0][0] === 'none';
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var snapshot = await Page.EvaluateAsync<string>(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return [
                    chart.data.datasets.map(dataset => dataset.id).join(','),
                    chart.data.labels.join(','),
                    chart.data.datasets[1].label,
                    chart.data.datasets[1].borderWidth,
                    chart.data.datasets[1].barThickness,
                    chart.options.responsive,
                    chart.options.maintainAspectRatio,
                    chart.__setSmoothUpdateCount,
                    chart.__setSmoothUpdateArgs[0][0]
                ].join('|');
            }",
            canvasId);

        Assert.That(snapshot, Is.EqualTo("upsert-added,upsert-primary|Apr,May,Jun,Jul|Dataset 1 Set Smooth|6|19|False|False|1|none").IgnoreCase);
    }

    [Test]
    public async Task BubbleSetDatasetsSmoothUsesCustomAndNoneUpdateAnimations()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/bubblechart");

        await Expect(Page).ToHaveTitleAsync(new Regex("BubbleChart"),
            new PageAssertionsToHaveTitleOptions() { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("canvas").GetAttributeAsync("id");
        Assert.That(Guid.TryParse(canvasId, out _), Is.True);

        await Page.WaitForFunctionAsync(
            @"(chartId) => typeof Chart !== 'undefined' && Chart.getChart(chartId) != undefined",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.EvaluateAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                chart.__bubbleSmoothUpdateCount = 0;
                chart.__bubbleSmoothUpdateArgs = [];
                const originalUpdate = chart.update.bind(chart);
                chart.update = (...args) => {
                    chart.__bubbleSmoothUpdateCount++;
                    chart.__bubbleSmoothUpdateArgs.push(args);
                    return originalUpdate(...args);
                };
            }",
            canvasId);

        var addData = Page.GetByText("Add Data From Left", new PageGetByTextOptions() { Exact = true });
        await Expect(addData).ToHaveAttributeAsync("type", "button");
        await addData.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.length === 6
                    && chart.__bubbleSmoothUpdateCount === 1
                    && chart.__bubbleSmoothUpdateArgs[0][0] === 'addFromLeft';
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.every(point => point._new !== true) === true;
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var addDataNoAnimation = Page.GetByText("Add Data No Animation", new PageGetByTextOptions() { Exact = true });
        await Expect(addDataNoAnimation).ToHaveAttributeAsync("type", "button");
        await addDataNoAnimation.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.length === 7
                    && chart.__bubbleSmoothUpdateCount === 2
                    && chart.__bubbleSmoothUpdateArgs[1][0] === 'none';
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var snapshot = await Page.EvaluateAsync<string>(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return [
                    chart.data.datasets[0].id,
                    chart.data.datasets[0].data.length,
                    chart.data.datasets[0].data.filter(point => point._new === true).length,
                    chart.__bubbleSmoothUpdateCount,
                    chart.__bubbleSmoothUpdateArgs.map(args => args[0]).join(',')
                ].join('|');
            }",
            canvasId);

        Assert.That(snapshot, Is.EqualTo("bubble-primary|7|0|2|addFromLeft,none"));

        await Page.EvaluateAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                chart.options.animation.duration = 5000;
            }",
            canvasId);

        await addData.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.length === 8
                    && chart.__bubbleSmoothUpdateCount === 3
                    && chart.__bubbleSmoothUpdateArgs[2][0] === 'addFromLeft'
                    && chart.data.datasets[0].data.some(point => point._new === true);
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var removeData = Page.GetByText("Remove Data", new PageGetByTextOptions() { Exact = true });
        await Expect(removeData).ToHaveAttributeAsync("type", "button");
        await removeData.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.length === 7
                    && chart.data.datasets[0].data.every(point => point._new !== true);
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });
    }

    [Test]
    public async Task SetDatasetsSmoothRejectsUnknownCustomUpdateAnimationWithoutChangingChart()
    {
        var canvasId = await OpenUpdateChartAndTrackUpdates("__invalidAnimationUpdateCount");

        var errorMessage = await Page.EvaluateAsync<string>(
            @"async (chartId) => {
                const interop = await import('/_content/pax.BlazorChartJs/chartJsInterop.js');
                const chart = Chart.getChart(chartId);
                const { datasets, labels } = chart.data;
                const options = chart.config.options;
                const primary = datasets[0];
                const values = primary.data;
                try {
                    await interop.applyDatasetChangesSmooth(
                        chartId,
                        null,
                        ['upsert-added', 'upsert-primary'],
                        [{ id: 'upsert-added', data: [4] }],
                        [{ id: 'upsert-primary', data: [9] }],
                        ['upsert-remove'],
                        ['Apr'],
                        { responsive: false },
                        'missingTransition',
                        false);
                } catch (error) {
                    if (chart.data.datasets !== datasets || chart.data.labels !== labels
                        || chart.config.options !== options || datasets[0] !== primary
                        || primary.data !== values || primary.borderWidth !== 1) {
                        throw new Error('Rejected smooth update changed live chart state.');
                    }
                    return String(error?.message ?? error);
                }

                return '';
            }",
            canvasId);

        var updateCount = await Page.EvaluateAsync<int>(
            @"(chartId) => Chart.getChart(chartId).__invalidAnimationUpdateCount",
            canvasId);

        Assert.That(errorMessage, Does.Contain("missingTransition"));
        Assert.That(updateCount, Is.EqualTo(0));
    }

    [Test]
    public async Task UpdateDatasetDataSmoothUpdatesOneDatasetDataById()
    {
        var canvasId = await OpenUpdateChartAndTrackUpdates("__singleDataUpdateCount");

        var updateDatasetDataSmooth = Page.GetByText("UpdateDatasetDataSmooth", new PageGetByTextOptions() { Exact = true });
        await Expect(updateDatasetDataSmooth).ToHaveAttributeAsync("type", "button");
        await updateDatasetDataSmooth.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.join(',') === '10,11,12'
                    && chart.data.datasets[1].data.join(',') === '3,2,1'
                    && chart.__singleDataUpdateCount === 1;
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var snapshot = await Page.EvaluateAsync<string>(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return [
                    chart.data.datasets.map(dataset => dataset.id).join(','),
                    chart.data.datasets[0].data.join(','),
                    chart.data.datasets[1].data.join(','),
                    chart.__singleDataUpdateCount
                ].join('|');
            }",
            canvasId);

        Assert.That(snapshot, Is.EqualTo("upsert-primary,upsert-remove|10,11,12|3,2,1|1"));
    }

    [Test]
    public async Task UpdateDatasetsDataSmoothUpdatesMultipleDatasetDataById()
    {
        var canvasId = await OpenUpdateChartAndTrackUpdates("__multiDataUpdateCount");

        var updateDatasetsDataSmooth = Page.GetByText("UpdateDatasetsDataSmooth", new PageGetByTextOptions() { Exact = true });
        await Expect(updateDatasetsDataSmooth).ToHaveAttributeAsync("type", "button");
        await updateDatasetsDataSmooth.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.join(',') === '10,11,12'
                    && chart.data.datasets[1].data.join(',') === '13,14,15'
                    && chart.__multiDataUpdateCount === 1;
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var snapshot = await Page.EvaluateAsync<string>(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return [
                    chart.data.datasets.map(dataset => dataset.id).join(','),
                    chart.data.datasets[0].data.join(','),
                    chart.data.datasets[1].data.join(','),
                    chart.__multiDataUpdateCount
                ].join('|');
            }",
            canvasId);

        Assert.That(snapshot, Is.EqualTo("upsert-primary,upsert-remove|10,11,12|13,14,15|1"));
    }

    [Test]
    public async Task SetDatasetBinaryDataUpdatesFloat64XYByDatasetId()
    {
        var canvasId = await OpenUpdateChartAndTrackUpdates("__binaryXYUpdateCount");

        var setBinaryFloat64XY = Page.GetByText("SetBinaryFloat64XY", new PageGetByTextOptions() { Exact = true });
        await Expect(setBinaryFloat64XY).ToHaveAttributeAsync("type", "button");
        await setBinaryFloat64XY.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                const data = chart?.data?.datasets?.[0]?.data;
                return data?.length === 3
                    && data[0].x === 1
                    && data[0].y === 20
                    && data[2].x === 3
                    && data[2].y === 22
                    && chart.__binaryXYUpdateCount === 1;
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var snapshot = await Page.EvaluateAsync<string>(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                const data = chart.data.datasets[0].data;
                return [
                    data.map(point => `${point.x}:${point.y}`).join(','),
                    chart.data.datasets[1].data.join(','),
                    chart.__binaryXYUpdateCount
                ].join('|');
            }",
            canvasId);

        Assert.That(snapshot, Is.EqualTo("1:20,2:21,3:22|3,2,1|1"));
    }

    [Test]
    public async Task SetDatasetBinaryDataUpdatesFloat32YAsScalarData()
    {
        var canvasId = await OpenUpdateChartAndTrackUpdates("__binaryYUpdateCount");

        var setBinaryFloat32Y = Page.GetByText("SetBinaryFloat32Y", new PageGetByTextOptions() { Exact = true });
        await Expect(setBinaryFloat32Y).ToHaveAttributeAsync("type", "button");
        await setBinaryFloat32Y.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.join(',') === '30,31,32'
                    && chart.data.datasets[1].data.join(',') === '3,2,1'
                    && chart.__binaryYUpdateCount === 1;
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var snapshot = await Page.EvaluateAsync<string>(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return [
                    chart.data.datasets[0].data.join(','),
                    chart.data.datasets[1].data.join(','),
                    chart.__binaryYUpdateCount
                ].join('|');
            }",
            canvasId);

        Assert.That(snapshot, Is.EqualTo("30,31,32|3,2,1|1"));
    }

    [Test]
    public async Task SetDatasetBinaryDataUpdatesInt32YAsSignedScalarData()
    {
        var canvasId = await OpenUpdateChartAndTrackUpdates("__binaryIntYUpdateCount");

        var setBinaryInt32Y = Page.GetByText("SetBinaryInt32Y", new PageGetByTextOptions() { Exact = true });
        await Expect(setBinaryInt32Y).ToHaveAttributeAsync("type", "button");
        await setBinaryInt32Y.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.join(',') === '-30,31,-32'
                    && chart.data.datasets[1].data.join(',') === '3,2,1'
                    && chart.__binaryIntYUpdateCount === 1;
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var snapshot = await Page.EvaluateAsync<string>(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return [
                    chart.data.datasets[0].data.join(','),
                    chart.data.datasets[1].data.join(','),
                    chart.__binaryIntYUpdateCount
                ].join('|');
            }",
            canvasId);

        Assert.That(snapshot, Is.EqualTo("-30,31,-32|3,2,1|1"));
    }

    [Test]
    public async Task InvalidSecondBinaryPayloadLeavesBothLiveDatasetsUnchanged()
    {
        var canvasId = await OpenUpdateChartAndTrackUpdates("__binaryFailureUpdateCount");

        var errorMessage = await Page.EvaluateAsync<string>(
            @"async (chartId) => {
                const interop = await import('/_content/pax.BlazorChartJs/chartJsInterop.js');
                const chart = Chart.getChart(chartId);
                const [first, second] = chart.data.datasets;
                const firstData = first.data;
                const secondData = second.data;
                try {
                    interop.setDatasetsBinaryData(chartId, [
                        { datasetId: first.id, format: 'Int32Y', count: 1 },
                        { datasetId: second.id, format: 'Int32Y', count: 1 }
                    ], 'none', new Uint8Array([9, 0, 0, 0]), new Uint8Array(3));
                } catch (error) {
                    if (first.data !== firstData || second.data !== secondData || chart.__binaryFailureUpdateCount !== 0) {
                        throw new Error('Rejected binary batch changed live chart state.');
                    }
                    return String(error?.message ?? error);
                }

                return '';
            }",
            canvasId);

        Assert.That(errorMessage, Does.Contain("'upsert-remove' is too small"));
    }

    [Test]
    public async Task SetDatasetsBinaryDataBatchesMultipleDatasetsWithOneChartUpdate()
    {
        var canvasId = await OpenUpdateChartAndTrackUpdates("__binaryBatchUpdateCount");

        var setBinaryBatch = Page.GetByText("SetBinaryBatch", new PageGetByTextOptions() { Exact = true });
        await Expect(setBinaryBatch).ToHaveAttributeAsync("type", "button");
        await setBinaryBatch.ClickAsync();

        await Page.WaitForFunctionAsync(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return chart?.data?.datasets?.[0]?.data?.join(',') === '40,41,42'
                    && chart.data.datasets[1].data.join(',') === '50,51,52'
                    && chart.__binaryBatchUpdateCount === 1;
            }",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var snapshot = await Page.EvaluateAsync<string>(
            @"(chartId) => {
                const chart = Chart.getChart(chartId);
                return [
                    chart.data.datasets[0].data.join(','),
                    chart.data.datasets[1].data.join(','),
                    chart.__binaryBatchUpdateCount
                ].join('|');
            }",
            canvasId);

        Assert.That(snapshot, Is.EqualTo("40,41,42|50,51,52|1"));
    }

    private async Task<double?> GetBorderWidth(string? canvasId, int dataset = 0)
    {
        return await Page.EvaluateAsync<double?>(@"() => {
                const chart = Chart.getChart(""" + canvasId + @""");
                const dataset = chart.data.datasets[" + dataset + @"];
                if (dataset.borderWidth === undefined) {
                    return null;
                } else {
                    return dataset.borderWidth;
                }
            }");
    }

    private async Task<object?> GetBarThickness(string? canvasId, int dataset = 0)
    {
        return await Page.EvaluateAsync<object?>(@"() => {
                const chart = Chart.getChart(""" + canvasId + @""");
                const dataset = chart.data.datasets[" + dataset + @"];
                if (dataset.barThickness === undefined) {
                    return null;
                } else {
                    return dataset.barThickness;
                }
            }");
    }

    private async Task<string> OpenUpdateChartAndTrackUpdates(string updateCountPropertyName)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/udpatechart");

        await Expect(Page).ToHaveTitleAsync(new Regex("UpdateDatset Chart"),
            new PageAssertionsToHaveTitleOptions() { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("canvas").GetAttributeAsync("id");
        Assert.That(Guid.TryParse(canvasId, out _), Is.True);

        await Page.WaitForFunctionAsync(
            @"(chartId) => typeof Chart !== 'undefined' && Chart.getChart(chartId) != undefined",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.EvaluateAsync(
            @"([chartId, updateCountPropertyName]) => {
                const chart = Chart.getChart(chartId);
                chart[updateCountPropertyName] = 0;
                const originalUpdate = chart.update.bind(chart);
                chart.update = (...args) => {
                    chart[updateCountPropertyName]++;
                    return originalUpdate(...args);
                };
            }",
            new[] { canvasId!, updateCountPropertyName });

        return canvasId!;
    }
}
