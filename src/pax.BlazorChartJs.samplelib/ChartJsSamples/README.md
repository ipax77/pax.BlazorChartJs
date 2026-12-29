# Adding a Chart.js sample

Start with [TitleAlignmentSample.razor](Title/TitleAlignmentSample.razor) and [its code-behind](Title/TitleAlignmentSample.razor.cs). The Razor file places the chart and controls. The code-behind owns one chart configuration, its actions and its code tabs. The [layout](ChartJsDocsSampleLayout.razor) displays the two languages side by side.

## Connect the chart

1. Add a component in the appropriate family folder. Use a unique sample ID within that family. Pass the same `ChartJsConfig` instance to the chart and the tabs. Create data once during initialization.
2. Set only options the example needs. Explicit values such as `false`, `0` and `"center"` matter. The [value writer](SampleValueWriter.cs) reads the assigned model, skips null properties and omits internal identifiers. It never reads the defaults Chart.js resolves in the browser.
3. Add buttons with `CreateAction`. Mutate the existing configuration and use the smallest applicable update method. For example, title alignment sets `Config.Options!.Plugins!.Title!.Align` and calls `Config.UpdateChartOptions()`.
4. Register the URL and title in [SampleCatalog](../../pax.BlazorChartJs.wasmtest/Components/SampleCatalog.cs) and wire the component into the family’s route selector. Keep section defaults in the catalog. Check the [gallery pages](../../pax.BlazorChartJs.wasmtest/Components/Pages) for the route pattern.

## Choose code tabs

Put the most useful tab first. The layout calls only the selected tab’s renderer. Each renderer returns a `SampleCode` pair. A control click refreshes the current tab and preserves the reader’s selection.

- **Update** shows a relevant operation before the first click and the most recent action afterwards. For a single option, use `SampleCode.Option` with the C# path, JavaScript path and current value. For several data actions, see [Vertical Bar](BarCharts/ChartJsBarVerticalSample.razor.cs) and `LatestAction`.
- **Config** shows the current configuration with a reference to `data`. A reader can combine the data declaration from Setup with this initializer.
- **Setup** uses `SampleTab.Setup(Config)` for live labels and small datasets. For large inputs, show the generator. [Data Decimation](Advanced/ChartJsAdvancedDataDecimationSample.razor.cs) also illustrates transferring points after chart initialization.
- Include extra code only where it helps. [Custom Tooltip Content](Tooltips/TooltipContentSample.razor.cs) shows a callback module and needs no Update tab. A sample with special registration or drawing code can define its own `SampleTab`.

## Verify the example

Add a route case and behavior checks in [ChartJsSamplesTests](../../../tests/pax.BlazorChartJs.pwtests/ChartJsSamplesTests.cs). Check the chart state and both snippets before and after a click. Check that selecting another tab keeps the chart and data intact. Follow [the browser test instructions](../../../tests/README.md) and run the gallery category explicitly from the repository root.

```powershell
dotnet build src/pax.BlazorChartJs.wasmtest/pax.BlazorChartJs.wasmtest.csproj
dotnet test tests/pax.BlazorChartJs.pwtests/pax.BlazorChartJs.pwtests.csproj -- NUnit.Where="cat == FullSamples"
```
