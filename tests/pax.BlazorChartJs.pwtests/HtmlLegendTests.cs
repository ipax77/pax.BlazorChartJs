using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;

namespace PlaywrightTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class HtmlLegendTests : ChartPageTest
{
    [Test]
    public async Task PieLegendHighlightsOnlyTheHoveredVisibleSlice()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/htmllegendpiechart");
        var canvasId = await WaitForChartAsync(Page.Locator("canvas"));
        var legend = Page.GetByRole(AriaRole.Group, new() { Name = "Pie slices" });
        var blue = legend.GetByText("Blue", new() { Exact = true });

        await blue.HoverAsync();
        await WaitForPieHighlightAsync(canvasId, 1);
        // A queued canvas mouseout must not cancel the newer HTML hover.
        await Page.Locator("canvas").DispatchEventAsync("mouseout");
        await Page.EvaluateAsync("() => new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(() => resolve())))");
        await WaitForPieHighlightAsync(canvasId, 1);
        await blue.ClickAsync();
        await Expect(blue).ToHaveAttributeAsync("aria-pressed", "false");
        await WaitForPieHighlightAsync(canvasId, null);
        await blue.ClickAsync();
        await WaitForPieHighlightAsync(canvasId, 1);

        await legend.GetByText("Green", new() { Exact = true }).HoverAsync();
        await WaitForPieHighlightAsync(canvasId, 3);
        await Page.Mouse.MoveAsync(0, 0);
        await WaitForPieHighlightAsync(canvasId, null);
    }

    private Task WaitForPieHighlightAsync(string canvasId, int? index)
    {
        return Page.WaitForFunctionAsync(
            """
            ({ canvasId, index }) => {
                const chart = Chart.getChart(canvasId);
                const active = chart.getActiveElements();
                const arcs = chart.getDatasetMeta(0).data;
                return (index === null
                    ? active.length === 0
                    : active.length === 1 && active[0].element === arcs[index])
                    && arcs.every((arc, i) => i === index ? arc.options.offset > 0 : arc.options.offset === 0);
            }
            """,
            new { canvasId, index });
    }

    [Test]
    public async Task HiddenDatasetCanBeUpdatedFromHtmlLegendTest()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/htmllegendchart");

        await Expect(Page).ToHaveTitleAsync(new Regex("Html Legend Chart"),
            new PageAssertionsToHaveTitleOptions() { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });

        var canvasId = await WaitForChartAsync(Page.Locator("canvas"));

        var firstLegendItem = Page.GetByRole(AriaRole.Button, new() { Name = "Team 1" });
        await Expect(firstLegendItem).ToBeVisibleAsync();

        Assert.That(await IsDatasetVisible(canvasId), Is.True);
        Assert.That(await GetDatasetBorderWidth(canvasId), Is.EqualTo(5));

        await firstLegendItem.FocusAsync();
        await Page.WaitForFunctionAsync("id => Chart.getChart(id).getActiveElements().length === 6", canvasId);
        await Expect(Page.GetByText("Highlighted team: Team 1")).ToBeVisibleAsync();
        await firstLegendItem.PressAsync("Space");
        await WaitForDatasetVisibilityAsync(canvasId, false);
        await Expect(firstLegendItem).ToHaveAttributeAsync("aria-pressed", "false");
        await Expect(Page.GetByText("Last clicked: Team 1")).ToBeVisibleAsync();

        Assert.That(await IsDatasetVisible(canvasId), Is.False);

        await firstLegendItem.PressAsync("Tab");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Randomize" }).ClickAsync();
        await Expect(firstLegendItem).ToHaveAttributeAsync("aria-pressed", "false");
        Assert.That(await GetDatasetBorderWidth(canvasId), Is.EqualTo(5));
        await firstLegendItem.PressAsync("Enter");
        await WaitForDatasetVisibilityAsync(canvasId, true);
        await Expect(firstLegendItem).ToHaveAttributeAsync("aria-pressed", "true");
    }

    private async Task<double?> GetDatasetBorderWidth(string? canvasId, int dataset = 0)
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

    private async Task<bool> IsDatasetVisible(string? canvasId, int dataset = 0)
    {
        return await Page.EvaluateAsync<bool>(@"() => {
                const chart = Chart.getChart(""" + canvasId + @""");
                return chart.isDatasetVisible(" + dataset + @");
            }");
    }

    private Task WaitForDatasetVisibilityAsync(string canvasId, bool expected)
    {
        return Page.WaitForFunctionAsync(
            "args => Chart.getChart(args.canvasId)?.isDatasetVisible(0) === args.expected",
            new { canvasId, expected },
            new PageWaitForFunctionOptions { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task LegendFollowsDatasetChangesAndRemountsWithCurrentState(bool server)
    {
        var host = server ? await Startup.GetServerBaseUrlAsync() : Startup.GetSampleBaseUrl();
        await Page.GotoAsync(host + "/htmllegendchart");
        var legend = Page.GetByRole(AriaRole.Group, new() { Name = "Teams" });
        var buttons = legend.GetByRole(AriaRole.Button);
        // Prerendering produces a different config ID. Wait for the interactive legend first.
        await Expect(buttons).ToHaveCountAsync(2, new() { Timeout = 30000 });
        var id = await WaitForChartAsync(Page.Locator("canvas"));
        await Page.GetByRole(AriaRole.Button, new() { Name = "Add Dataset" }).ClickAsync();
        await Expect(buttons).ToHaveCountAsync(3);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Remove Dataset" }).ClickAsync();
        await Expect(buttons).ToHaveCountAsync(2);

        await Page.GetByLabel("Show legend").UncheckAsync();
        await Expect(legend).ToHaveCountAsync(0);
        await Page.EvaluateAsync("id => { const c = Chart.getChart(id); c.setDatasetVisibility(0, false); c.update(); }", id);
        await Page.GetByLabel("Show legend").CheckAsync();
        await Expect(buttons.First).ToHaveAttributeAsync("aria-pressed", "false");
        await Page.GetByLabel("Toggle visibility on click").UncheckAsync();
        await buttons.Last.ClickAsync();
        await Expect(Page.GetByText("Last clicked: Team 2")).ToBeVisibleAsync();
        Assert.That(await IsDatasetVisible(id, 1), Is.True);
    }

    [Test]
    public async Task SliceTemplateTracksChangesResetAndCanvasHover()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/htmllegendpiechart");
        var id = await WaitForChartAsync(Page.Locator("canvas"));
        var buttons = Page.GetByRole(AriaRole.Group, new() { Name = "Pie slices" }).GetByRole(AriaRole.Button);
        await Expect(buttons).ToHaveCountAsync(6);
        await Page.GetByText("Add slice", new() { Exact = true }).ClickAsync();
        await Expect(buttons).ToHaveCountAsync(7);
        await buttons.Last.HoverAsync();
        await WaitForPieHighlightAsync(id, 6);
        Assert.That(await Page.EvaluateAsync<bool>("id => Number.isFinite(Chart.getChart(id).data.datasets[0].data[6])", id), Is.True);
        await Page.GetByText("Remove slice", new() { Exact = true }).ClickAsync();
        await Expect(buttons).ToHaveCountAsync(6);
        await buttons.First.ClickAsync();
        await Expect(buttons.First).ToHaveAttributeAsync("aria-pressed", "false");
        await Page.GetByText("Reset chart", new() { Exact = true }).ClickAsync();
        await Expect(buttons.First).ToHaveAttributeAsync("aria-pressed", "true");
        await Page.EvaluateAsync("id => Chart.getChart(id).update('none')", id);
        var point = await Page.EvaluateAsync<float[]>("""
            id => {
                const c = Chart.getChart(id);
                const rect = c.canvas.getBoundingClientRect();
                const p = c.getDatasetMeta(0).data[1].getCenterPoint(true);
                return [rect.left + p.x, rect.top + p.y];
            }
            """, id);
        await Page.Mouse.MoveAsync(point[0], point[1]);
        await Expect(buttons.Nth(1)).ToHaveClassAsync(new Regex("highlighted"));
        await Page.Mouse.MoveAsync(0, 0);
        await Expect(buttons.Nth(1)).Not.ToHaveClassAsync(new Regex("highlighted"));
    }

    [Test]
    public async Task ProcessedLegendRespectsFilterSortReverseAndNumericRadius()
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/htmllegendpiechart");
        var id = await WaitForChartAsync(Page.Locator("canvas"));
        var buttons = Page.GetByRole(AriaRole.Group, new() { Name = "Pie slices" }).GetByRole(AriaRole.Button);
        await Expect(buttons).ToHaveCountAsync(6);
        await Page.EvaluateAsync("""
            id => {
                const c = Chart.getChart(id);
                const legend = c.options.plugins.legend;
                legend.labels.filter = item => item.index < 3;
                legend.labels.sort = (a,b) => a.text.localeCompare(b.text);
                legend.labels.useBorderRadius = true;
                legend.labels.borderRadius = 6;
                legend.reverse = true;
                c.update();
            }
            """, id);
        await Expect(buttons).ToHaveTextAsync(new[] { "Yellow", "Red", "Blue" });
        await buttons.First.ClickAsync();
        await Expect(buttons.First).ToHaveAttributeAsync("aria-pressed", "false");
        Assert.That(await Page.EvaluateAsync<bool>("id => Chart.getChart(id).getDataVisibility(2)", id), Is.False);
    }
}
