using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using System.Text.Json.Nodes;

namespace pax.BlazorChartJs.tests;

[TestClass]
public sealed class ChartComponentLifecycleTests
{
    [TestMethod]
    public async Task SetDataSerializesColorsAndKeepsDataOnlyUpdatesDirect()
    {
        var runtime = new FakeRuntime();
        await using var interop = new ChartJsInterop(runtime, null);
        var id = Guid.NewGuid();
        Dictionary<string, SetDataObject> updates = new() { ["sales"] = new([1, 2]) };
        await interop.SetData(id, null, updates);
        Assert.AreSame(updates, runtime.Module.SetDataArgs![2]);

        updates["sales"] = new([3, 4], "navy", ["red", "blue"]);
        await interop.SetData(id, null, updates);
        var args = runtime.Module.SetDataArgs!;
        Assert.IsFalse((bool)args[4]!);
        JsonAssert.AreEquivalent(
            JsonNode.Parse("""{"sales":{"data":[3,4],"backgroundColor":"navy","borderColor":["red","blue"]}}""")!,
            JsonNode.Parse((string)args[2]!)!);
    }

    [TestMethod]
    public async Task FailedDefaultsSerializationCanBeRetriedInTheSameScope()
    {
        var defaults = new ChartJsDefaultsOptions { AspectRatio = double.NaN };
        var runtime = new FakeRuntime();
        await using var interop = new ChartJsInterop(runtime, Options.Create(new ChartJsSetupOptions { Defaults = defaults }));
        await using var component = new TestComponent(interop);
        using var reference = DotNetObjectReference.Create<ChartComponent>(component);
        var config = new ChartJsConfig();

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => interop.InitChart(config, reference).AsTask());
        defaults.AspectRatio = 2;
        await interop.InitChart(config, reference);
        Assert.AreEqual("""{"aspectRatio":2}""", runtime.Module.DefaultsJson);
    }

    [TestMethod]
    public async Task InitialRenderPreservesOriginalJavaScriptFailure()
    {
        var failure = new JSException("Unknown Chart.js callback 'missing' at $.options.onClick.");
        var runtime = new FakeRuntime { Module = new FakeModule { InitFailure = failure } };
        await using var interop = new ChartJsInterop(runtime, null);
        await using var component = new TestComponent(interop);
        component.Initialize();

        var actual = await Assert.ThrowsExactlyAsync<JSException>(component.RenderAsync);
        Assert.AreSame(failure, actual);
    }

    [TestMethod]
    public async Task DisconnectedInitializationAndCleanupAreQuiet()
    {
        var disconnected = new JSDisconnectedException("Circuit is disconnected.");
        var runtime = new FakeRuntime
        {
            Module = new FakeModule { InitFailure = disconnected, DisposeChartFailure = disconnected, DisposeModuleFailure = disconnected }
        };
        var interop = new ChartJsInterop(runtime, null);
        var component = new TestComponent(interop);
        component.Initialize();

        await component.RenderAsync();
        await component.DisposeAsync();
        await interop.DisposeAsync();
        Assert.IsNull(component.GetTestReference());
        Assert.AreEqual(1, runtime.Module.DisposeChartCalls);
    }

    [TestMethod]
    public async Task PrerenderAndRepeatedDisposalDoNotImportJavaScript()
    {
        var runtime = new FakeRuntime();
        await using var interop = new ChartJsInterop(runtime, null);
        var component = new TestComponent(interop);
        component.Initialize();
        var reference = component.GetTestReference();

        await component.DisposeAsync();
        await component.DisposeAsync();
        await component.RenderAsync();

        Assert.AreEqual(0, runtime.ImportCalls);
        Assert.IsNull(component.GetTestReference());
        Assert.ThrowsExactly<ObjectDisposedException>(() => _ = reference!.Value);
    }

    [TestMethod]
    public async Task CleanupReleasesDotNetReferenceEvenWhenDestroyFails()
    {
        var failure = new JSException("Plugin destroy failed.");
        var runtime = new FakeRuntime { Module = new FakeModule { DisposeChartFailure = failure } };
        await using var interop = new ChartJsInterop(runtime, null);
        var component = new TestComponent(interop);
        component.Initialize();
        await component.RenderAsync();
        var reference = component.GetTestReference();

        var actual = await Assert.ThrowsExactlyAsync<JSException>(() => component.DisposeAsync().AsTask());
        Assert.AreSame(failure, actual);
        Assert.IsNull(component.GetTestReference());
        Assert.ThrowsExactly<ObjectDisposedException>(() => _ = reference!.Value);
        await component.DisposeAsync();
        Assert.AreEqual(1, runtime.Module.DisposeChartCalls);
    }

    [TestMethod]
    public async Task FailedImportIsNotReportedAgainDuringDisposal()
    {
        var failure = new JSException("Failed to fetch dynamically imported module.");
        var runtime = new FakeRuntime { ImportFailure = failure };
        var interop = new ChartJsInterop(runtime, null);
        var component = new TestComponent(interop);
        component.Initialize();

        var actual = await Assert.ThrowsExactlyAsync<JSException>(component.RenderAsync);
        Assert.AreSame(failure, actual);
        await component.DisposeAsync();
        await interop.DisposeAsync();
        Assert.AreEqual(1, runtime.ImportCalls);
    }

    [TestMethod]
    public async Task DisposalDuringPendingInitializationIgnoresTeardownFailure()
    {
        var completion = new TaskCompletionSource<IJSObjectReference>(TaskCreationOptions.RunContinuationsAsynchronously);
        var runtime = new FakeRuntime { PendingImport = completion.Task };
        var interop = new ChartJsInterop(runtime, null);
        var component = new TestComponent(interop);
        component.Initialize();
        var render = component.RenderAsync();
        var dispose = component.DisposeAsync().AsTask();

        completion.SetException(new JSException("Module unavailable after navigation."));
        await Task.WhenAll(render, dispose);
        await interop.DisposeAsync();
        Assert.IsNull(component.GetTestReference());
    }

    private sealed class TestComponent : ChartComponent
    {
        public TestComponent(ChartJsInterop interop)
        {
            ChartJsInterop = interop;
            ChartJsConfig = new ChartJsConfig { Type = ChartType.bar };
        }

        public void Initialize() => OnInitialized();
        public Task RenderAsync() => OnAfterRenderAsync(true);
    }

    private sealed class FakeRuntime : IJSRuntime
    {
        public FakeModule Module { get; init; } = new();
        public Exception? ImportFailure { get; init; }
        public Task<IJSObjectReference>? PendingImport { get; init; }
        public int ImportCalls { get; private set; }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public async ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Assert.AreEqual("import", identifier);
            ImportCalls++;
            if (ImportFailure is not null) throw ImportFailure;
            var module = PendingImport is null ? Module : await PendingImport;
            return (TValue)(object)module;
        }
    }

    private sealed class FakeModule : IJSObjectReference
    {
        public Exception? InitFailure { get; init; }
        public Exception? DisposeChartFailure { get; init; }
        public Exception? DisposeModuleFailure { get; init; }
        public int DisposeChartCalls { get; private set; }
        public string? DefaultsJson { get; private set; }
        public object?[]? SetDataArgs { get; private set; }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            if (identifier == "initChart")
            {
                DefaultsJson = (string?)args![5];
                return InitFailure is null
                    ? ValueTask.FromResult((TValue)(object)new ChartJsInitResult { Success = false })
                    : ValueTask.FromException<TValue>(InitFailure);
            }
            if (identifier == "setData")
            {
                SetDataArgs = args;
                return ValueTask.FromResult(default(TValue)!);
            }
            Assert.AreEqual("disposeChart", identifier);
            DisposeChartCalls++;
            return DisposeChartFailure is null
                ? ValueTask.FromResult(default(TValue)!)
                : ValueTask.FromException<TValue>(DisposeChartFailure);
        }

        public ValueTask DisposeAsync() => DisposeModuleFailure is null
            ? ValueTask.CompletedTask : ValueTask.FromException(DisposeModuleFailure);
    }
}
