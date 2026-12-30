using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using pax.BlazorChartJs.BlazorLegend;

namespace pax.BlazorChartJs;

/// <summary>Shared lifecycle and interactions for HTML legends bound to a chart config.</summary>
public class LegendComponentBase : ComponentBase, IAsyncDisposable
{
    private LegendBinding? binding;
    private enum HighlightSource { Pointer, Focus, External }

    // Most recent source wins. Leaving it restores the previous input, if still active.
    private readonly List<(HighlightSource Source, string Key)> highlights = new(3);
    private string? ActiveKey => highlights.Count == 0 ? null : highlights[^1].Key;
    private string? chartKey;
    private string? appliedKey;

    [Parameter, EditorRequired]
    public ChartJsConfig ChartJsConfig { get; set; } = default!;

    /// <summary>Optional explicit reference retained for existing custom legends.</summary>
    [Parameter]
    public ChartComponent? ChartComponent { get; set; }

    /// <summary>Run the Chart.js legend click handler before OnItemClick.</summary>
    [Parameter]
    public bool ToggleOnClick { get; set; } = true;

    /// <summary>Activate chart elements on pointer entry or keyboard focus.</summary>
    [Parameter]
    public bool HighlightOnHover { get; set; } = true;

    /// <summary>Highlight the corresponding HTML item when the canvas is hovered.</summary>
    [Parameter]
    public bool HighlightFromChart { get; set; } = true;

    [Parameter]
    public EventCallback<ChartJsLegendItem> OnItemClick { get; set; }

    [Parameter]
    public EventCallback<ChartJsLegendItem> OnItemHover { get; set; }

    [Parameter]
    public EventCallback<ChartJsLegendItem> OnItemLeave { get; set; }

#pragma warning disable CA1002 // Existing public API
    public virtual List<ChartJsLegendItem> LegendItems { get; private set; } = [];
#pragma warning restore CA1002

    public virtual int? HoverItemIndex { get; private set; }

    private ChartComponent? Chart => binding?.Chart ?? ChartComponent;

    protected override async Task OnParametersSetAsync()
    {
        if (binding != ChartJsConfig.Legends)
        {
            if (binding != null)
            {
                await binding.UnsubscribeAsync(this).ConfigureAwait(true);
            }
            binding = ChartJsConfig.Legends;
            ReceiveLegend([], null);
        }
        if (!HighlightFromChart)
        {
            chartKey = null;
        }
        await binding.SubscribeAsync(this).ConfigureAwait(true);
    }

    internal void ReceiveLegend(ChartJsLegendItem[]? items, string? activeKey)
    {
        chartKey = activeKey;
        if (items != null)
        {
            LegendItems = [.. items];
            highlights.RemoveAll(input => !LegendItems.Exists(item => item.Key == input.Key));
            if (appliedKey != null && !LegendItems.Exists(item => item.Key == appliedKey))
            {
                // The plugin already cleared the removed dataset. Restore any remaining input after render.
                appliedKey = null;
            }
            var hovered = ActiveKey == null ? null : LegendItems.Find(item => item.Key == ActiveKey);
            HoverItemIndex = hovered == null ? null : GetItemIndex(hovered);
        }
        StateHasChanged();
    }

    /// <summary>True for an item hovered or focused in HTML or active on the chart.</summary>
    public bool IsHighlighted(ChartJsLegendItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Key == (chartKey ?? ActiveKey);
    }

    /// <summary>Optional manual refresh. Chart updates refresh bound legends automatically.</summary>
    public virtual async Task UpdateLegend()
    {
        if (Chart is { } chart)
        {
            var items = await chart.GetLegendItems().ConfigureAwait(false);
            await InvokeAsync(() =>
            {
                if (Chart == chart)
                {
                    ReceiveLegend([.. items], chartKey);
                }
            }).ConfigureAwait(false);
        }
    }

    public virtual async Task HandleLegendItemClick(MouseEventArgs e, ChartJsLegendItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        // A pointer click focuses the button before click fires. Keep native focus for
        // tabbing, but let pointer leave clear the highlight. Keyboard clicks have detail 0.
        if (e is { Detail: > 0 })
        {
            await HandleLegendFocusAsync(item, false).ConfigureAwait(true);
        }

        if (Chart is { } chart && ToggleOnClick)
        {
            await chart.LegendInteractionAsync(item.Key, "click").ConfigureAwait(true);
        }
        await OnItemClick.InvokeAsync(LegendItems.Find(current => current.Key == item.Key) ?? item).ConfigureAwait(true);
    }

