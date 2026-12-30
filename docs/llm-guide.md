# Using pax.BlazorChartJs

This guide is for coding agents and developers adding charts to an application. For work on the library itself, read [AGENTS.md](https://github.com/ipax77/pax.BlazorChartJs/blob/main/AGENTS.md).

The current source targets .NET 10 and wraps Chart.js 4.x. The examples use the 0.9.4 API, including the error-boundary behavior introduced in 0.9.2. Check the application's installed package version before using newer APIs. This package is `pax.BlazorChartJs`, not `ChartJs.Blazor` or another wrapper. Prefer these examples and the matching source/tag over remembered APIs from other packages.

## Install and configure

```shell
dotnet add package pax.BlazorChartJs
```

In `Program.cs`, before building the host (the URL shown is the library default):

```csharp
using pax.BlazorChartJs;

builder.Services.AddChartJs(options =>
{
    options.ChartJsLocation = "https://cdn.jsdelivr.net/npm/chart.js@4/dist/chart.umd.min.js";
});
```

The library targets the latest Chart.js **4.x** release. The `@4` URL above follows the latest release within that major version; it does not pin a specific minor or patch version. The README's tested-version entry records a test run, not a required or default Chart.js version.

The library loads its isolated interop module and Chart.js; no global wrapper script tag is needed. You can use `builder.Services.AddChartJs()` to accept the default `@4` UMD URL without configuring it explicitly. Local script URLs are supported too; account for the app's base path.

Charts require browser interactivity. A standalone WASM app is already interactive. In a Blazor Web App, enable an interactive render mode in the host and use it on the page or an ancestor. For example, a server page can declare `@rendermode InteractiveServer` with `@using static Microsoft.AspNetCore.Components.Web.RenderMode`. Static SSR alone cannot render a chart. Register `AddChartJs` in every host that renders the component; Interactive Auto typically needs registration in both server and client projects. JS initialization happens after interactive rendering, not during prerendering.

## Complete chart with value and legend/options updates

Use this as a Razor component in an interactive app. It needs no CSS framework. Both buttons wait for initialization; the legend button demonstrates the complete options initializer and update notification.

```razor
@using pax.BlazorChartJs

<button type="button" @onclick="UpdateValues" disabled="@(!ready)">Update values</button>
<button type="button" @onclick="ToggleLegend" disabled="@(!ready)">@(legendVisible ? "Hide legend" : "Show legend")</button>
<div style="position: relative; max-width: 600px;">
    <ChartComponent ChartJsConfig="config" OnEventTriggered="ChartEvent" />
</div>

@code {
    private bool ready;
    private bool legendVisible = true;
    private readonly ChartJsConfig config = new()
    {
        Type = ChartType.bar,
        Data = new ChartJsData
        {
            Labels = ["Jan", "Feb", "Mar"],
            Datasets = [new BarDataset { Id = "sales", Label = "Sales", Data = [1, 2, 3] }]
        },
        Options = new ChartJsOptions
        {
            Plugins = new Plugins
            {
                Legend = new Legend { Display = true }
            }
        }
    };

    private void ChartEvent(ChartJsEvent chartEvent)
    {
        if (chartEvent is ChartJsInitEvent)
        {
            ready = true;
        }
    }

    private void UpdateValues()
    {
        if (!ready) return;
        config.UpdateDatasetsDataSmooth(new Dictionary<string, IList<object>>
        {
            ["sales"] = new List<object> { 4, 5, 6 }
        });
    }

    private void ToggleLegend()
    {
        if (!ready) return;
        legendVisible = !legendVisible;
        config.Options!.Plugins!.Legend!.Display = legendVisible;
        config.UpdateChartOptions();
    }
}
```

`Options`, `Plugins`, and `Legend` are nullable; this example explicitly creates all three, so the handler can use `!`. `Legend.Display` is a `bool?`; the separate `legendVisible` field gives this example an explicit initial state. Changing `Display` alone does not update the browser: call `UpdateChartOptions()` afterward. Keep the existing config and chart instance.

The executable [README sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/ReadmeChartComp.razor) demonstrates the same readiness and value-update pattern.

## Choose an update operation

Keep one `ChartJsConfig` instance per mounted chart. Property mutations alone do not send updates to Chart.js. Wait for `ChartJsInitEvent` before calling helpers; `ready` is application state, not a library property. To replace the config instance, recreate the component, for example `<ChartComponent @key="config" ChartJsConfig="config" />`.

| Task | API / behavior |
| --- | --- |
| Replace labels | `config.SetLabels(IList<string> labels)` |
| Replace values by stable dataset id | `config.UpdateDatasetsDataSmooth(IReadOnlyDictionary<string, IList<object>> dataByDatasetId)` |
| Replace data and optional colors/labels | `config.SetData(Dictionary<ChartJsDataset, SetDataObject> datas, IList<string>? labels = null)` |
| Add, update, remove, reorder datasets together | `config.SetDatasetsSmooth(datasets, labels: ..., updateOptions: ..., updateAnimation: ...)` |
| Apply changed options | Mutate `config.Options`, then call `config.UpdateChartOptions()` |
| Full rebuild | `config.ReinitializeChart()`; emits a fresh init event on success |
| Large Y/XY data | `ChartJsBinaryPayload.FromY` / `FromXY`, then `config.SetDatasetBinaryData(...)` |

Config helpers return `void`: they update the C# model and notify the component, but do not await browser completion. Do not `await` them. Argument validation can throw synchronously; browser failures are handled by the component's error boundary. Do not rely on a `try/catch` around a config helper to catch asynchronous JS errors.

Dataset data is `IList<object>` because Chart.js accepts scalar and point-shaped data. `Data = [1, 2, 3]` is valid; a `List<double>` cannot be assigned directly to `IList<object>`. Dataset ids identify datasets during updates; preserve ids across replacements. Chart enum values are lowercase (`ChartType.bar`, `ChartType.line`). Use explicit `new Font { ... }` for font options wrapped by `IndexableOption<Font>`; target-typed `new()` creates the wrapper instead.

## JavaScript callbacks and C# events

For synchronous Chart.js callbacks, create `wwwroot/chartJsCallbacks.js` in your app:

```javascript
export const chartJsCallbacks = {
    formatCurrency(value) { return '$' + value; }
};
```

Set `options.ChartJsCallbacksModuleLocation = "/chartJsCallbacks.js"` in `AddChartJs` for an app hosted at the origin root. For a subpath deployment use an absolute URL including the app base path (in WASM, `builder.HostEnvironment.BaseAddress + "chartJsCallbacks.js"`). Avoid `./chartJsCallbacks.js`: imports resolve relative to the library's interop module, not the page. Then assign `ChartJsFunction.FromName("formatCurrency")` to a supported option, for example `new LinearAxisTick { Callback = ChartJsFunction.FromName("formatCurrency") }`. Names are flat exported registry keys, not dotted paths or JavaScript expressions. C# delegates and raw JS strings cannot replace these callbacks.

For C# notifications, use `OnEventTriggered` and enable the appropriate option flag, such as `config.Options.Plugins.Legend.OnClickEvent = true`. Only initialization notifications are enabled by default. See the [events sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/EventsComp.razor) and [callback sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/EventcallbackChartComp.razor).

## HTML legends

`HtmlLegend` requires v0.9.4 or later. In an interactive component, share one config with the chart. Set `Legend.Display = false` to hide the canvas legend. Leave the Chart.js legend plugin enabled. Include the host's generated `{AssemblyName}.styles.css` for the default component styles.

```razor
@using pax.BlazorChartJs

<div style="position: relative; width: min(100%, 560px); aspect-ratio: 1">
    <ChartComponent ChartJsConfig="config" />
</div>
<HtmlLegend ChartJsConfig="config" Horizontal="true" AriaLabel="Pie slices">
    <ItemTemplate Context="item">
        <span aria-hidden="true" style="color: @item.StrokeStyle">●</span>
        @item.Text
    </ItemTemplate>
</HtmlLegend>

@code {
    private readonly ChartJsConfig config = new()
    {
        Type = ChartType.pie,
        Data = new ChartJsData
        {
            Labels = ["Red", "Blue"],
            Datasets = [new PieDataset
            {
                Data = [12, 19],
                BackgroundColor = new IndexableOption<string>(new List<string> { "pink", "lightblue" }),
                BorderColor = new IndexableOption<string>(new List<string> { "crimson", "royalblue" }),
                HoverOffset = new IndexableOption<double>(12)
            }]
        },
        Options = new ChartJsOptions
        {
            Layout = new ChartJsLayout { Padding = 12 },
            Plugins = new Plugins { Legend = new Legend { Display = false } }
        }
    };
}
```

Omit `ItemTemplate` for the built-in swatch and label. Use text or other non-interactive content with an accessible name inside the template. The component supplies a button per item, an `aria-pressed` visibility state, and focus and keyboard handling. The default layout is vertical. `Horizontal="true"` wraps items into rows. `Class` adds CSS classes to the group.

| Parameter | Default behavior |
| --- | --- |
| `ToggleOnClick` | `true` runs the configured Chart.js legend click handler, including custom handlers. |
| `HighlightOnHover` | `true` activates a dataset or the corresponding visible slices on hover or focus and clears them on leave or blur. |
| `HighlightFromChart` | `true` highlights the button for the first active chart element. This works independently of `OnHoverEvent`. |
| `OnItemClick`, `OnItemHover`, `OnItemLeave` | Optional Blazor callbacks receive a `pax.BlazorChartJs.BlazorLegend.ChartJsLegendItem`. They also run when the corresponding default behavior is off. |

Use `ToggleOnClick="false"` with `OnItemClick` to replace the click action. Similarly, disable `HighlightOnHover` to handle hover and leave yourself. With default actions enabled, Chart.js legend callbacks receive the processed item and a synthetic event with null native event and canvas coordinates. Avoid toggling visibility a second time in a Blazor callback.

The processed legend follows Chart.js label generation, filtering, sorting and reversal. Check `HasDatasetIndex` and `HasIndex` before using `DatasetIndex` and `Index`. Zero is valid for both. Dataset targets take precedence for mixed custom items. Pie, doughnut and polar area defaults use data indices. `BorderRadiusPixels` carries a numeric radius. Canvas-only gradients, patterns and image point styles have no CSS string equivalent.

### Highlight a dataset from another control

Give each dataset a unique, stable `Id`. In the [bubble sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/HtmlLegendBubbleChartComp.razor), the table and chart share station IDs. A row can highlight a dataset even if two labels match or the datasets change order.

```razor
<HtmlLegend @ref="legend" ChartJsConfig="config" AriaLabel="Stations">
    <ItemTemplate Context="item">@item.Text <strong>@item.DataCount</strong></ItemTemplate>
</HtmlLegend>
<button type="button" @onmouseenter="HighlightNorth" @onmouseleave="Clear"
        @onfocus="HighlightNorth" @onblur="Clear">North</button>

@code {
    private HtmlLegend legend = null!;
    private Task HighlightNorth() => legend.HighlightDatasetAsync("north");
    private Task Clear() => legend.ClearHighlightAsync();
}
```

Use this with a mounted chart whose config contains a dataset with `Id = "north"`. `DatasetId` and `DataCount` are nullable. The count is the number of entries in the dataset's data array, including hidden points. Default slice items have neither field.

Pointer hover, keyboard focus and external requests are tracked separately. The latest input takes precedence. Clicking with a pointer leaves the button focused for tabbing, but moving away clears its hover highlight. Clearing an external request restores the remaining hover or focus. Missing or filtered IDs clear the external request. Hidden datasets stay hidden. Programmatic calls work with `HighlightOnHover="false"` and do not fire pointer callbacks. When every bound legend sets `HighlightFromChart="false"`, canvas hover changes stay in JavaScript. Dataset updates still reach the legends.

Set these CSS custom properties on a wrapper or on the legend's `Class` to adjust the default styles.

```css
.compact-legend {
    --pax-legend-gap: .125rem;
    --pax-legend-item-gap: .375rem;
    --pax-legend-item-padding: .25rem;
    --pax-legend-swatch-width: 1rem;
    --pax-legend-swatch-height: .75rem;
}
```

**Migrating custom markup.** Existing subclasses of `LegendComponentBase` can keep their virtual handlers, `ChartComponent` parameter and `UpdateLegend()`. The shared config now handles initialization and updates automatically. Remove manual refreshes, call the base lifecycle methods if overridden, and use `IsHighlighted(item)` to reflect both hover directions. Keep `ChartJsInitEvent` for other code that needs a live chart.

## Errors and recovery

Wrap a chart in `Microsoft.AspNetCore.Components.Web.ErrorBoundary`. On Server/Auto, put the boundary **inside the interactive subtree**; a boundary that only renders statically cannot handle interactive failures. Initial-render failures reach normal Blazor error handling. Config-driven update failures are forwarded through `DispatchExceptionAsync`, retaining the original exception. Without a boundary, normal unhandled-error behavior applies and a Server circuit can terminate.

Expected `JSDisconnectedException` failures during component-managed initialization, updates, and cleanup are ignored. Existing cancellation and teardown handling remains in place. There is no automatic replay of missed updates or reinitialization after reconnection; applications should resynchronize when required. Component methods you explicitly await, such as `ResizeChart`, still expose errors to their caller.

To recover from a genuine error, correct the cause and recreate the chart and its boundary with a new key. The [error-handling sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/ErrorHandlingChartComp.razor) demonstrates this with an independent healthy chart. Its detailed error display is for diagnostics; production apps should log details and show a friendly message.

Script-loading failures may require reloading the app after fixing the URL or network problem: the isolated interop module import is cached for the service scope, and Chart.js loading is also cached. Recreating a component does not reset those caches.

| Symptom | Check |
| --- | --- |
| Canvas never initializes | Interactive render mode, `AddChartJs` registration, browser console, network requests for `/_content/` and Chart.js, container dimensions |
| Unknown callback, with option path | Callback module URL, exported `chartJsCallbacks` object, exact function name |
| Values stay unchanged | Init event received, correct dataset id, update helper called after changing the model |
| Time chart fails | Register the required date adapter; see the time-chart example |
| Server disconnected | Treat loss of the circuit separately from an invalid chart config; inspect server logs as well as browser errors |

## Task-to-example index

| Task | Executable source / guide |
| --- | --- |
| Minimal chart and updates | [ReadmeChartComp](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/ReadmeChartComp.razor), [Updating Charts](https://github.com/ipax77/pax.BlazorChartJs/wiki/Updating-Charts) |
| Time axes and date adapter | [TimesChartComp](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/TimesChartComp.razor) |
| Custom plugins | [CustomPluginComp](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/CustomPluginComp.razor) |
| HTML legends | [HtmlLegendChartComp](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/HtmlLegendChartComp.razor), [Pie slice highlighting and visibility](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/HtmlLegendPieChartComp.razor) |
| Tooltip callbacks | [TooltipCallbacksChartComp](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/TooltipCallbacksChartComp.razor) |
| Binary and large-data updates | [Large Data Updates](https://github.com/ipax77/pax.BlazorChartJs/wiki/Large-Data-Updates) |
| Error boundaries | [Live diagnostic sample](https://ipax77.github.io/pax.BlazorChartJs/chart-errors) |

Check C# type definitions for wrapper property names and accepted types. [Chart.js documentation](https://www.chartjs.org/docs/latest/) explains underlying behavior but is not a C# API reference. Do not assume JavaScript option objects translate one-to-one into C# initializers.
