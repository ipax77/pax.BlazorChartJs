using Microsoft.Playwright;

namespace PlaywrightTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class SampleNavigationTests : ChartPageTest
{
    private const int LibraryDemoCount = 23;
    private const int ChartJsSampleCount = 75;

    private ILocator Button(string name) => Page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true });
    private ILocator Current => Page.Locator("nav[aria-label='Related examples'] [aria-current='page']");

    private async Task OpenAsync(string path)
    {
        await Page.GotoAsync(Startup.GetSampleBaseUrl() + "/" + path);
        await Expect(Button("Search samples")).ToBeVisibleAsync(new() { Timeout = (float)Startup.WasmLoadDelay.TotalMilliseconds });
    }

    [Test]
    public async Task DirectoryAndMenusOpenSectionDefaultsAndTrackHistory()
    {
        await OpenAsync("");
        var id = await WaitForChartAsync(Page.Locator("main canvas"));
        var version = await Page.EvaluateAsync<string>("() => Chart.version");
        await Expect(Page.Locator("#chartVersion")).ToHaveTextAsync($"Chart.js v{version}");
        var initial = await Page.EvaluateAsync<string>("id => Chart.getChart(id).data.datasets[0].data.join()", id);
        await Button("Randomize").ClickAsync();
        await Page.WaitForFunctionAsync("args => Chart.getChart(args.id).data.datasets[0].data.join() !== args.initial",
            new { id, initial });

        await Expect(Page.Locator("#samples a")).ToHaveCountAsync(14);
        await Expect(Page.Locator("#library a")).ToHaveCountAsync(LibraryDemoCount);
        await Expect(Page.Locator("#library a[href='htmllegendbubblechart']")).ToBeVisibleAsync();
        await Button("Chart.js Samples").ClickAsync();
        await Expect(Page.Locator("#chart-menu a")).ToHaveCountAsync(14);
        await Page.Locator("#chart-menu").GetByRole(AriaRole.Link, new() { Name = "Bar Charts" }).ClickAsync();
        await Expect(Current).ToHaveTextAsync("Vertical");
        await Expect(Page.Locator("[data-chartjs-sample='vertical'] canvas")).ToBeVisibleAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Floating", Exact = true }).ClickAsync();
        await Expect(Current).ToHaveTextAsync("Floating");
        await Page.GoBackAsync();
        await Expect(Current).ToHaveTextAsync("Vertical");
        await Expect(Page.Locator("[data-chartjs-sample='vertical'] canvas")).ToBeVisibleAsync();
        await Page.GoForwardAsync();
        await Expect(Current).ToHaveTextAsync("Floating");
    }

    [Test]
    public async Task SearchSupportsKeyboardFilteringAndDismissal()
    {
        await OpenAsync("chartjs-samples/area/line-boundaries");
        var search = Button("Search samples");
        await search.ClickAsync();
        var dialog = Page.GetByRole(AriaRole.Dialog);
        var input = dialog.GetByRole(AriaRole.Searchbox);
        await Expect(input).ToBeFocusedAsync();
        await Expect(dialog.GetByRole(AriaRole.Link)).ToHaveCountAsync(ChartJsSampleCount + LibraryDemoCount);
        await input.FillAsync("nonexistent sample");
        await Expect(dialog.GetByRole(AriaRole.Status)).ToBeVisibleAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Expect(search).ToBeFocusedAsync();
        await Expect(Page.Locator("dialog input")).ToHaveCountAsync(0);
        await Page.Keyboard.PressAsync("Control+k");
        await input.FillAsync("advanced gradient linear");
        await Expect(dialog.GetByRole(AriaRole.Link)).ToHaveCountAsync(1);
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(dialog.GetByRole(AriaRole.Link)).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Expect(dialog).ToBeHiddenAsync();
        await Expect(Current).ToHaveTextAsync("Linear Gradient");
        await Expect(Page.Locator("[data-chartjs-sample='linear-gradient'] canvas")).ToBeVisibleAsync();
    }

    [TestCase("linechart")]
    [TestCase("preloadpluginchart")]
    public async Task CustomPluginRegistersBeforeFirstDrawAndUnregistersOnNavigation(string otherSample)
    {
        await OpenAsync("custompluginchart");
        var id = await WaitForChartAsync(Page.Locator("main canvas"));
        // A fresh page assigns ID 0 to its first chart. A replacement would have a new ID.
        Assert.That(await Page.EvaluateAsync<int>("id => Chart.getChart(id).id", id), Is.Zero);
        await AssertBoxAnnotationAsync(id);
        await using var registry = await Page.EvaluateHandleAsync("() => Chart.registry");

        await Button("Library Demos").ClickAsync();
        await Page.Locator($"#library-menu a[href='{otherSample}']").ClickAsync();
        await Expect(Current).ToHaveAttributeAsync("href", otherSample);
        await WaitForChartAsync(Page.Locator("main canvas"));
        Assert.That(await Page.EvaluateAsync<bool>("original => Chart.registry === original", registry), Is.True);
        Assert.That(await Page.EvaluateAsync<bool>("() => Boolean(Chart.registry.plugins.get('annotation'))"), Is.False);

        await Page.GoBackAsync();
        await Expect(Current).ToHaveAttributeAsync("href", "custompluginchart");
        await AssertBoxAnnotationAsync(await WaitForChartAsync(Page.Locator("main canvas")));
        await Expect(Page.Locator("#blazor-error-ui")).ToBeHiddenAsync();
    }

    [Test]
    public async Task CustomPluginPreservesAnExistingRegistration()
    {
        await OpenAsync("linechart");
        await WaitForChartAsync(Page.Locator("main canvas"));
        await Page.EvaluateAsync("async () => { await import('./_content/pax.BlazorChartJs.samplelib/chartjs-plugin-annotation.min.js'); }");

        await Button("Library Demos").ClickAsync();
        await Page.Locator("#library-menu a[href='custompluginchart']").ClickAsync();
        await Expect(Current).ToHaveAttributeAsync("href", "custompluginchart");
        await AssertBoxAnnotationAsync(await WaitForChartAsync(Page.Locator("main canvas")));

        await Page.GoBackAsync();
        await Expect(Current).ToHaveAttributeAsync("href", "linechart");
        await WaitForChartAsync(Page.Locator("main canvas"));
        Assert.That(await Page.EvaluateAsync<bool>("() => Chart.registry.plugins.get('annotation') === globalThis['chartjs-plugin-annotation']"), Is.True);
    }

    private async Task AssertBoxAnnotationAsync(string id)
    {
        var boxes = await Page.EvaluateAsync<string[]>(
            """
            id => {
                const chart = Chart.getChart(id);
                const plugin = Chart.registry.getPlugin('annotation');
                return plugin._getState(chart).visibleElements.map(box => box.options.id);
            }
            """, id);
        Assert.That(boxes, Is.EqualTo(new[] { "box1" }));
    }

    [Test]
    public async Task LegendPluginLoadsFromTheApplicationBase()
    {
        await OpenAsync("chartjs-samples/legend");
        await Page.GetByRole(AriaRole.Link, new() { Name = "HTML Legend", Exact = true }).ClickAsync();
        await Expect(Current).ToHaveTextAsync("HTML Legend");
        await Expect(Page.Locator("#legend-container li")).ToHaveCountAsync(2);
        await Expect(Page.Locator("#blazor-error-ui")).ToBeHiddenAsync();
    }

    [Test]
    public async Task MobileMenuNavigatesToLegacyRouteAndCloses()
    {
        await Page.SetViewportSizeAsync(375, 812);
        await OpenAsync("chartjs-samples/other/stacked-bar-line?test=1#main-content");
        await Expect(Current).ToBeInViewportAsync();
        var menu = Button("Navigation menu");
        await menu.ClickAsync();
        await Page.Keyboard.PressAsync("Tab");
        await Expect(Button("Chart.js Samples")).ToBeFocusedAsync();
        await Button("Library Demos").ClickAsync();
        await Page.Locator("#library-menu").GetByRole(AriaRole.Link, new() { Name = "Update dataset" }).ClickAsync();
        await Expect(menu).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(Current).ToHaveAttributeAsync("href", "udpatechart");
        await Expect(Page.Locator("main canvas")).ToBeVisibleAsync();
        Assert.That(await Page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= innerWidth"), Is.True);
    }

    [Test]
    public async Task MenusCloseWithEscapeAndOutsideClick()
    {
        await OpenAsync("multiplecharts");
        var library = Button("Library Demos");
        await library.ClickAsync();
        await Expect(Page.Locator("#library-menu a")).ToHaveCountAsync(LibraryDemoCount);
        await Page.Keyboard.PressAsync("Tab");
        await Page.Keyboard.PressAsync("Escape");
        await Expect(library).ToBeFocusedAsync();
        await Expect(library).ToHaveAttributeAsync("aria-expanded", "false");
        await library.ClickAsync();
        await Page.Locator("main").ClickAsync(new() { Position = new() { X = 5, Y = 5 } });
        await Expect(library).ToHaveAttributeAsync("aria-expanded", "false");
    }
}
