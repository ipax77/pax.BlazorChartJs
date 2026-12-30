using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;

namespace PlaywrightTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("FullSamples")]
public class ChartJsSamplesTests : PageTest
{
    [TestCase("bar", "vertical")]
    [TestCase("line", "line")]
    [TestCase("area", "line-boundaries")]
    [TestCase("other", "bubble")]
    [TestCase("scales", "linear-min-max")]
    [TestCase("scale-options", "center")]
    [TestCase("legend", "events")]
    [TestCase("title", "alignment")]
    [TestCase("subtitle", "basic")]
    [TestCase("tooltip", "content")]
    [TestCase("scriptable", "bar")]
    [TestCase("animations", "delay")]
    [TestCase("plugins", "chart-area-border")]
    [TestCase("advanced", "data-decimation")]
    public async Task SectionRouteOpensDefaultSample(string section, string sampleId)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/{section}");
        var sample = Page.Locator($"[data-chartjs-sample='{sampleId}']");
        var id = await sample.Locator("canvas").GetAttributeAsync("id");
        await WaitForChart(id);
        await Expect(sample.Locator("[data-code-tab]").First).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(sample.Locator("code.language-csharp")).ToHaveTextAsync(new Regex(@"\S"));
        await Expect(sample.Locator("[aria-label='JavaScript code'] code")).ToHaveTextAsync(new Regex(@"\S"));
    }

    [TestCase("border-radius", "Bar Chart Border Radius")]
    [TestCase("floating", "Floating Bars")]
    [TestCase("horizontal", "Horizontal Bar Chart")]
    [TestCase("stacked", "Stacked Bar Chart")]
    [TestCase("stacked-groups", "Stacked Bar Chart with Groups")]
    [TestCase("vertical", "Vertical Bar Chart")]
    public async Task BarSamplePageRenders(string sampleId, string title)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/bar/{sampleId}");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = title, Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}']")).ToHaveCountAsync(1);
        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas")).ToHaveCountAsync(1);
    }

    [TestCase("interpolation", "Interpolation Modes")]
    [TestCase("line", "Line Chart")]
    [TestCase("multi-axis", "Multi Axis Line Chart")]
    [TestCase("point-styling", "Point Styling")]
    [TestCase("segments", "Line Segment Styling")]
    [TestCase("stepped", "Stepped Line Charts")]
    [TestCase("styling", "Line Styling")]
    public async Task LineSamplePageRenders(string sampleId, string title)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/line/{sampleId}");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = title, Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}']")).ToHaveCountAsync(1);
        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas")).ToHaveCountAsync(1);
    }

    [TestCase("line-boundaries", "Line Chart Boundaries")]
    [TestCase("line-datasets", "Line Chart Datasets")]
    [TestCase("line-drawtime", "Line Chart drawTime")]
    [TestCase("line-stacked", "Line Chart Stacked")]
    [TestCase("radar-stacked", "Radar Chart Stacked")]
    public async Task AreaSamplePageRenders(string sampleId, string title)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/area/{sampleId}");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = title, Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}']")).ToHaveCountAsync(1);
        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas")).ToHaveCountAsync(1);
    }

    [TestCase("linear-min-max", "Linear Scale - Min-Max")]
    [TestCase("linear-min-max-suggested", "Linear Scale - Suggested Min-Max")]
    [TestCase("linear-step-size", "Linear Scale - Step Size")]
    [TestCase("log", "Log Scale")]
    [TestCase("stacked", "Stacked Linear / Category")]
    [TestCase("time-line", "Time Scale")]
    [TestCase("time-max-span", "Time Scale - Max Span")]
    [TestCase("time-combo", "Time Scale - Combo Chart")]
    public async Task ScalesSamplePageRenders(string sampleId, string title)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/scales/{sampleId}");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = title, Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}']")).ToHaveCountAsync(1);
        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas")).ToHaveCountAsync(1);
    }

    [TestCase("chart-area-border", "Chart Area Border")]
    [TestCase("doughnut-empty-state", "Doughnut Empty State")]
    [TestCase("quadrants", "Quadrants")]
    public async Task PluginSamplePageRenders(string sampleId, string title)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/plugins/{sampleId}");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = title, Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}']")).ToHaveCountAsync(1);
        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas")).ToHaveCountAsync(1);
    }

    [Test]
    public async Task PluginNavLinksSwitchSamples()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/plugins/chart-area-border");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Chart Area Border", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Doughnut Empty State", Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Doughnut Empty State", Exact = true }))
            .ToBeVisibleAsync();
        await Expect(Page.Locator("[data-chartjs-sample='doughnut-empty-state'] canvas")).ToHaveCountAsync(1);
        await Expect(Page.Locator("[data-chartjs-sample='chart-area-border']")).ToHaveCountAsync(0);

        await Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Quadrants", Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Quadrants", Exact = true }))
            .ToBeVisibleAsync();
        await Expect(Page.Locator("[data-chartjs-sample='quadrants'] canvas")).ToHaveCountAsync(1);
        await Expect(Page.Locator("[data-chartjs-sample='doughnut-empty-state']")).ToHaveCountAsync(0);

        await Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Doughnut Empty State", Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Doughnut Empty State", Exact = true }))
            .ToBeVisibleAsync();

        var doughnutCanvasId = await Page.Locator("[data-chartjs-sample='doughnut-empty-state'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetFirstDatasetDataCount(doughnutCanvasId), Is.Zero);
        Assert.That(await GetChartOptionJson(doughnutCanvasId, "chart.config.type"), Is.EqualTo("\"doughnut\""));
    }

    [TestCase("linear-min-max")]
    [TestCase("linear-min-max-suggested")]
    [TestCase("linear-step-size")]
    [TestCase("log")]
    [TestCase("stacked")]
    [TestCase("time-line")]
    [TestCase("time-max-span")]
    [TestCase("time-combo")]
    public async Task ScalesSamplesShowScaleOptionsInConfigCode(string sampleId)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/scales/{sampleId}");

        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas"))
            .ToHaveCountAsync(1, new LocatorAssertionsToHaveCountOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Scales = new ChartJsOptionsScales");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("scales:");
    }

    [Test]
    public async Task AreaNavLinksSwitchSamplesAndFollowOtherCharts()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/area/line-boundaries");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Chart Boundaries", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Line Datasets", Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Chart Datasets", Exact = true }))
            .ToBeVisibleAsync();
        await Expect(Page.Locator("[data-chartjs-sample='line-datasets'] canvas")).ToHaveCountAsync(1);

        await Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Radar Stacked", Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Radar Chart Stacked", Exact = true }))
            .ToBeVisibleAsync();
        await Expect(Page.Locator("[data-chartjs-sample='radar-stacked'] canvas")).ToHaveCountAsync(1);
    }

    [Test]
    public async Task ScalesLinearStepSizeDatasetActionsMatchChartJsSample()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scales/linear-step-size");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Linear Scale - Step Size", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='linear-step-size'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var initialDatasets = await GetDatasetCount(canvasId);
        var initialDataCount = await GetFirstDatasetDataCount(canvasId);
        var before = await GetFirstDatasetDataJson(canvasId);

        await Page.Locator("[data-sample-action='linear-step-size-randomize']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataJson(canvasId), Is.Not.EqualTo(before));

        await Page.Locator("[data-sample-action='linear-step-size-add-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets + 1));

        await Page.Locator("[data-sample-action='linear-step-size-add-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount + 1));
        Assert.That(await GetLastLabel(canvasId), Is.EqualTo("August"));

        await Page.Locator("[data-sample-action='linear-step-size-remove-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets));

        await Page.Locator("[data-sample-action='linear-step-size-remove-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount));
    }

    [Test]
    public async Task ScalesLogSampleRandomizeChangesData()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scales/log");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Log Scale", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='log'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var before = await GetFirstDatasetDataJson(canvasId);

        await Page.Locator("[data-sample-action='log-randomize']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);

        Assert.That(await GetFirstDatasetDataJson(canvasId), Is.Not.EqualTo(before));
    }

    [Test]
    public async Task ScalesSamplesSerializeExpectedScaleOptions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scales/log");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Log Scale", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var logCanvasId = await Page.Locator("[data-chartjs-sample='log'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetScaleType(logCanvasId, "y"), Is.EqualTo("logarithmic"));

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scales/stacked");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Stacked Linear / Category", Exact = true }))
            .ToBeVisibleAsync();

        var stackedCanvasId = await Page.Locator("[data-chartjs-sample='stacked'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        var stackedScale = await Page.EvaluateAsync<string>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return JSON.stringify({
                    type: chart.options.scales.y2.type,
                    labels: chart.options.scales.y2.labels
                });
            }", stackedCanvasId);

        Assert.That(stackedScale, Is.EqualTo("{\"type\":\"category\",\"labels\":[\"ON\",\"OFF\"]}"));
    }

    [TestCase("time-line")]
    [TestCase("time-max-span")]
    [TestCase("time-combo")]
    public async Task ScalesTimeSamplesUseTimeScale(string sampleId)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/scales/{sampleId}");

        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas"))
            .ToHaveCountAsync(1, new LocatorAssertionsToHaveCountOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        Assert.That(await GetScaleType(canvasId, "x"), Is.EqualTo("time"));
    }

    [Test]
    public async Task ScalesTimeComboUsesOfficialXScaleSettings()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scales/time-combo");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Time Scale - Combo Chart", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='time-combo'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var scaleInfo = await Page.EvaluateAsync<string>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                const x = chart.config.options.scales.x;
                return JSON.stringify({
                    type: x.type,
                    display: x.display,
                    offset: x.offset,
                    tickSource: x.ticks.source,
                    timeUnit: x.time.unit
                });
            }", canvasId);

        Assert.That(scaleInfo, Is.EqualTo("{\"type\":\"time\",\"display\":true,\"offset\":true,\"tickSource\":\"data\",\"timeUnit\":\"day\"}"));
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("display: true");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("source: 'data'");
    }

    [Test]
    public async Task ScalesTimeMaxSpanRevivesMajorTickFontCallback()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scales/time-max-span");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Time Scale - Max Span", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='time-max-span'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var callbackInfo = await Page.EvaluateAsync<string>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return `${chart.config.options.spanGaps}:${typeof chart.config.options.scales.x.ticks.font}`;
            }", canvasId);

        Assert.That(callbackInfo, Is.EqualTo("172800000:function"));
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("timeMaxSpanMajorTickFont");
    }

    [TestCase("bubble", "Bubble")]
    [TestCase("combo-bar-line", "Combo bar/line")]
    [TestCase("doughnut", "Doughnut")]
    [TestCase("multi-series-pie", "Multi Series Pie")]
    [TestCase("pie", "Pie")]
    [TestCase("polar-area", "Polar area")]
    [TestCase("polar-area-center-labels", "Polar area centered point labels")]
    [TestCase("radar", "Radar")]
    [TestCase("radar-skip-points", "Radar skip points")]
    [TestCase("scatter", "Scatter")]
    [TestCase("scatter-multi-axis", "Scatter - Multi axis")]
    [TestCase("stacked-bar-line", "Stacked bar/line")]
    public async Task OtherSamplePageRenders(string sampleId, string title)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/other/{sampleId}");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = title, Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}']")).ToHaveCountAsync(1);
        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas")).ToHaveCountAsync(1);
    }

    [Test]
    public async Task BarSamplesRenderAndRandomize()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/bar/vertical");

        await Expect(Page).ToHaveTitleAsync(new Regex("Chart.js Bar Charts"),
            new PageAssertionsToHaveTitleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Vertical Bar Chart", Exact = true }))
            .ToBeVisibleAsync();
        await Expect(Page.Locator("[data-chartjs-sample]")).ToHaveCountAsync(1);
        await Expect(Page.Locator("[data-chartjs-sample] canvas")).ToHaveCountAsync(1);
        await Expect(Page.Locator("[data-code-tab='config']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("var config");
        await Expect(Page.Locator("code.language-javascript")).ToContainTextAsync("const config");
        await Expect(Page.Locator("code.language-csharp .token.keyword").Nth(0)).ToBeVisibleAsync();
        await Expect(Page.Locator("code.language-javascript .token.keyword").Nth(0)).ToBeVisibleAsync();

        var verticalCanvas = Page.Locator("[data-chartjs-sample='vertical'] canvas");
        var canvasId = await verticalCanvas.GetAttributeAsync("id");
        Assert.That(Guid.TryParse(canvasId, out _), Is.True);

        await Task.Delay(Startup.ChartJsLoadDelay);

        var before = await GetFirstDatasetDataJson(canvasId);
        await Page.Locator("[data-sample-action='vertical-randomize']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        var after = await GetFirstDatasetDataJson(canvasId);

        Assert.That(after, Is.Not.EqualTo(before));
    }

    [Test]
    public async Task BarSampleCodeTabsShowCSharpAndJavaScriptTogether()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/bar/vertical");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Vertical Bar Chart", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='setup']")).ToHaveAttributeAsync("aria-selected", "true");
        var cs = Page.Locator("code.language-csharp");
        var js = Page.Locator("code.language-javascript");
        var id = await Page.Locator("canvas").GetAttributeAsync("id");
        await Expect(cs).ToContainTextAsync("new BarDataset");
        await Expect(js).ToContainTextAsync("labels:");
        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(cs).ToContainTextAsync("config.SetData(changes)");
        await Expect(js).ToContainTextAsync("chart.update()");
        await Page.Locator("[data-sample-action='vertical-add-dataset']").ClickAsync();
        await Expect(cs).ToContainTextAsync("config.AddDataset(new BarDataset");
        await Expect(js).ToContainTextAsync("chart.data.datasets.push(");
        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Page.Locator("[data-sample-action='vertical-randomize']").ClickAsync();
        var values = await GetChartOptionJson(id, "chart.data.datasets[2].data");
        await Expect(cs).ToContainTextAsync(values.Replace(",", ", "));
        await Expect(js).ToContainTextAsync(values.Replace(",", ", "));
        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(cs).ToContainTextAsync("config.SetData(changes)");
        await Expect(js).ToContainTextAsync("chart.data.datasets.forEach");
        await Expect(cs.Locator(".token.keyword").First).ToBeVisibleAsync();
        await Expect(js.Locator(".token.keyword").First).ToBeVisibleAsync();
        await Page.Locator("[data-sample-action='vertical-remove-dataset']").ClickAsync();
        await Expect(cs).ToContainTextAsync("config.RemoveDataset");
        await Expect(js).ToContainTextAsync("datasets.pop()");

        await Page.Locator("[data-code-tab='config']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='config']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("var config");
        await Expect(Page.Locator("code.language-javascript")).ToContainTextAsync("const config");
    }

    [Test]
    public async Task HorizontalBarSampleDatasetActionsMatchChartJsSample()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/bar/horizontal");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Horizontal Bar Chart", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvas = Page.Locator("[data-chartjs-sample='horizontal'] canvas");
        var canvasId = await canvas.GetAttributeAsync("id");
        Assert.That(Guid.TryParse(canvasId, out _), Is.True);

        await Task.Delay(Startup.ChartJsLoadDelay);

        var initialDatasets = await GetDatasetCount(canvasId);
        var initialDataCount = await GetFirstDatasetDataCount(canvasId);

        await Page.Locator("[data-sample-action='horizontal-add-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets + 1));

        await Page.Locator("[data-sample-action='horizontal-add-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount + 1));

        await Page.Locator("[data-sample-action='horizontal-remove-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets));

        await Page.Locator("[data-sample-action='horizontal-remove-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount));
    }

    [Test]
    public async Task LineSampleDatasetActionsMatchChartJsSample()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/line/line");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Chart", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page).ToHaveTitleAsync(new Regex("Chart.js Line Charts"));

        var canvas = Page.Locator("[data-chartjs-sample='line'] canvas");
        var canvasId = await canvas.GetAttributeAsync("id");
        Assert.That(Guid.TryParse(canvasId, out _), Is.True);

        await Task.Delay(Startup.ChartJsLoadDelay);

        var initialDatasets = await GetDatasetCount(canvasId);
        var initialDataCount = await GetFirstDatasetDataCount(canvasId);
        var before = await GetFirstDatasetDataJson(canvasId);

        await Page.Locator("[data-sample-action='line-randomize']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataJson(canvasId), Is.Not.EqualTo(before));

        await Page.Locator("[data-sample-action='line-add-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets + 1));

        await Page.Locator("[data-sample-action='line-add-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount + 1));
        Assert.That(await GetLastLabel(canvasId), Is.EqualTo("August"));

        await Page.Locator("[data-sample-action='line-remove-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets));

        await Page.Locator("[data-sample-action='line-remove-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount));
    }

    [Test]
    public async Task LinePointStylingSampleIncludesAllPointStyleActions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/line/point-styling");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Point Styling", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[data-chartjs-sample='point-styling'] [data-sample-action]")).ToHaveCountAsync(11);

        var canvasId = await Page.Locator("[data-chartjs-sample='point-styling'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.Locator("[data-sample-action='point-styling-point-style-false']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);

        Assert.That(await GetFirstDatasetPropertyJson(canvasId, "pointStyle"), Is.EqualTo("false"));
    }

    [Test]
    public async Task LineCallbackSamplesExposeCallbackImplementationPanel()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/line/segments");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Segment Styling", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[data-code-tab='callbacks']")).ToHaveCountAsync(0);
        var mainJavaScriptCode = Page.Locator("[aria-label='JavaScript code'] code.language-javascript");
        await Expect(mainJavaScriptCode).ToContainTextAsync("const config");

        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='setup']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(mainJavaScriptCode).ToContainTextAsync("borderDash: lineSegmentBorderDash");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("ChartJsCallbacksModuleLocation");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("Object.assign(Object.create(null)");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("lineSegmentBorderColor");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("lineSegmentBorderDash");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("Object.freeze(callbacks)");
    }

    [Test]
    public async Task LineSteppedSampleIncludesAllStepActions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/line/stepped");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Stepped Line Charts", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[data-chartjs-sample='stepped'] [data-sample-action]")).ToHaveCountAsync(5);

        var canvasId = await Page.Locator("[data-chartjs-sample='stepped'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.Locator("[data-sample-action='stepped-step-middle']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);

        Assert.That(await GetFirstDatasetPropertyJson(canvasId, "stepped"), Is.EqualTo("\"middle\""));
    }

    [Test]
    public async Task LineSegmentSampleRevivesSegmentCallbacks()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/line/segments");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Segment Styling", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='segments'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var callbackTypes = await Page.EvaluateAsync<string>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return `${typeof chart.data.datasets[0].segment.borderColor}:${typeof chart.data.datasets[0].segment.borderDash}`;
            }", canvasId);

        Assert.That(callbackTypes, Is.EqualTo("function:function"));
    }

    [Test]
    public async Task AreaBoundarySampleUpdatesFillAndData()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/area/line-boundaries");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Chart Boundaries", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='line-boundaries'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var before = await GetFirstDatasetDataJson(canvasId);

        await Page.Locator("[data-sample-action='line-boundaries-fill-origin']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetPropertyJson(canvasId, "fill"), Is.EqualTo("\"origin\""));

        await Page.Locator("[data-sample-action='line-boundaries-randomize']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataJson(canvasId), Is.Not.EqualTo(before));

        await Page.Locator("[data-sample-action='line-boundaries-smooth']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetPropertyJson(canvasId, "tension"), Is.EqualTo("0.4"));
    }

    [Test]
    public async Task AreaFillerOptionActionsUpdateChartOptions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/area/line-datasets");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Chart Datasets", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var lineDatasetsCanvasId = await Page.Locator("[data-chartjs-sample='line-datasets'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.Locator("[data-sample-action='line-datasets-propagate']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFillerPropertyJson(lineDatasetsCanvasId, "propagate"), Is.EqualTo("true"));

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/area/line-drawtime");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Chart drawTime", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var drawTimeCanvasId = await Page.Locator("[data-chartjs-sample='line-drawtime'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.Locator("[data-sample-action='line-drawtime-drawtime-before-draw']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFillerPropertyJson(drawTimeCanvasId, "drawTime"), Is.EqualTo("\"beforeDraw\""));
    }

    [Test]
    public async Task AreaStackedSampleDatasetActionsMatchChartJsSample()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/area/line-stacked");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Chart Stacked", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='line-stacked'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var initialDatasets = await GetDatasetCount(canvasId);
        var initialDataCount = await GetFirstDatasetDataCount(canvasId);

        await Page.Locator("[data-sample-action='line-stacked-stacked-single']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetYAxisStackedJson(canvasId), Is.EqualTo("\"single\""));

        await Page.Locator("[data-sample-action='line-stacked-add-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets + 1));

        await Page.Locator("[data-sample-action='line-stacked-add-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount + 1));
        Assert.That(await GetLastLabel(canvasId), Is.EqualTo("August"));

        await Page.Locator("[data-sample-action='line-stacked-remove-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets));

        await Page.Locator("[data-sample-action='line-stacked-remove-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount));
    }

    [Test]
    public async Task AreaSampleCodeTabsShowCSharpAndJavaScriptTogether()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/area/line-drawtime");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Chart drawTime", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[data-code-tab='config']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("Filler = new FillerOptions");
        var mainJavaScriptCode = Page.Locator("[aria-label='JavaScript code'] code.language-javascript");
        await Expect(mainJavaScriptCode).ToContainTextAsync("propagate: false");

        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='setup']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("PointBackgroundColor");
        await Expect(mainJavaScriptCode).ToContainTextAsync("Dataset 1");

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='update']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("Filler!.DrawTime =");
        await Expect(mainJavaScriptCode).ToContainTextAsync("drawTime = 'beforeDatasetDraw'");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("areaDrawTimeTitle");
    }

    [Test]
    public async Task OtherBubbleSampleDatasetActionsMatchChartJsSample()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/other/bubble");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bubble", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='bubble'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var initialDatasets = await GetDatasetCount(canvasId);
        var initialDataCount = await GetFirstDatasetDataCount(canvasId);
        var before = await GetFirstDatasetDataJson(canvasId);

        await Page.Locator("[data-sample-action='bubble-randomize']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataJson(canvasId), Is.Not.EqualTo(before));

        await Page.Locator("[data-sample-action='bubble-add-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets + 1));

        await Page.Locator("[data-sample-action='bubble-add-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount + 1));

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("config.AddData(null, null, changes)");
        await Expect(Page.Locator("code.language-javascript")).ToContainTextAsync("d.data.push(values[i])");
        await Expect(Page.Locator("code.language-javascript")).Not.ToContainTextAsync("labels.push");

        await Page.Locator("[data-sample-action='bubble-remove-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasets));

        await Page.Locator("[data-sample-action='bubble-remove-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount));
    }

    [Test]
    public async Task OtherRadarSampleAddDataWorksWithInitialArrayLabels()
    {
        List<string> pageErrors = [];
        Page.PageError += (_, error) => pageErrors.Add(error);

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/other/radar");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Radar", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='radar'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var initialDataCount = await GetFirstDatasetDataCount(canvasId);

        await Page.Locator("[data-sample-action='radar-add-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);

        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount + 1));
        Assert.That(pageErrors, Is.Empty);
    }

    [Test]
    public async Task OtherScatterMultiAxisPlacesSecondYAxisOnRight()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/other/scatter-multi-axis");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Scatter - Multi axis", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='scatter-multi-axis'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var scalePositions = await Page.EvaluateAsync<string>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return `${chart.options.scales.y.position}:${chart.options.scales.y2.position}`;
            }", canvasId);

        Assert.That(scalePositions, Is.EqualTo("left:right"));
    }

    [Test]
    public async Task OtherSampleCodeTabsShowCSharpAndJavaScriptTogether()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/other/combo-bar-line");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Combo bar/line", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[data-code-tab='config']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("var config");
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("Type = ChartType.bar");
        await Expect(Page.Locator("code.language-javascript")).ToContainTextAsync("const config");
        await Expect(Page.Locator("code.language-javascript")).ToContainTextAsync("type: 'bar'");

        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='setup']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("new LineDataset");
        await Expect(Page.Locator("code.language-javascript")).ToContainTextAsync("type: 'line'");

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='update']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("config.SetData(changes)");
        await Expect(Page.Locator("code.language-javascript")).ToContainTextAsync("chart.data.datasets.forEach");
    }

    [Test]
    public async Task OtherDoughnutSampleIncludesHideAndShowActions()
    {
        List<string> pageErrors = [];
        Page.PageError += (_, error) => pageErrors.Add(error);

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/other/doughnut");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Doughnut", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[data-chartjs-sample='doughnut'] [data-sample-action]")).ToHaveCountAsync(9);

        var canvasId = await Page.Locator("[data-chartjs-sample='doughnut'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.Locator("[data-sample-action='doughnut-hide-dataset-0']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await IsDatasetVisible(canvasId, 0), Is.False);

        await Page.Locator("[data-sample-action='doughnut-show-dataset-0']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await IsDatasetVisible(canvasId, 0), Is.True);

        await Page.Locator("[data-sample-action='doughnut-add-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);

        await Page.Locator("[data-sample-action='doughnut-hide-dataset-0']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);

        await Page.Locator("[data-sample-action='doughnut-remove-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);

        await Page.Locator("[data-sample-action='doughnut-hide-dataset-0']").ClickAsync();
        await Page.Locator("[data-sample-action='doughnut-show-dataset-0']").ClickAsync();
        await Page.Locator("[data-sample-action='doughnut-remove-data']").ClickAsync();
        await Page.Locator("[data-sample-action='doughnut-remove-data']").ClickAsync();
        await Page.Locator("[data-sample-action='doughnut-remove-data']").ClickAsync();
        await Page.Locator("[data-sample-action='doughnut-remove-data']").ClickAsync();
        await Page.Locator("[data-sample-action='doughnut-hide-data-0-1']").ClickAsync();
        await Page.Locator("[data-sample-action='doughnut-show-data-0-1']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);

        Assert.That(pageErrors, Is.Empty);
    }

    [Test]
    public async Task OtherPolarCenteredLabelsSerializesPointLabelOptions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/other/polar-area-center-labels");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Polar area centered point labels", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='polar-area-center-labels'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var pointLabels = await Page.EvaluateAsync<string>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return JSON.stringify({
                    display: chart.options.scales.r.pointLabels.display,
                    centerPointLabels: chart.options.scales.r.pointLabels.centerPointLabels,
                    fontSize: chart.options.scales.r.pointLabels.font.size
                });
            }", canvasId);

        Assert.That(pointLabels, Is.EqualTo("{\"display\":true,\"centerPointLabels\":true,\"fontSize\":18}"));
    }

    [Test]
    public async Task OtherMultiSeriesPieRevivesLegendAndTooltipCallbacks()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/other/multi-series-pie");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Multi Series Pie", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='multi-series-pie'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        var callbackTypes = await Page.EvaluateAsync<string>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return [
                    typeof chart.options.plugins.legend.labels.generateLabels,
                    typeof chart.options.plugins.legend.onClick,
                    typeof chart.options.plugins.tooltip.callbacks.title
                ].join(':');
            }", canvasId);

        Assert.That(callbackTypes, Is.EqualTo("function:function:function"));

        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("multiSeriesPieGenerateLabels");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("multiSeriesPieLegendClick");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("multiSeriesPieTooltipTitle");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("export const chartJsCallbacks");
    }

    [TestCase("scale-options", "center", "Center Positioning")]
    [TestCase("scale-options", "grid", "Grid Configuration")]
    [TestCase("scale-options", "ticks", "Tick Configuration")]
    [TestCase("scale-options", "titles", "Title Configuration")]
    [TestCase("legend", "events", "Events")]
    [TestCase("legend", "html", "HTML Legend")]
    [TestCase("legend", "point-style", "Point Style")]
    [TestCase("legend", "position", "Position")]
    [TestCase("legend", "title", "Alignment and Title Position")]
    [TestCase("title", "alignment", "Alignment")]
    [TestCase("subtitle", "basic", "Basic")]
    [TestCase("tooltip", "content", "Custom Tooltip Content")]
    [TestCase("tooltip", "html", "External HTML Tooltip")]
    [TestCase("tooltip", "interactions", "Interaction Modes")]
    [TestCase("tooltip", "point-style", "Point Style")]
    [TestCase("tooltip", "position", "Position")]
    [TestCase("scriptable", "bar", "Bar Chart")]
    [TestCase("scriptable", "bubble", "Bubble Chart")]
    [TestCase("scriptable", "line", "Line Chart")]
    [TestCase("scriptable", "pie", "Pie Chart")]
    [TestCase("scriptable", "polar", "Polar Area Chart")]
    [TestCase("scriptable", "radar", "Radar Chart")]
    [TestCase("animations", "delay", "Delay")]
    [TestCase("animations", "drop", "Drop")]
    [TestCase("animations", "loop", "Loop")]
    [TestCase("animations", "progressive-line", "Progressive Line")]
    [TestCase("animations", "progressive-line-easing", "Progressive Line With Easing")]
    public async Task GallerySamplePageRenders(string category, string sampleId, string title)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + $"/chartjs-samples/{category}/{sampleId}");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = title, Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}']")).ToHaveCountAsync(1);
        await Expect(Page.Locator($"[data-chartjs-sample='{sampleId}'] canvas")).ToHaveCountAsync(1);
    }

    [Test]
    public async Task GallerySamplesExposeOfficialExtraCodeTabs()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/animations/progressive-line");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Progressive Line", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Page.Locator("[data-code-tab='animation']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='animation']")).ToHaveAttributeAsync("aria-selected", "true");
        await Page.Locator("[data-code-tab='data']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='data']")).ToHaveAttributeAsync("aria-selected", "true");
    }

    [Test]
    public async Task AdvancedDataDecimationUsesLargeTimeDatasetAndOptionActions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/advanced/data-decimation");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Data Decimation", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.GetByText("Loading time adapter")).ToHaveCountAsync(0);
        await Expect(Page.Locator("[data-chartjs-sample='data-decimation'] [data-sample-action]")).ToHaveCountAsync(4);
        await Expect(Page.Locator("[data-chartjs-sample='data-decimation'] canvas"))
            .ToHaveCountAsync(1, new LocatorAssertionsToHaveCountOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='data-decimation'] canvas").GetAttributeAsync("id");
        await Page.WaitForFunctionAsync(
            "canvasId => Chart.getChart(canvasId)?.data?.datasets?.[0]?.data?.length === 100000",
            canvasId,
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        Assert.That(await GetScaleType(canvasId, "x"), Is.EqualTo("time"));
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.animation"), Is.EqualTo("false"));
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.parsing"), Is.EqualTo("false"));
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.options.interaction.mode}:${chart.options.interaction.axis}:${chart.options.interaction.intersect}`"), Is.EqualTo("\"nearest:x:false\""));
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.options.plugins.decimation.enabled}:${chart.options.plugins.decimation.algorithm}`"), Is.EqualTo("\"false:min-max\""));

        await Page.Locator("[data-sample-action='data-decimation-min-max']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.options.plugins.decimation.enabled}:${chart.options.plugins.decimation.algorithm}:${chart.options.plugins.decimation.samples}`"), Is.EqualTo("\"true:min-max:undefined\""));

        await Page.Locator("[data-sample-action='data-decimation-lttb-50']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.options.plugins.decimation.enabled}:${chart.options.plugins.decimation.algorithm}:${chart.options.plugins.decimation.samples}`"), Is.EqualTo("\"true:lttb:50\""));

        await Page.Locator("[data-sample-action='data-decimation-lttb-500']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.options.plugins.decimation.enabled}:${chart.options.plugins.decimation.algorithm}:${chart.options.plugins.decimation.samples}`"), Is.EqualTo("\"true:lttb:500\""));

        await Page.Locator("[data-sample-action='data-decimation-no-decimation']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.plugins.decimation.enabled"), Is.EqualTo("false"));
    }

    [Test]
    public async Task PluginSamplesRegisterCanvasPluginsAndSerializePluginOptions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/plugins/chart-area-border");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Chart Area Border", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var borderCanvasId = await Page.Locator("[data-chartjs-sample='chart-area-border'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetChartOptionJson(borderCanvasId, "Boolean(Chart.registry.plugins.get('chartAreaBorder'))"), Is.EqualTo("true"));
        Assert.That(await GetChartOptionJson(borderCanvasId, "`${chart.options.plugins.chartAreaBorder.borderColor}:${chart.options.plugins.chartAreaBorder.borderWidth}:${chart.options.plugins.chartAreaBorder.borderDash.join(',')}:${chart.options.plugins.chartAreaBorder.borderDashOffset}`"), Is.EqualTo("\"red:2:5,5:2\""));

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/plugins/doughnut-empty-state");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Doughnut Empty State", Exact = true }))
            .ToBeVisibleAsync();

        var doughnutCanvasId = await Page.Locator("[data-chartjs-sample='doughnut-empty-state'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetChartOptionJson(doughnutCanvasId, "Boolean(Chart.registry.plugins.get('emptyDoughnut'))"), Is.EqualTo("true"));
        Assert.That(await GetFirstDatasetDataCount(doughnutCanvasId), Is.Zero);
        Assert.That(await GetChartOptionJson(doughnutCanvasId, "`${chart.options.plugins.emptyDoughnut.color}:${chart.options.plugins.emptyDoughnut.width}:${chart.options.plugins.emptyDoughnut.radiusDecrease}`"), Is.EqualTo("\"rgba(255, 128, 0, 0.5):2:20\""));

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/plugins/quadrants");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Quadrants", Exact = true }))
            .ToBeVisibleAsync();

        var quadrantsCanvasId = await Page.Locator("[data-chartjs-sample='quadrants'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetChartOptionJson(quadrantsCanvasId, "Boolean(Chart.registry.plugins.get('quadrants'))"), Is.EqualTo("true"));
        Assert.That(await GetChartOptionJson(quadrantsCanvasId, "chart.config.type"), Is.EqualTo("\"scatter\""));
        Assert.That(await GetDatasetCount(quadrantsCanvasId), Is.EqualTo(2));
        Assert.That(await GetFirstDatasetDataCount(quadrantsCanvasId), Is.EqualTo(7));
        Assert.That(await GetChartOptionJson(quadrantsCanvasId, "`${chart.options.plugins.quadrants.topLeft}|${chart.options.plugins.quadrants.topRight}|${chart.options.plugins.quadrants.bottomRight}|${chart.options.plugins.quadrants.bottomLeft}`"), Is.EqualTo("\"rgb(255, 99, 132)|rgb(54, 162, 235)|rgb(75, 192, 192)|rgb(255, 205, 86)\""));
    }

    [Test]
    public async Task PluginSamplesExposePluginAndDataCodeTabs()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/plugins/quadrants");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Quadrants", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[aria-label='C# code'] code")).ToContainTextAsync("Quadrants = new QuadrantsOptions");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code")).ToContainTextAsync("plugins: [quadrants]");
        await Page.Locator("[data-code-tab='plugin']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='plugin']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("registerPlugin");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("const quadrants");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code.language-javascript")).ToContainTextAsync("chartJsSamplePlugins.js");

        await Page.Locator("[data-code-tab='data']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='data']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("new ScatterDataset");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("datasets: [");
    }

    [Test]
    public async Task AdvancedDataDecimationCodeTabsShowGeneratorInsteadOfExpandedData()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/advanced/data-decimation");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Data Decimation", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.GetByText("Loading time adapter")).ToHaveCountAsync(0);
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Animation = false");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("animation: false");

        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("GC.AllocateUninitializedArray<ChartJsPoint>");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("ChartJsBinaryPayload.FromXY");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("config.SetDatasetBinaryData");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("const NUM_POINTS = 100000");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("Math.imul(1664525, seed)");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).Not.ToContainTextAsync("generated values omitted");

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Page.Locator("[data-sample-action='data-decimation-lttb-500']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Samples = 500");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("config.UpdateChartOptions()");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("samples: 500");
    }

    [Test]
    public async Task AdvancedDerivedAxisTypeRegistersSampleLocalScaleAndShowsRegistration()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/advanced/derived-axis-type");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Derived Axis Type", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var sample = Page.Locator("[data-chartjs-sample='derived-axis-type']");
        await Expect(sample).ToHaveCountAsync(1);
        await Expect(sample.Locator("canvas"))
            .ToHaveCountAsync(1, new LocatorAssertionsToHaveCountOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await sample.Locator("canvas").GetAttributeAsync("id");
        Assert.That(await GetScaleType(canvasId, "y"), Is.EqualTo("log2"));
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Y = new Log2Axis");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("type: 'log2'");

        await Page.Locator("[data-code-tab='registration']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("public sealed record Log2Axis : LinearAxis");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("registerScale");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("class Log2Axis extends Scale");
        await Expect(Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Derived Axis Type", Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    public async Task AdvancedDerivedChartTypeRegistersSampleLocalControllerAndShowsRegistration()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/advanced/derived-chart-type");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Derived Chart Type", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var sample = Page.Locator("[data-chartjs-sample='derived-chart-type']");
        await Expect(sample).ToHaveCountAsync(1);
        await Expect(sample.Locator("[data-sample-action]")).ToHaveCountAsync(0);
        await Expect(sample.Locator("canvas"))
            .ToHaveCountAsync(1, new LocatorAssertionsToHaveCountOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await sample.Locator("canvas").GetAttributeAsync("id");
        Assert.That(await GetChartOptionJson(canvasId, "chart.config.type"), Is.EqualTo("\"derivedBubble\""));
        Assert.That(await GetChartOptionJson(canvasId, "Chart.registry.getController('derivedBubble').id"), Is.EqualTo("\"derivedBubble\""));
        Assert.That(await GetChartOptionJson(canvasId, "chart.config.data.datasets[0].boxStrokeStyle"), Is.EqualTo("\"red\""));
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("new DerivedBubbleChartJsConfig");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("type: 'derivedBubble'");
        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("BoxStrokeStyle = \"red\"");

        await Page.Locator("[data-code-tab='registration']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("public sealed record DerivedBubbleDataset : BubbleDataset");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("registerController");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("class DerivedBubbleController extends BubbleController");
        await Expect(Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Derived Chart Type", Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    public async Task AdvancedLinearGradientUsesCallbackAndOfficialDataActions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/advanced/linear-gradient");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Linear Gradient", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var sample = Page.Locator("[data-chartjs-sample='linear-gradient']");
        await Expect(sample).ToHaveCountAsync(1);
        await Expect(sample.Locator("[data-sample-action]")).ToHaveCountAsync(3);
        await Expect(sample.Locator("canvas"))
            .ToHaveCountAsync(1, new LocatorAssertionsToHaveCountOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await sample.Locator("canvas").GetAttributeAsync("id");
        var initialDataCount = await GetFirstDatasetDataCount(canvasId);
        var beforeRandomize = await GetFirstDatasetDataJson(canvasId);

        Assert.That(await GetChartOptionJson(canvasId, "typeof chart.config.data.datasets[0].borderColor"), Is.EqualTo("\"function\""));
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Type = ChartType.line");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("getLinearGradient");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("linearGradientBorderColor");
        await Expect(Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Linear Gradient", Exact = true })).ToBeVisibleAsync();

        await Page.Locator("[data-sample-action='linear-gradient-randomize']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataJson(canvasId), Is.Not.EqualTo(beforeRandomize));

        await Page.Locator("[data-sample-action='linear-gradient-add-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount + 1));
        Assert.That(await GetLastLabel(canvasId), Is.EqualTo("August"));

        await Page.Locator("[data-sample-action='linear-gradient-remove-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount));

        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Data = [");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("ChartJsFunction.FromName(\"linearGradientBorderColor\")");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("linearGradientBorderColor");

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("config.RemoveData");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("chart.data.labels.pop()");
    }

    [Test]
    public async Task AdvancedProgrammaticEventTriggersToggleHoverAndTooltipState()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/advanced/programmatic-events");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Programmatic Event Triggers", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var sample = Page.Locator("[data-chartjs-sample='programmatic-events']");
        await Expect(sample).ToHaveCountAsync(1);
        await Expect(sample.Locator("[data-sample-action]")).ToHaveCountAsync(2);
        await Expect(sample.Locator("canvas"))
            .ToHaveCountAsync(1, new LocatorAssertionsToHaveCountOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await sample.Locator("canvas").GetAttributeAsync("id");
        Assert.That(await GetChartOptionJson(canvasId, "chart.config.type"), Is.EqualTo("\"bar\""));
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.config.data.datasets[0].hoverBorderWidth}:${chart.config.data.datasets[0].hoverBorderColor}`"), Is.EqualTo("\"5:green\""));
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Type = ChartType.bar");
        await Expect(Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Chart.js docs", Exact = true })).ToBeVisibleAsync();

        await Page.Locator("[data-code-tab='hover']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("TriggerHover");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("chart.setActiveElements");

        await Page.Locator("[data-sample-action='programmatic-events-trigger-hover']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.getActiveElements().map(item => `${item.datasetIndex}:${item.index}`).join('|')"), Is.EqualTo("\"0:0|1:0\""));

        await Page.Locator("[data-sample-action='programmatic-events-trigger-hover']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.getActiveElements().length"), Is.EqualTo("0"));

        await Page.Locator("[data-sample-action='programmatic-events-trigger-tooltip']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.tooltip.getActiveElements().map(item => `${item.datasetIndex}:${item.index}`).join('|')"), Is.EqualTo("\"0:2|1:2\""));

        await Page.Locator("[data-sample-action='programmatic-events-trigger-tooltip']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.tooltip.getActiveElements().length"), Is.EqualTo("0"));

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("TriggerTooltip");
        await Page.Locator("[data-code-tab='tooltip']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("TriggerTooltip");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("tooltip.setActiveElements");

        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("programmaticEvents.js");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("hoverBorderColor: 'green'");
    }

    [Test]
    public async Task AdvancedAnimationProgressBarUsesAnimationCallbacksAndOfficialActions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/advanced/progress-bar");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Animation Progress Bar", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var sample = Page.Locator("[data-chartjs-sample='progress-bar']");
        await Expect(sample).ToHaveCountAsync(1);
        await Expect(sample.Locator("[data-sample-action]")).ToHaveCountAsync(5);
        await Expect(sample.Locator("canvas"))
            .ToHaveCountAsync(1, new LocatorAssertionsToHaveCountOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });
        await Expect(sample.Locator("[data-animation-progress]")).ToHaveCountAsync(2);
        await Expect(sample.Locator("#initialProgress")).ToHaveAttributeAsync("max", "1");
        await Expect(sample.Locator("#animationProgress")).ToHaveAttributeAsync("max", "1");

        var canvasId = await sample.Locator("canvas").GetAttributeAsync("id");
        var initialDatasetCount = await GetDatasetCount(canvasId);
        var initialDataCount = await GetFirstDatasetDataCount(canvasId);
        var beforeRandomize = await GetFirstDatasetDataJson(canvasId);

        Assert.That(await GetChartOptionJson(canvasId, "chart.config.type"), Is.EqualTo("\"line\""));
        Assert.That(await GetChartOptionJson(canvasId, "typeof chart.config.options.animation.onProgress"), Is.EqualTo("\"function\""));
        Assert.That(await GetChartOptionJson(canvasId, "typeof chart.config.options.animation.onComplete"), Is.EqualTo("\"function\""));
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.options.interaction.mode}:${chart.options.interaction.axis}:${chart.options.interaction.intersect}`"), Is.EqualTo("\"nearest:x:false\""));
        Assert.That(await GetChartOptionJson(canvasId, "(() => { chart.options.animation.onProgress({ chart, initial: false, currentStep: 1, numSteps: 2 }); return document.getElementById('animationProgress').value; })()"), Is.EqualTo("0.5"));
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("getAnimationProgressBars");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("animationProgressBarProgress");
        await Expect(Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Chart.js docs", Exact = true })).ToBeVisibleAsync();

        await Page.Locator("[data-sample-action='progress-bar-randomize']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataJson(canvasId), Is.Not.EqualTo(beforeRandomize));

        await Page.Locator("[data-sample-action='progress-bar-add-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasetCount + 1));

        await Page.Locator("[data-sample-action='progress-bar-add-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount + 1));
        Assert.That(await GetLastLabel(canvasId), Is.EqualTo("August"));

        await Page.Locator("[data-sample-action='progress-bar-remove-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(canvasId), Is.EqualTo(initialDatasetCount));

        await Page.Locator("[data-sample-action='progress-bar-remove-data']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(initialDataCount));

        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("OnProgress = ChartJsFunction.FromName");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("onProgress: animationProgressBarProgress");

        await Page.Locator("[data-code-tab='markup']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("<progress id=\"initialProgress\"");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("document.getElementById('animationProgress')");

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("config.RemoveData");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("chart.data.labels.pop()");
    }

    [Test]
    public async Task AdvancedRadialGradientUsesScriptableArcCallbackAndRandomizeAction()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/advanced/radial-gradient");

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Radial Gradient", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var sample = Page.Locator("[data-chartjs-sample='radial-gradient']");
        await Expect(sample).ToHaveCountAsync(1);
        await Expect(sample.Locator("[data-sample-action]")).ToHaveCountAsync(1);
        await Expect(sample.Locator("canvas"))
            .ToHaveCountAsync(1, new LocatorAssertionsToHaveCountOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await sample.Locator("canvas").GetAttributeAsync("id");
        var beforeRandomize = await GetFirstDatasetDataJson(canvasId);

        Assert.That(await GetChartOptionJson(canvasId, "chart.config.type"), Is.EqualTo("\"polarArea\""));
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(5));
        Assert.That(await GetChartOptionJson(canvasId, "typeof chart.config.options.elements.arc.backgroundColor"), Is.EqualTo("\"function\""));
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.options.plugins.legend.display}:${chart.options.plugins.tooltip.enabled}`"), Is.EqualTo("\"false:false\""));
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("createRadialGradient3");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("radialGradientArcBackgroundColor");
        await Expect(Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Chart.js docs", Exact = true })).ToBeVisibleAsync();

        await Page.Locator("[data-sample-action='radial-gradient-randomize']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetFirstDatasetDataJson(canvasId), Is.Not.EqualTo(beforeRandomize));

        await Expect(Page.Locator("[aria-label='C# code'] code")).ToContainTextAsync("Type = ChartType.polarArea");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code")).ToContainTextAsync("type: 'polarArea'");
        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        var values = (await GetFirstDatasetDataJson(canvasId)).Replace(",", ", ");
        await Expect(Page.Locator("[aria-label='C# code'] code")).ToContainTextAsync("new PolarAreaDataset");
        await Expect(Page.Locator("[aria-label='C# code'] code")).ToContainTextAsync(values);
        await Expect(Page.Locator("[aria-label='JavaScript code'] code")).ToContainTextAsync(values);

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("config.SetData");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("chart.data.datasets.forEach");
    }

    [Test]
    public async Task LegendPositionUpdatesBothLanguagesAndChart()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/legend/position");
        var id = await Page.Locator("canvas").GetAttributeAsync("id");
        await WaitForChart(id);
        foreach (var position in new[] { "left", "bottom", "right", "chartArea", "top" })
        {
            var action = position == "chartArea" ? "chart-area" : position;
            await Page.Locator($"[data-sample-action='position-position-{action}']").ClickAsync();
            await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync($"Position = \"{position}\"");
            await Expect(Page.Locator("code.language-javascript")).ToContainTextAsync($"legend.position = '{position}'");
            await Page.WaitForFunctionAsync("args => Chart.getChart(args.id).options.plugins.legend.position === args.position", new { id, position });
        }
    }

    [TestCase("/chartjs-samples/title")]
    [TestCase("/chartjs-samples/title/alignment")]
    public async Task TitleAlignmentShowsLiveCode(string path)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + path);
        var canvas = Page.Locator("[data-chartjs-sample='alignment'] canvas");
        var id = await canvas.GetAttributeAsync("id");
        var cs = Page.Locator("code.language-csharp");
        var js = Page.Locator("code.language-javascript");
        var values = await GetChartOptionJson(id, "chart.data.datasets[0].data");
        Assert.That(await GetChartOptionJson(id, "chart.options.interaction.mode"), Is.EqualTo("\"nearest\""));
        Assert.That(await GetChartOptionJson(id, "chart.options.interaction.intersect"), Is.EqualTo("true"));
        await Expect(Page.Locator("[data-code-tab='actions']")).ToHaveCountAsync(0);
        await Expect(Page.Locator("[data-code-tab='update']")).ToHaveAttributeAsync("aria-selected", "true");
        foreach (var choice in new string?[] { null, "start", "end", "center" })
        {
            var align = choice ?? "center";
            if (choice is not null)
            {
                await Page.Locator($"[data-sample-action='alignment-title-alignment-{choice}']").ClickAsync();
            }

            await Page.WaitForFunctionAsync("args => Chart.getChart(args.id)?.options.plugins.title.align === args.align", new { id, align });
            await Expect(cs).ToContainTextAsync($"config.Options!.Plugins!.Title!.Align = \"{align}\";");
            await Expect(js).ToContainTextAsync($"chart.options.plugins.title.align = '{align}';");
            await Expect(cs).ToContainTextAsync("config.UpdateChartOptions();");
            await Expect(js).ToContainTextAsync("chart.update();");
            await Expect(js.Locator(".token.string").First).ToBeVisibleAsync();
            await Page.Locator("[data-code-tab='config']").ClickAsync();
            await Expect(cs).ToContainTextAsync($"Align = \"{align}\"");
            await Expect(js).ToContainTextAsync($"align: '{align}'");
            await Expect(cs).ToContainTextAsync("Title = new Title");
            await Expect(js).ToContainTextAsync("text: 'Chart Title'");
            await Expect(cs).Not.ToContainTextAsync("Interaction");
            await Expect(js).Not.ToContainTextAsync("interaction");
            await Page.Locator("[data-code-tab='update']").ClickAsync();
        }

        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Page.Locator("[data-sample-action='alignment-title-alignment-start']").ClickAsync();
        await Expect(Page.Locator("[data-code-tab='setup']")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(canvas).ToHaveAttributeAsync("id", id!);
        await Expect(cs).ToContainTextAsync(values.Replace(",", ", "));
        await Expect(js).ToContainTextAsync(values.Replace(",", ", "));
        Assert.That(await GetChartOptionJson(id, "chart.data.datasets[0].data"), Is.EqualTo(values));
    }

    [Test]
    public async Task HtmlLegendRegistrationAndVisibilitySurviveTabChanges()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/legend/html");
        var legend = Page.Locator("#legend-container li");
        await Expect(legend).ToHaveCountAsync(2);
        var id = await Page.Locator("[data-chartjs-sample='html'] canvas").GetAttributeAsync("id");
        await Page.Locator("[data-code-tab='registration']").ClickAsync();
        await Expect(Page.Locator("code.language-csharp")).ToContainTextAsync("registerHtmlLegendPlugin");
        await Expect(Page.Locator("code.language-javascript")).ToContainTextAsync("htmlLegendPlugin.js");
        await legend.First.ClickAsync();
        await Page.WaitForFunctionAsync("id => !Chart.getChart(id).isDatasetVisible(0)", id);
        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(legend).ToHaveCountAsync(2);
        await legend.First.ClickAsync();
        await Page.WaitForFunctionAsync("id => Chart.getChart(id).isDatasetVisible(0)", id);
    }

    [Test]
    public async Task GallerySubtitleBasicMatchesOfficialOptions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/subtitle/basic");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Basic", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[data-chartjs-sample='basic'] [data-sample-action]")).ToHaveCountAsync(0);

        var canvasId = await Page.Locator("[data-chartjs-sample='basic'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        Assert.That(await GetChartOptionJson(canvasId, "chart.options.plugins.subtitle.display"), Is.EqualTo("true"));
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.plugins.subtitle.text"), Is.EqualTo("\"Chart Subtitle\""));
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.plugins.subtitle.color"), Is.EqualTo("\"blue\""));
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.options.plugins.subtitle.font.family}:${chart.options.plugins.subtitle.font.size}:${chart.options.plugins.subtitle.font.weight}:${chart.options.plugins.subtitle.font.style}`"), Is.EqualTo("\"tahoma:12:normal:italic\""));
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.plugins.subtitle.padding.bottom"), Is.EqualTo("10"));
    }

    [Test]
    public async Task GalleryScaleOptionsCenterActionUpdatesScalePositions()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scale-options/center");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Center Positioning", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='center'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.Locator("[data-sample-action='center-position-center']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.scales.x.position"), Is.EqualTo("\"center\""));

        await Page.Locator("[data-sample-action='center-position-values']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.scales.x.position"), Is.EqualTo("{\"y\":30}"));
    }

    [Test]
    public async Task GalleryScaleOptionsCodeTabsShowFullSampleCode()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scale-options/center");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Center Positioning", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Type = ChartType.scatter");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Scales = new ChartJsOptionsScales");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("type: 'scatter'");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code']")).ToHaveCountAsync(0);

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("((CartesianAxis)scales.X!).Position");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("config.UpdateChartOptions()");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("chart.options.scales.x.position");

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scale-options/grid");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Grid Configuration", Exact = true }))
            .ToBeVisibleAsync();

        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("ChartJsGrid");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("scaleOptionsGridColor");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("drawOnChartArea: true");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("scaleOptionsGridColor(context)");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("export const chartJsCallbacks");

        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("config.SetData(changes)");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("chart.data.datasets.forEach");

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scale-options/ticks");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Tick Configuration", Exact = true }))
            .ToBeVisibleAsync();

        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("ChartJsFunction.FromName(\"scaleOptionsTickLabel\")");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("scaleOptionsTickLabel(value, index)");
        await Expect(Page.Locator("[aria-label='Chart.js callback module code'] code")).ToContainTextAsync("this.getLabelForValue(value)");
        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("June\\n2015");
        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("((CartesianAxisTick)config.Options!");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("chart.options.scales.x.ticks.align");

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scale-options/titles");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Title Configuration", Exact = true }))
            .ToBeVisibleAsync();

        await Expect(Page.Locator("[data-code-tab='update']")).ToHaveCountAsync(0);
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Text = \"Month\"");
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("Padding = new Padding");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("top: 20");

        await Page.Locator("[data-code-tab='setup']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code.language-csharp")).ToContainTextAsync("new LineDataset");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code.language-javascript")).ToContainTextAsync("datasets:");
    }

    [Test]
    public async Task GalleryRemainingSectionsShowGeneratedConfigAndCallbackCode()
    {
        await AssertGalleryGeneratedCode(
            "/chartjs-samples/legend/events",
            "Events",
            "OnHover = ChartJsFunction.FromName(\"legendHandleHover\")",
            "legendHandleHover(_event, item, legend)",
            "scriptableBarBackgroundColor(context)");

        await AssertGalleryGeneratedCode(
            "/chartjs-samples/title/alignment",
            "Alignment",
            "Title = new Title",
            null,
            null);

        await AssertGalleryGeneratedCode(
            "/chartjs-samples/tooltip/content",
            "Custom Tooltip Content",
            "Footer = ChartJsFunction.FromName(\"tooltipContentFooter\")",
            "tooltipContentFooter(items)",
            "renderExternalTooltip(context)");

        await AssertGalleryGeneratedCode(
            "/chartjs-samples/scriptable/bar",
            "Bar Chart",
            "BackgroundColor = ChartJsFunction.FromName(\"scriptableBarBackgroundColor\")",
            "scriptableBarBackgroundColor(context)",
            "scriptableBubbleRadius(context)");

        await AssertGalleryGeneratedCode(
            "/chartjs-samples/animations/delay",
            "Delay",
            "Animation = new Animation",
            "animationDelay(context)",
            "animationProgressiveFromNaN()");
    }

    [Test]
    public async Task GalleryScriptableLineRevivesElementCallbacksAndPieCutoutToggles()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scriptable/line");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Line Chart", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var lineCanvasId = await Page.Locator("[data-chartjs-sample='line'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetChartOptionJson(lineCanvasId, "typeof chart.config.options.elements.point.radius"), Is.EqualTo("\"function\""));

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scriptable/pie");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Pie Chart", Exact = true })).ToBeVisibleAsync();
        var pieCanvasId = await Page.Locator("[data-chartjs-sample='pie'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        await Page.Locator("[data-sample-action='pie-toggle-doughnut']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(pieCanvasId, "chart.options.cutout"), Is.EqualTo("\"50%\""));
    }

    [Test]
    public async Task GalleryAnimationProgressiveUsesLargeDatasetsAndCallbacks()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/animations/progressive-line");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Progressive Line", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='progressive-line'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(1000));
        Assert.That(await GetChartOptionJson(canvasId, "typeof chart.config.options.animations.x.delay"), Is.EqualTo("\"function\""));
    }

    [Test]
    public async Task GalleryTicksActionsUpdateAlignment()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scale-options/ticks");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Tick Configuration", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await Page.Locator("[data-chartjs-sample='ticks'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);

        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(12));
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.scales.x.ticks.color"), Is.EqualTo("\"red\""));

        await Page.Locator("[data-sample-action='ticks-align-start']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.scales.x.ticks.align"), Is.EqualTo("\"start\""));

        await Page.Locator("[data-sample-action='ticks-align-end']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.scales.x.ticks.align"), Is.EqualTo("\"end\""));
    }

    [Test]
    public async Task GalleryTooltipInteractionsIncludeToggleIntersect()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/tooltip/interactions");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Interaction Modes", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[data-sample-action='interactions-toggle-intersect']")).ToHaveCountAsync(1);

        var canvasId = await Page.Locator("[data-chartjs-sample='interactions'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.interaction.intersect"), Is.EqualTo("false"));

        await Page.Locator("[data-sample-action='interactions-toggle-intersect']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.interaction.intersect"), Is.EqualTo("true"));

        await Page.Locator("[data-sample-action='interactions-mode-nearest-y']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetChartOptionJson(canvasId, "`${chart.options.interaction.mode}:${chart.options.interaction.axis}`"), Is.EqualTo("\"nearest:y\""));
    }

    [Test]
    public async Task GalleryScriptableBarAndBubbleUseOfficialCallbacks()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scriptable/bar");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bar Chart", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var barCanvasId = await Page.Locator("[data-chartjs-sample='bar'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetFirstDatasetDataCount(barCanvasId), Is.EqualTo(16));
        Assert.That(await GetChartOptionJson(barCanvasId, "typeof chart.config.options.elements.bar.backgroundColor"), Is.EqualTo("\"function\""));
        Assert.That(await GetChartOptionJson(barCanvasId, "typeof chart.config.options.elements.bar.borderColor"), Is.EqualTo("\"function\""));

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/scriptable/bubble");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Bubble Chart", Exact = true })).ToBeVisibleAsync();

        var bubbleCanvasId = await Page.Locator("[data-chartjs-sample='bubble'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetDatasetCount(bubbleCanvasId), Is.EqualTo(2));
        Assert.That(await GetFirstDatasetDataCount(bubbleCanvasId), Is.EqualTo(16));
        Assert.That(await GetChartOptionJson(bubbleCanvasId, "chart.options.aspectRatio"), Is.EqualTo("1"));
        Assert.That(await GetChartOptionJson(bubbleCanvasId, "chart.options.elements.point.hoverBackgroundColor"), Is.EqualTo("\"transparent\""));
        Assert.That(await GetChartOptionJson(bubbleCanvasId, "typeof chart.config.options.elements.point.hoverBorderColor"), Is.EqualTo("\"function\""));
    }

    [Test]
    public async Task GalleryAnimationDelayAndLoopMatchOfficialChartTypes()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/animations/delay");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Delay", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var delayCanvasId = await Page.Locator("[data-chartjs-sample='delay'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetChartOptionJson(delayCanvasId, "chart.config.type"), Is.EqualTo("\"bar\""));
        Assert.That(await GetDatasetCount(delayCanvasId), Is.EqualTo(3));
        Assert.That(await GetChartOptionJson(delayCanvasId, "`${chart.options.scales.x.stacked}:${chart.options.scales.y.stacked}`"), Is.EqualTo("\"true:true\""));

        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/animations/loop");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Loop", Exact = true })).ToBeVisibleAsync();

        var loopCanvasId = await Page.Locator("[data-chartjs-sample='loop'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetChartOptionJson(loopCanvasId, "chart.config.type"), Is.EqualTo("\"line\""));
        Assert.That(await GetDatasetCount(loopCanvasId), Is.EqualTo(2));
        Assert.That(await GetChartOptionJson(loopCanvasId, "chart.data.datasets.map(dataset => dataset.label).join('|')"), Is.EqualTo("\"Dataset 1|Dataset 2\""));
        Assert.That(await GetChartOptionJson(loopCanvasId, "chart.options.elements.point.hoverBackgroundColor"), Is.EqualTo("\"yellow\""));

        await Page.Locator("[data-sample-action='loop-add-dataset']").ClickAsync();
        await Task.Delay(Startup.ChartJsComputeDelay);
        Assert.That(await GetDatasetCount(loopCanvasId), Is.EqualTo(3));
    }

    [Test]
    public async Task GalleryProgressiveLineEasingExposesOfficialActionsAndRestarts()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/chartjs-samples/animations/progressive-line-easing");
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Progressive Line With Easing", Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Expect(Page.Locator("[data-chartjs-sample='progressive-line-easing'] [data-sample-action]")).ToHaveCountAsync(8);

        var canvasId = await Page.Locator("[data-chartjs-sample='progressive-line-easing'] canvas").GetAttributeAsync("id");
        await Task.Delay(Startup.ChartJsLoadDelay);
        Assert.That(await GetFirstDatasetDataCount(canvasId), Is.EqualTo(1000));
        Assert.That(await GetChartOptionJson(canvasId, "typeof chart.config.options.animations.x.delay"), Is.EqualTo("\"function\""));

        await Page.Locator("[data-sample-action='progressive-line-easing-easing-ease-in-quint']").ClickAsync();
        await Page.WaitForFunctionAsync("id => Chart.getChart(id).options.animation.easing === 'easeInQuint'", canvasId);
        Assert.That(await GetChartOptionJson(canvasId, "chart.options.animations.x.easing"), Is.EqualTo("\"linear\""));
        await Expect(Page.Locator("[aria-label='JavaScript code'] code")).ToContainTextAsync("easing: 'easeInQuint'");
        await Page.Locator("[data-code-tab='update']").ClickAsync();
        await Expect(Page.Locator("[aria-label='C# code'] code")).ToContainTextAsync("var easing = \"easeInQuint\";");
        await Expect(Page.Locator("[aria-label='JavaScript code'] code")).ToContainTextAsync("restartProgressiveLineEasing(chart.canvas.id, 'easeInQuint')");
    }

    private async Task<string> GetFirstDatasetDataJson(string? canvasId)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<string>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return JSON.stringify(chart.data.datasets[0].data);
            }", canvasId);
    }

    private async Task<int> GetDatasetCount(string? canvasId)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<int>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return chart.data.datasets.length;
            }", canvasId);
    }

    private async Task<int> GetFirstDatasetDataCount(string? canvasId)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<int>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return chart.data.datasets[0].data.length;
            }", canvasId);
    }

    private async Task<string?> GetLastLabel(string? canvasId)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<string?>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return chart.data.labels.at(-1);
            }", canvasId);
    }

    private async Task<string> GetFirstDatasetPropertyJson(string? canvasId, string propertyName)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<string>(@"args => {
                const chart = Chart.getChart(args.canvasId);
                return JSON.stringify(chart.data.datasets[0][args.propertyName]);
            }", new { canvasId, propertyName });
    }

    private async Task<string> GetFillerPropertyJson(string? canvasId, string propertyName)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<string>(@"args => {
                const chart = Chart.getChart(args.canvasId);
                return JSON.stringify(chart.options.plugins.filler[args.propertyName]);
            }", new { canvasId, propertyName });
    }

    private async Task<string> GetYAxisStackedJson(string? canvasId)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<string>(@"canvasId => {
                const chart = Chart.getChart(canvasId);
                return JSON.stringify(chart.options.scales.y.stacked);
            }", canvasId);
    }

    private async Task<string?> GetScaleType(string? canvasId, string scaleId)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<string?>(@"args => {
                const chart = Chart.getChart(args.canvasId);
                return chart.options.scales[args.scaleId]?.type;
            }", new { canvasId, scaleId });
    }

    private async Task<string> GetChartOptionJson(string? canvasId, string expression)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<string>(@"args => {
                const chart = Chart.getChart(args.canvasId);
                return JSON.stringify(Function('chart', `return ${args.expression}`)(chart));
            }", new { canvasId, expression });
    }

    private async Task<bool> IsDatasetVisible(string? canvasId, int datasetIndex)
    {
        await WaitForChart(canvasId);
        return await Page.EvaluateAsync<bool>(@"args => {
                const chart = Chart.getChart(args.canvasId);
                return chart.isDatasetVisible(args.datasetIndex);
            }", new { canvasId, datasetIndex });
    }

    private async Task WaitForChart(string? canvasId)
    {
        await Page.WaitForFunctionAsync(
            "canvasId => window.Chart !== undefined && Chart.getChart(canvasId) !== undefined",
            canvasId);
    }

    private async Task AssertGalleryGeneratedCode(string path, string heading, string csharpNeedle, string? callbackNeedle, string? unexpectedCallbackNeedle)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + path);
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = heading, Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        await Page.Locator("[data-code-tab='config']").ClickAsync();
        var csharpCode = Page.Locator("[aria-label='C# code'] code.language-csharp");
        await Expect(csharpCode).ToContainTextAsync("var config = new ChartJsConfig");
        await Expect(csharpCode).ToContainTextAsync(csharpNeedle);
        await Expect(csharpCode).Not.ToHaveTextAsync("var config = new ChartJsConfig { Data = data, Options = options };");

        var javaScriptCode = Page.Locator("[aria-label='JavaScript code'] code.language-javascript");
        await Expect(javaScriptCode).ToContainTextAsync("const config = {");
        await Expect(javaScriptCode).Not.ToHaveTextAsync("const config = { type, data, options };");

        if (callbackNeedle is not null)
        {
            var callbackCode = Page.Locator("[aria-label='Chart.js callback module code'] code");
            await Expect(callbackCode).ToContainTextAsync(callbackNeedle);
            await Expect(callbackCode).ToContainTextAsync("export const chartJsCallbacks");
            if (unexpectedCallbackNeedle is not null)
            {
                await Expect(callbackCode).Not.ToContainTextAsync(unexpectedCallbackNeedle);
            }
        }
    }
}
