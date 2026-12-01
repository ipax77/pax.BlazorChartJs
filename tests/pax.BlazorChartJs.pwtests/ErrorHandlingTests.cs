using System.Net.Http.Json;
using Microsoft.Playwright;

namespace PlaywrightTests;

[TestFixture(false)]
[TestFixture(true)]
[NonParallelizable]
public class ErrorHandlingTests(bool server) : ChartPageTest
{
    private string baseUrl = "";
    private readonly List<string> pageErrors = [];

    [SetUp]
    public async Task OpenSample()
    {
        baseUrl = server ? await Startup.GetServerBaseUrlAsync() : Startup.GetSampleBaseUrl();
        pageErrors.Clear();
        Page.PageError += (_, error) => pageErrors.Add(error);
        if (server)
        {
            // Offline emulation alone need not close an already established WebSocket.
            await Page.AddInitScriptAsync("""
                window.testSockets = [];
                window.WebSocket = class extends WebSocket {
                    constructor(...args) { super(...args); window.testSockets.push(this); }
                };
                """);
        }
        await Page.GotoAsync(baseUrl + "/chart-errors");
        await Expect(Page.GetByTestId("chart-status")).ToHaveTextAsync("Ready", new() { Timeout = 30000 });
        await WaitForChartAsync(Page.GetByTestId("healthy-chart").Locator("canvas"));
    }

    [TestCase("Fail initialization")]
    [TestCase("Fail update")]
    public async Task FailureReachesBoundaryAndCanRecover(string action)
    {
        var healthyId = await Page.GetByTestId("healthy-chart").Locator("canvas").GetAttributeAsync("id");
        await Page.GetByRole(AriaRole.Button, new() { Name = action, Exact = true }).ClickAsync();
        await Expect(Page.GetByTestId("chart-error")).ToContainTextAsync("missingDiagnosticCallback");
        await Expect(Page.GetByTestId("chart-error")).ToContainTextAsync("options.onClick");
        await WaitForChartAsync(healthyId);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Recover chart" }).ClickAsync();
        await Expect(Page.GetByTestId("chart-error")).ToHaveCountAsync(0);
        await Expect(Page.GetByTestId("chart-status")).ToHaveTextAsync("Ready");
        var chartId = await WaitForChartAsync(Page.GetByTestId("failing-chart").Locator("canvas"));
        await Page.GetByRole(AriaRole.Button, new() { Name = "Update labels" }).ClickAsync();
        await Page.WaitForFunctionAsync("id => Chart.getChart(id).data.labels[0] === 'Apr'", chartId);
        Assert.That(pageErrors, Is.Empty);
    }

    [Test]
    public async Task RepeatedUnmountAndRemountKeepsChartsUsable()
    {
        for (var index = 0; index < 3; index++)
        {
            var oldId = await Page.GetByTestId("failing-chart").Locator("canvas").GetAttributeAsync("id");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Toggle chart" }).ClickAsync();
            await Expect(Page.GetByTestId("failing-chart").Locator("canvas")).ToHaveCountAsync(0);
            await Page.WaitForFunctionAsync("id => Chart.getChart(id) === undefined", oldId);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Toggle chart" }).ClickAsync();
            await Expect(Page.GetByTestId("chart-status")).ToHaveTextAsync("Ready");
        }
        Assert.That(pageErrors, Is.Empty);
    }

    [Test]
    public async Task ServerDisconnectUpdateAndReconnectPreserveCircuit()
    {
        if (!server)
        {
            Assert.Ignore("Circuit disconnects apply only to Interactive Server.");
        }

        var circuitId = await Page.GetByTestId("circuit-id").InnerTextAsync();
        var logsBefore = Startup.GetHostOutput().Length;
        using var client = new HttpClient { BaseAddress = new Uri(baseUrl) };
        try
        {
            await Context.SetOfflineAsync(true);
            await Page.EvaluateAsync("() => window.testSockets.forEach(socket => socket.close())");
            await WaitForObservationAsync(client, circuitId, state => state.DisconnectUpdates > 0);
        }
        finally
        {
            await Context.SetOfflineAsync(false);
        }
        await WaitForObservationAsync(client, circuitId, state => state.Connections > 1);
        await Expect(Page.GetByTestId("circuit-id")).ToHaveTextAsync(circuitId);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Update labels" }).ClickAsync();
        var chartId = await Page.GetByTestId("failing-chart").Locator("canvas").GetAttributeAsync("id");
        // The disconnect probe attempted update 1. This must be a new operation after
        // reconnect, not merely an old queued update becoming visible.
        await Page.WaitForFunctionAsync("id => Chart.getChart(id).data.labels[1] === 'Update 2'", chartId);
        await Expect(Page.GetByTestId("chart-error")).ToHaveCountAsync(0);
        await Page.GetByRole(AriaRole.Link, new() { Name = "Navigate away" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Charts disposed" })).ToBeVisibleAsync();
        Assert.That(pageErrors, Is.Empty);
        var logs = Startup.GetHostOutput()[logsBefore..];
        Assert.That(logs, Does.Not.Contain("Unhandled exception in circuit").And.Not.Contain("JSDisconnectedException"));
    }

    private static async Task WaitForObservationAsync(HttpClient client, string circuitId, Func<ProbeState, bool> predicate)
    {
        var timeout = DateTime.UtcNow.AddSeconds(25);
        while (DateTime.UtcNow < timeout)
        {
            var state = await client.GetFromJsonAsync<ProbeState>("/observations/" + circuitId);
            if (state is not null && predicate(state))
            {
                return;
            }
            await Task.Delay(100);
        }
        var logs = Startup.GetHostOutput();
        Assert.Fail("The server did not observe the expected circuit transition.\n" + logs[Math.Max(0, logs.Length - 6000)..]);
    }

    private sealed record ProbeState(int Connections, int DisconnectUpdates);
}
