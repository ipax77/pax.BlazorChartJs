using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using pax.BlazorChartJs.BlazorLegend;

namespace pax.BlazorChartJs;

/// <summary>Shared lifecycle and interactions for HTML legends bound to a chart config.</summary>
public class LegendComponentBase : ComponentBase, IAsyncDisposable
{
    private LegendBinding? binding;
    private string? hoverKey;
    private string? chartKey;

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
                await binding.UnsubscribeAsync(ReceiveLegend).ConfigureAwait(true);
            }
            binding = ChartJsConfig.Legends;
            ReceiveLegend([], null);
            await binding.SubscribeAsync(ReceiveLegend).ConfigureAwait(true);
        }
    }

    private void ReceiveLegend(ChartJsLegendItem[]? items, string? activeKey)
    {
        chartKey = activeKey;
        if (items != null)
        {
            LegendItems = [.. items];
            var hovered = hoverKey == null ? null : LegendItems.Find(item => item.Key == hoverKey);
            hoverKey = hovered?.Key;
            HoverItemIndex = hovered == null ? null : GetItemIndex(hovered);
        }
        StateHasChanged();
    }

    /// <summary>True for an item hovered or focused in HTML or active on the chart.</summary>
    public bool IsHighlighted(ChartJsLegendItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Key == hoverKey || (HighlightFromChart && item.Key == chartKey);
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
        if (Chart is { } chart && ToggleOnClick)
        {
            await chart.LegendInteractionAsync(item.Key, "click").ConfigureAwait(true);
        }
        await OnItemClick.InvokeAsync(LegendItems.Find(current => current.Key == item.Key) ?? item).ConfigureAwait(true);
    }

    public virtual async Task HandleLegendItemHover(MouseEventArgs e, ChartJsLegendItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (hoverKey == item.Key)
        {
            return;
        }

        hoverKey = item.Key;
        HoverItemIndex = GetItemIndex(item);
        if (Chart is { } chart && HighlightOnHover)
        {
            await chart.LegendInteractionAsync(item.Key, "hover").ConfigureAwait(true);
        }
        await OnItemHover.InvokeAsync(item).ConfigureAwait(true);
    }

    public virtual async Task HandleLegendItemLeave(MouseEventArgs e, ChartJsLegendItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (hoverKey != item.Key)
        {
            return;
        }

        hoverKey = null;
        HoverItemIndex = null;
        if (Chart is { } chart && HighlightOnHover)
        {
            await chart.LegendInteractionAsync(item.Key, "leave").ConfigureAwait(true);
        }
        await OnItemLeave.InvokeAsync(item).ConfigureAwait(true);
    }

    private static int GetItemIndex(ChartJsLegendItem item) => item.HasDatasetIndex ? item.DatasetIndex : item.Index;

    public virtual async ValueTask DisposeAsync()
    {
        if (binding != null)
        {
            await binding.UnsubscribeAsync(ReceiveLegend).ConfigureAwait(false);
            binding = null;
        }
        GC.SuppressFinalize(this);
    }
}
