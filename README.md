![Nuget](https://img.shields.io/nuget/v/pax.BlazorChartJs)
[![Playwright Tests](https://github.com/ipax77/pax.BlazorChartJs/actions/workflows/pwtests.yml/badge.svg)](https://github.com/ipax77/pax.BlazorChartJs/actions/workflows/pwtests.yml) [TestPage](https://ipax77.github.io/pax.BlazorChartJs/)

# pax.BlazorChartJs

`pax.BlazorChartJs` is a Blazor wrapper for [Chart.js](https://github.com/chartjs/Chart.js). It renders charts from typed .NET configuration models through a reusable `ChartComponent` and a JavaScript isolation module.

## Compatibility

Release | Chart.js | Tested Chart.js
---|---|---
&gt;= 0.5.0 | **4.x** | 4.6.4

The library targets the latest Chart.js 4.x release. The tested version above records a test run, not a required or default version. The default `chart.js@4/dist/chart.umd.min.js` CDN URL follows the latest 4.x release and loads the UMD bundle.

## Highlights

- Typed chart configuration models for common Chart.js charts, datasets, scales, plugins, callbacks, and scriptable/indexable options.
- A Blazor `ChartComponent` that owns chart lifecycle, event forwarding, image capture, resizing, visibility, and legend helpers.
- Targeted chart updates for labels, data, datasets, and options, including one batched smooth dataset synchronization path.
- Registered JavaScript callbacks referenced from C# through `ChartJsFunction` instead of raw JavaScript in serialized chart configs.
- App-wide Chart.js defaults through `AddChartJs(...)` and per-chart options when a project needs shared styling or callbacks.
- Browser-tested sample pages that show runnable charts together with the C# and JavaScript needed for the Chart.js sample behavior.

## New in v0.9

- `ChartJsFunction` and callback module support for tooltip, legend, tick, datalabel, dataset, padding, and other scriptable option paths.
- Expanded typed coverage for Chart.js core options, element options, dataset defaults, tooltip callbacks, decimation, and remaining v4.5.1 option gaps.
- `ChartJsSetupOptions.Defaults`, `ChartJsDefaultsOptions`, and `ChartJsOptionsDatasets` for app-wide `Chart.defaults` configuration.
- `ChartJsConfig.SetDatasetsSmooth(...)` to add, update, remove, reorder, and optionally relabel datasets in one smooth update.
- `ChartJsConfig.SetDatasetBinaryData(...)` and `ChartJsBinaryPayload` helpers for large Y and XY dataset updates without JSON-serializing the data arrays.
- A Chart.js sample gallery with official sample sections, sample actions, visible C#/JavaScript code, and Playwright coverage.

## Samples

Start with the live [TestPage](https://ipax77.github.io/pax.BlazorChartJs/) or the reusable [sample library](https://github.com/ipax77/pax.BlazorChartJs/tree/main/src/pax.BlazorChartJs.samplelib).

The Chart.js sample gallery mirrors the official sample set as runnable Blazor components. It covers bar, line, area, other chart types, scales, scale options, legends, titles, subtitles, tooltips, scriptable options, animations, advanced samples, and plugin samples. Library-specific demos cover events, HTML legends, datalabels, callback modules, plugin registration, update flows, and multiple-chart scenarios.

See [Adding a Chart.js sample](src/pax.BlazorChartJs.samplelib/ChartJsSamples/README.md) for the component structure and how to keep C# and JavaScript examples in sync with the chart.

## Installation

**Using a coding agent?** Give it the [consumer guide](https://github.com/ipax77/pax.BlazorChartJs/blob/main/docs/llm-guide.md): "Read this guide, check my installed package version, and use its examples when adding charts." It covers interactive rendering, exact update APIs, callbacks, and troubleshooting. [llms.txt](https://github.com/ipax77/pax.BlazorChartJs/blob/main/llms.txt) indexes the documentation. Both files are also included as passive documentation in the NuGet package; agents do not necessarily discover them automatically.

```powershell
dotnet add package pax.BlazorChartJs
```

Program.cs:
```csharp
    builder.Services.AddChartJs(options =>
    {
        // default
        options.ChartJsLocation = "https://cdn.jsdelivr.net/npm/chart.js@4/dist/chart.umd.min.js";
        options.ChartJsPluginDatalabelsLocation = "https://cdn.jsdelivr.net/npm/chartjs-plugin-datalabels@2";
    });
```
If you want to serve Chart.js locally, you can provide your own URLs:
```csharp
    builder.Services.AddChartJs(options =>
    {
        var version = "4.5.1";
        options.ChartJsLocation = $"/_content/dsstats.weblib/js/chart.umd.min.js?v={version}";
        options.ChartJsPluginDatalabelsLocation = "/_content/dsstats.weblib/js/chartjs-plugin-datalabels.min.js";
    });
```

The wrapper uses [Blazor JavaScript isolation](https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet?view=aspnetcore-10.0#javascript-isolation-in-javascript-modules), so consumers do not need to add a global interop script to the page and the module does not pollute the global JavaScript namespace.

## Minimal chart

```razor
@using pax.BlazorChartJs

<div class="chart-container w-75">
    <ChartComponent ChartJsConfig="chartJsConfig" />
</div>

@code {
    private readonly ChartJsConfig chartJsConfig = new()
    {
        Type = ChartType.bar,
        Data = new ChartJsData()
        {
            Labels = ["Jan", "Feb", "Mar"],
            Datasets =
            [
                new BarDataset()
                {
                    Label = "Dataset 1",
                    Data = [1, 2, 3]
                }
            ]
        }
    };
}
```

See the sample [minimal chart](https://ipax77.github.io/pax.BlazorChartJs/minchart) for a complete component and the rest of the sample library for chart-type examples.

## Updates and performance

Prefer targeted updates when an existing chart can be changed safely:

- `ChartJsConfig.SetLabels(...)`
- `ChartJsConfig.AddData(...)` and `ChartJsConfig.SetData(...)`
- `ChartJsConfig.AddDatasetSmooth(...)` and `ChartJsConfig.SetDatasetsSmooth(...)`
- `ChartJsConfig.UpdateChartOptions()` for options-only changes
- `ChartJsConfig.ReinitializeChart()` when a full chart reinitialization is actually needed

`SetDatasetsSmooth(...)` adds, updates, removes, and reorders datasets by id in one smooth chart update. Optional labels and current options can be applied in the same pass:

```csharp
chartJsConfig.Options ??= new ChartJsOptions();
chartJsConfig.Options.Responsive = false;

chartJsConfig.SetDatasetsSmooth(
    datasets:
    [
        new BarDataset
        {
            Id = "dataset-2",
            Label = "Dataset 2",
            Data = [ 4, 5, 6 ]
        },
        new BarDataset
        {
            Id = "dataset-1",
            Label = "Dataset 1",
            Data = [ 3, 2, 1 ]
        }
    ],
    labels: ["Apr", "May", "Jun"],
    updateOptions: true);
```

### Binary dataset updates

Use `ChartJsConfig.SetDatasetBinaryData(...)` to update a dataset by id from a packed binary payload without serializing large data arrays as JSON. `ChartJsBinaryPayload` creates compact payloads for common Y and XY layouts:

```csharp
chartJsConfig.SetDatasetBinaryData(
    ChartJsBinaryPayload.FromY("dataset-1", new float[] { 10, 12, 14 }));

var points = new ChartJsPoint[]
{
    new(1, 20),
    new(2, 21),
    new(3, 22)
};

chartJsConfig.SetDatasetBinaryData(
    ChartJsBinaryPayload.FromXY("dataset-2", points));
```

`FromY(...)` accepts `int`, `float`, or `double` spans. `FromXY(...)` accepts `ChartJsPoint` spans or interleaved `double` values. Custom strided binary layouts can still be passed with `ChartJsBinaryDatasetPayload` directly.

## ChartJsFunction callbacks

`ChartJsFunction.FromName(...)` can be used to reference JavaScript callbacks from C# chart configuration without serializing raw JavaScript into the config. Configure a callback module that exports a `chartJsCallbacks` object:

```csharp
builder.Services.AddChartJs(options =>
{
    options.ChartJsCallbacksModuleLocation = $"{builder.HostEnvironment.BaseAddress}_content/pax.BlazorChartJs.samplelib/chartJsCallbacks.js";
});
```

Then reference registered callback names from chart options or datasets:

```csharp
new BarDataset()
{
    Label = "Dataset 1",
    Data = new List<object>() { 1, 2, 3 },
    BackgroundColor = ChartJsFunction.FromName("createRepeatFillPattern")
}

new Legend()
{
    Labels = new Labels()
    {
        Filter = ChartJsFunction.FromName("showLegendItem")
    }
}

new LinearAxisTick()
{
    Callback = ChartJsFunction.FromName("formatCurrency")
}
```

Callback names are validated and resolved from the configured module, which avoids raw JavaScript serialization in the chart config. See the full [ChartJsFunction callback sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/EventcallbackChartComp.razor).

## Global defaults

Beyond script locations and callback modules, `AddChartJs(...)` can configure app-wide Chart.js defaults.

```csharp
builder.Services.AddChartJs(options =>
{
    options.ChartJsCallbacksModuleLocation = $"{builder.HostEnvironment.BaseAddress}_content/my-app/chartJsCallbacks.js";

    options.Defaults = new ChartJsDefaultsOptions()
    {
        Color = "#1f2937",
        BorderColor = "#d1d5db",
        Font = new Font
        {
            Family = "Inter, system-ui, sans-serif",
            Size = 12
        },
        Datasets = new ChartJsOptionsDatasets()
        {
            Bar = new
            {
                barPercentage = 0.8,
                categoryPercentage = 0.9
            },
            Line = new
            {
                tension = 0.25
            }
        },
        OnClick = ChartJsFunction.FromName("globalChartClick")
    };
});
```

`Defaults` maps to `Chart.defaults` and is applied after Chart.js is loaded and before the first chart is constructed. Per-chart `ChartJsConfig.Options` still override the global defaults. `ChartJsFunction` values in defaults use the same callback registry configured by `ChartJsCallbacksModuleLocation`.

## Chart events

Several chart events are available. By default only the init event is emitted; enable the others in `ChartJsConfig.Options`. See the [events sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/EventsComp.razor).

- click
- hover
- leave
- progress
- complete
- resize

## HTML legends

Pass the same config instance to the chart and its legend. Set `Options.Plugins.Legend.Display = false` in the config to hide the canvas legend. Keep the Chart.js legend plugin enabled so it can build the labels.

```razor
@using pax.BlazorChartJs

<HtmlLegend ChartJsConfig="chartJsConfig" AriaLabel="Teams" />
<div style="position: relative; max-width: 720px">
    <ChartComponent ChartJsConfig="chartJsConfig" />
</div>
```

The legend follows chart updates, including filtered, sorted and reversed labels. Hover or focus a button to highlight its dataset or slice. Press Enter or Space to toggle visibility. Hovering the chart highlights the corresponding button.

The [bubble sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/HtmlLegendBubbleChartComp.razor) connects an external table using `HighlightDatasetAsync(id)` and `ClearHighlightAsync()`. Templates can read `item.DatasetId` and `item.DataCount`. Set CSS variables such as `--pax-legend-item-padding` on a parent to adjust spacing.

The [line sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/HtmlLegendChartComp.razor) demonstrates callbacks and custom click behavior. The [pie sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/HtmlLegendPieChartComp.razor) uses a horizontal layout with an `ItemTemplate`. See the [consumer guide](https://github.com/ipax77/pax.BlazorChartJs/blob/main/docs/llm-guide.md#html-legends) for interaction options and migration from `LegendComponentBase`.

## Supported Plugins

- [chartjs-plugin-datalabels](https://github.com/chartjs/chartjs-plugin-datalabels)
- [ArbitraryLines](https://www.youtube.com/watch?v=7ZZ_XfaJQbM&t=379s) (YouTube)
- Custom plugins through the [custom plugin sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/CustomPluginComp.razor)

## ChartComponent

Several chart functions are available in the ChartComponent, e.g.:

- `ChartComponent.ResizeChart(...)`
- `ChartComponent.GetChartImage(...)`
- `ChartComponent.ToggleDataVisibility(...)`

### Errors and Blazor Server

Wrap charts in an `ErrorBoundary` inside the interactive component tree to handle genuine initialization and config-update failures. Config helpers return before browser work completes; asynchronous failures are delivered through Blazor's error handling. Expected `JSDisconnectedException` failures from component-managed operations remain quiet, including during Server circuit disconnects. Existing cancellation and teardown handling is preserved. Missed updates are not automatically replayed after reconnection.

See the [error-handling sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/ErrorHandlingChartComp.razor) for chart-level boundaries and recovery by correcting the configuration and recreating the chart. These diagnostics are available starting with v0.9.2.

## Contributing

We really like people helping us with the project. Nevertheless, take your time to read our contributing guidelines [here](https://github.com/ipax77/pax.BlazorChartJs/blob/main/CONTRIBUTING.md).

### TypeScript interop

Building the library from source requires Node.js and npm. Use Node.js 22.12+ on the 22.x line, 24.x, or 26+.
`dotnet build` restores npm dependencies when needed and runs the TypeScript compiler to check the interop source and tests.
Run Vitest and regenerate the browser bundle separately.

From the repository root, run these commands to set up and check the TypeScript project.

```powershell
cd src\pax.BlazorChartJs\TypeScript
npm ci
npm run typecheck
npm run test
```

Use `npm run test:watch` to rerun tests as you edit files. Add new tests under `tests/` with the `.test.ts` suffix.
After changing interop code, run `npm run bundle` (or `npm run build`) from the same directory and commit the
generated `../wwwroot/chartJsInterop.js` alongside the source changes.

## Changelog

<details open="open"><summary>v0.9.4</summary>

- Added [`HtmlLegend`](#html-legends) with automatic synchronization, keyboard controls, templates, callbacks and two-way highlighting. Existing `LegendComponentBase` subclasses can use the same synchronization.
- Added programmatic dataset highlighting, live point counts, independent focus and pointer handling, and CSS custom properties. Canvas hover notifications are skipped when all legends opt out.
- HTML legends follow Chart.js label filtering, sorting and reversal. Pie, doughnut and polar area legends highlight and toggle individual slices.
- Built-in chart configurations and updates use source-generated JSON metadata. Custom configurations, derived datasets and anonymous data points continue to use reflection when enabled.
- Chart configs and dataset updates now use compact JSON and avoid intermediate strings for datasets, axes and ticks.
- `SetData(...)` preserves scalar and indexed colors and resolves `ChartJsFunction` colors. See the [callback sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/EventcallbackChartComp.razor).
- A chart can retry global defaults after a serialization failure in the same scope.
- Chart clicks with a stale dataset index now report no matching point. Activating a dataset without data clears the previous selection.
- Updated the TypeScript development dependency and tested with Chart.js 4.6.4. The default CDN URL continues to follow Chart.js 4.x.

</details>

<details><summary>v0.9.3</summary>

- Fixed partial updates in `SetDatasetsBinaryData(...)`. If any dataset is missing or a payload fails to decode, all datasets on the live chart keep their original data.
- Fixed `SetDatasetsSmooth(...)` and `ApplyDatasetChangesSmooth(...)` so an invalid animation leaves the live chart's datasets, labels, and options unchanged. Custom transitions are checked against the proposed options and dataset types, including type changes in mixed charts.
- Tested with Chart.js 4.6.3. The default CDN URL continues to follow Chart.js 4.x.
- Restored asset fingerprinting in the WebAssembly demo and disabled Debug build compression to prevent stale runtime files from causing integrity errors after SDK updates.
- Moved npm tooling into `TypeScript/`, upgraded to TypeScript 7, and added Vitest to CI. New unit and Playwright tests cover rejected dataset updates.
- Redesign github-pages

</details>

<details><summary>v0.9.2</summary>

- Changed the default `ChartJsLocation` from `https://cdn.jsdelivr.net/npm/chart.js` to `https://cdn.jsdelivr.net/npm/chart.js@4/dist/chart.umd.min.js`, following the latest Chart.js 4.x release with an explicit UMD bundle and avoiding automatic upgrades to a new major version.
- **Behavior change:** genuine JavaScript initialization errors now reach Blazor error boundaries instead of being silently ignored. Config-driven update failures are dispatched through the renderer. Without an error boundary, normal unhandled-error behavior applies, including circuit termination on Server.
- Preserved expected Server disconnect, cancellation, and teardown handling. Prerender cleanup no longer imports the JS module, and a failed module import is not reported a second time during cleanup.
- Added a consumer guide and `llms.txt` documentation index, included in the NuGet package and published sample site. Updated `AGENTS.md` with verified setup, test, and diagnostic guidance.
- Added a chart-level error-boundary and recovery sample, plus lifecycle and Interactive Server regression coverage for disconnects, reconnection, and disposal.

</details>

<details><summary>v0.9.1</summary>

>- Added `UpdateAnimation` support for smooth dataset changes. `SetDatasetsSmooth(..., updateAnimation: "addFromLeft")` can now pass validated Chart.js update modes to `chart.update(...)`, including custom transitions and `"none"`. [sample](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/BubbleChartComp.razor)
>- Validated smooth update animation modes in the TypeScript interop. Built-in modes such as `default`, `active`, `hide`, `show`, `reset`, `resize`, and `none` are accepted, while custom modes must exist in chart transitions.
>- Fixed `SetDatasetsSmooth(..., updateOptions: true)` so callback-backed options such as `onClick` are restored as callable JavaScript functions after smooth options replacement, preserving Blazor event bridge callbacks.
>- Animation `onProgress` and `onComplete` callbacks now preserve existing native or custom JavaScript callbacks and also trigger the corresponding Blazor/C# animation events when enabled, matching the behavior of the other chart callbacks.
>- update esbuild to v0.28.1

</details>

<details><summary>v0.9.0</summary>

>- **Breaking change:** font option properties that now support scriptable values use `IndexableOption<Font>` in those contexts. Target-typed `Font = new()` no longer binds there; use `Font = new Font { ... }` or a `ChartJsFunction` callback.
>- Added `ChartJsFunction` to reference registered JavaScript callbacks from C# chart configuration without serializing raw JavaScript.
>- Added callback module configuration and marker revival for chart initialization, option updates, and dataset add/update/set interop calls.
>- Added scriptable callback support for datalabel formatters, axis ticks, tooltip callbacks, legend callbacks, and indexable color options.
>- Expanded `IndexableOption<T>` to support single values, indexed values, and `ChartJsFunction` callback values.
>- Expanded `Padding` to support Chart.js numeric padding, `{x, y}` shorthand padding, and scriptable padding callbacks while preserving existing `Padding?` property types.
>- Added a scriptable padding sample with a sample-only `Latest` label plugin.
>- Hardened callback resolution with flat JavaScript identifier validation and reserved-name checks.
>- Updated sample callback charts to use a shared `chartJsCallbacks.js` callback registry.
>- Completed the Chart.js v4.5.1 option coverage pass with expanded core, element, dataset, tooltip, label, scale, and decimation option support.
>- Added missing global/core Chart.js options to `ChartJsOptions`: `BackgroundColor`, `BorderColor`, `Clip`, `Color`, `Datasets`, `Font`, `Hover`, `HoverBackgroundColor`, `HoverBorderColor`, `Normalized`, `OnClick`, `OnHover`, and `OnResize`.
>- Added `ChartJsSetupOptions.Defaults` / `ChartJsDefaultsOptions` to configure app-wide `Chart.defaults` values through `AddChartJs(...)`.
>- Added `ChartJsOptionsDatasets` for `options.datasets` and `Chart.defaults.datasets` chart-type defaults.
>- Chart.js native `OnClick`, `OnHover`, and `OnResize` callbacks are preserved when the Blazor/C# event bridge flags are enabled.
>- Added `ChartJsConfig.SetDatasetsSmooth(...)` to add, update, remove, and reorder datasets by id in one smooth batched chart update, with optional labels and current options update.
>- Added binary dataset updates through `ChartJsConfig.SetDatasetBinaryData(...)` and compact `ChartJsBinaryPayload` helper factories for large Y and XY data updates.
>- Added the official Chart.js sample gallery as runnable Blazor sample pages with visible C#/JavaScript code, sample actions, and Playwright coverage.

</details>

<details><summary>v0.8.8</summary>

>- Dataset interop calls are ignored safely when the target chart was already disposed.
>- Reduced allocation and lookup work while resolving and disposing Chart.js instances.
>- Refactored library and sample code for .NET 11 analyzer/style guidance.

</details>

<details><summary>v0.8.7</summary>

>- Hardened chart initialization to better handle rapid reinitialization and existing Chart.js instances for the same canvas.
>- Resize events now include browser viewport dimensions via `WindowWidth` and `WindowHeight`.
>- `ChartJsResizeEvent.Width` and `Height` remain chart/container dimensions; use `WindowWidth` and `WindowHeight` for viewport breakpoint logic.
>- `ChartJsInitEvent` now includes initial chart and viewport dimensions via `Width`, `Height`, `WindowWidth`, and `WindowHeight`.
>- Dataset updates now match by dataset id across all chart datasets, including hidden datasets.
>- Update Microsoft.TypeScript.MSBuild to v6.0.3

</details>

<details><summary>v0.8.6</summary>

>- Updated to .NET 10
>- Full JavaScript generation from TypeScript
>- Chart.js v4.5.1 test coverage
>- Improved JSON serialization to be more AOT‑friendly

</details>

<details><summary>v0.8.5</summary>

>- Microsoft.AspNetCore.Components.Web v8.0.*
>- ChartJs v4.4.5 tests
>- Test/Sample projects update to dotnet v8.0.10

</details>

<details><summary>v0.8.4</summary>

>- Microsoft.AspNetCore.Components.Web v8.0.8
>- ChartJs v4.4.4 tests

</details>

<details><summary>v0.8.3</summary>

>- Microsoft.AspNetCore.Components.Web v8.0.2
>- Added ChartJsConfig.UpdateDatasetsSmooth updates the ChartJs dataset(s), instead of replacing.
>- Added BlazorLegendBase that can be used for a [ChartJs Html Legend](https://www.chartjs.org/docs/latest/samples/legend/html.html) - [Sample][https://ipax77.github.io/pax.BlazorChartJs/htmllegendchart]
>- Added ChartComponent.GetLegendItems()
>- Added ChartComponent.IsDatasetVisible(int datasetIndex)
>- Added ChartComponent.SetDatasetPointsActive(int datasetIndex)
>- BarDataset.BarPercentage changed from int? to double?
>- Renamed Layout to ChartJsLayout (CA1724)
>- `IndexableOption` now supports Collection Expressions e.g.
```csharp
    BorderColor = ["rgba(255, 99, 132, 1)", "rgba(54, 162, 235, 1)"],
    BorderWidth = [1, 2]
```
>- ChartJs v4.4.2 Tests
>- Blazor App sample 

</details>

<details><summary>v0.8.2</summary>

>- ChartJs v4.4.1 tests
>- Catching (more) dispose exeptions when switching from SSR to CSR (rendermode auto - AggregateException, JSDisconnectedException)

</details>

<details><summary>v0.8.1</summary>

>- dotnet 8 **Breaking Change**
>- Added missing pie/doughnut dataset options (Cutout, Radius, Animation)
>- The `IndexableOption` now supports implicit operators, allowing a more concise syntax for initialization.

**New Syntax:**
```csharp
BorderColor = new List<string>()
{
    "rgba(255, 99, 132, 1)",
    "rgba(54, 162, 235, 1)"
},
BorderWidth = 1
```

Old Syntax (still possible):
```csharp
BorderColor = new IndexableOption<string>(new List<string>()
{
    "rgba(255, 99, 132, 1)",
    "rgba(54, 162, 235, 1)"
}),
BorderWidth = new IndexableOption<double>(1)
```

</details>

<details><summary>v0.6.3</summary>

>- Reverted Microsoft.TypeScript.MSBuild to v5.2.2
Microsoft.TypeScript.MSBuild v5.3.2 not working for Blazor projects (only working for wasm)

</details>

<details><summary>v0.6.2</summary>

>- Microsoft.AspNetCore.Components.Web upgrade to v6.0.25
>- Added missing pie/doughnut dataset options (Cutout, Radius, Animation)
>- The `IndexableOption` now supports implicit operators, allowing a more concise syntax for initialization.

**New Syntax:**
```csharp
BorderColor = new List<string>()
{
    "rgba(255, 99, 132, 1)",
    "rgba(54, 162, 235, 1)"
},
BorderWidth = 1
```

Old Syntax (still possible):
```csharp
BorderColor = new IndexableOption<string>(new List<string>()
{
    "rgba(255, 99, 132, 1)",
    "rgba(54, 162, 235, 1)"
}),
BorderWidth = new IndexableOption<double>(1)
```

</details>

<details><summary>v0.6.1</summary>

>- ChartJsLabelClickEvent and ChartJsLabelHoverEvent with 'nearest' DatasetLabel and DatasetIndex
>- Microsoft.AspNetCore.Components.Web upgrade to v6.0.21

</details>

<details><summary>v0.6.0</summary>

>- Fix typo for AngleLines in LinearRadialAxis **Breaking Change**

</details>

<details><summary>v0.5.2</summary>

>- Datalabels per dataset contributed by pjvinson
>- ChartJs v4.4.0 tests

</details>

<details><summary>v0.5.1</summary>

>- Marked ChartJsGrid border options as obsolete for v4.x - use ChartJsAxisBorder instead.
>- TimeSeriesAxis Min, Max, SuggestedMin and SuggestedMax are of type ```StringOrDoubleValue```, now.
>- Microsoft.AspNetCore.Components.Web upgrade to v6.0.16
>- ChartJs v4.3.0 tests
>- ChartJs v4.3.1 tests
>- ChartJs v4.3.3 tests

</details>

<details><summary>v0.5.0</summary>

>- **Breaking Changes**
>- Update to [ChartJs v4.x](https://www.chartjs.org/docs/latest/migration/v4-migration.html)
>- Removed ChartJs javascript files - defaults to cdn links, now. Use ``` options.ChartJsLocation = "mychart.js"``` to use a custom/local ChartJs version.
>- Removed chartjs-plugin-labels (you can still register it as [custom plugin](https://github.com/ipax77/pax.BlazorChartJs/blob/main/src/pax.BlazorChartJs.samplelib/CustomPluginComp.razor))
>- Microsoft.AspNetCore.Components.Web upgrade to v6.0.13
>- Added ScaleAxis X1 and Y1 (override ChartJsOptionsScales for other names)
>- ```ChartJsConfig.UpdateChartOptions()``` (will replace ```ChartComponent.UpdateChartOptions```)
>- ```ChartJsConfig.ReinitializeChart()``` (will replace ```ChartComponent.DrawChart```)

</details>

