using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples;

public abstract class ChartJsDocsBaseComponent : ComponentBase
{
    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    protected string ActiveCodeTab { get; private set; } = string.Empty;

    protected string? LatestAction { get; private set; }

    private bool highlightPending = true;

    protected Task SelectCodeTab(string codeTab)
    {
        if (!string.IsNullOrWhiteSpace(codeTab) && !string.Equals(ActiveCodeTab, codeTab, StringComparison.Ordinal))
        {
            ActiveCodeTab = codeTab;
            QueueCodeHighlight();
        }

        return Task.CompletedTask;
    }

    protected ChartJsDocsAction CreateAction(string id, string name, Action handler)
    {
        return new ChartJsDocsAction(id, name, EventCallback.Factory.Create(this, () =>
        {
            LatestAction = id;
            handler();
            QueueCodeHighlight();
        }));
    }

    protected ChartJsDocsAction CreateAction(string id, string name, Func<Task> handler)
    {
        return new ChartJsDocsAction(id, name, EventCallback.Factory.Create(this, async () =>
        {
            await handler();
            LatestAction = id;
            QueueCodeHighlight();
        }));
    }

    protected void QueueCodeHighlight()
    {
        highlightPending = true;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender || highlightPending)
        {
            highlightPending = false;
            await JSRuntime.InvokeVoidAsync("highlightCode").ConfigureAwait(false);
        }
    }
}