    /// <summary>Highlight a dataset by its stable ID without raising pointer callbacks.
    /// A missing or filtered ID clears the external highlight.</summary>
    public Task HighlightDatasetAsync(string datasetId)
    {
        ArgumentException.ThrowIfNullOrEmpty(datasetId);
        var item = LegendItems.Find(candidate => candidate.DatasetId == datasetId);
        return SetHighlightAsync(HighlightSource.External, item);
    }

    /// <summary>Release the external highlight, preserving any pointer or keyboard highlight.</summary>
    public Task ClearHighlightAsync() => SetHighlightAsync(HighlightSource.External, null);

    public virtual Task HandleLegendItemHover(MouseEventArgs e, ChartJsLegendItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return SetHighlightAsync(HighlightSource.Pointer, item);
    }

    public virtual Task HandleLegendItemLeave(MouseEventArgs e, ChartJsLegendItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return SetHighlightAsync(HighlightSource.Pointer, null, item.Key);
    }

    protected Task HandleLegendFocusAsync(ChartJsLegendItem item, bool focused)
    {
        ArgumentNullException.ThrowIfNull(item);
        return SetHighlightAsync(HighlightSource.Focus, focused ? item : null, item.Key);
    }

    private async Task SetHighlightAsync(HighlightSource source, ChartJsLegendItem? item, string? leavingKey = null)
    {
        var previous = ActiveKey;
        int index = highlights.FindIndex(input => input.Source == source);
        if (item == null && (index < 0 || (leavingKey != null && highlights[index].Key != leavingKey)))
        {
            return;
        }
        if (index >= 0)
        {
            highlights.RemoveAt(index);
        }
        if (item != null)
        {
            highlights.Add((source, item.Key));
        }

        var next = ActiveKey;
        bool external = source == HighlightSource.External;
        bool changed = previous != next || (item != null && chartKey != null);
        if (!changed)
        {
            await SyncHighlightAsync(pointerEvent: false).ConfigureAwait(true);
            return;
        }

        chartKey = null;
        var target = next == null ? null : LegendItems.Find(candidate => candidate.Key == next);
        HoverItemIndex = target == null ? null : GetItemIndex(target);
        var interaction = SyncHighlightAsync(pointerEvent: !external && HighlightOnHover);
        StateHasChanged();
        await interaction.ConfigureAwait(true);

        if (!external)
        {
            if (item == null && LegendItems.Find(candidate => candidate.Key == leavingKey) is { } left)
            {
                await OnItemLeave.InvokeAsync(left).ConfigureAwait(true);
            }
            if (target != null)
            {
                await OnItemHover.InvokeAsync(target).ConfigureAwait(true);
            }
        }
    }

    protected override Task OnAfterRenderAsync(bool firstRender) => SyncHighlightAsync(pointerEvent: false).AsTask();

    private ValueTask SyncHighlightAsync(bool pointerEvent)
    {
        // Explicit requests also work when automatic pointer highlighting is disabled.
        string? key = HighlightOnHover
            ? ActiveKey
            : highlights.Find(input => input.Source == HighlightSource.External).Key;
        if (key == appliedKey || Chart is not { } chart)
        {
            return ValueTask.CompletedTask;
        }

        var previous = appliedKey;
        appliedKey = key;
        return key != null
            ? chart.LegendInteractionAsync(key, pointerEvent ? "hover" : "highlight")
            : chart.LegendInteractionAsync(previous!, pointerEvent ? "leave" : "clear");
    }

    private static int GetItemIndex(ChartJsLegendItem item) => item.HasDatasetIndex ? item.DatasetIndex : item.Index;

    public virtual async ValueTask DisposeAsync()
    {
        if (binding != null)
        {
            await binding.UnsubscribeAsync(this).ConfigureAwait(false);
            binding = null;
        }
        GC.SuppressFinalize(this);
    }
}
