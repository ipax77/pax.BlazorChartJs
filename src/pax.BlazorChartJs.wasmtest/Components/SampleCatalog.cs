using pax.BlazorChartJs.samplelib.ChartJsSamples.Backlog;

namespace pax.BlazorChartJs.wasmtest.Components;

internal sealed record SampleLink(string Href, string Title, string? ShortTitle = null, string? Description = null)
{
    public string Label => ShortTitle ?? Title;
}

internal sealed record SampleGroup(string Title, SampleLink[] Links);

internal sealed record ChartSection(string Key, string Title, string Topic, string Description, string DefaultId, SampleLink[] Links)
{
    public string Href => $"chartjs-samples/{Key}";
}

internal static class SampleCatalog
{
    public static readonly ChartSection[] Sections =
    [
        new("bar", "Bar Charts", "Chart types", "Vertical, horizontal, floating and stacked bars.", "vertical",
        [
            new("chartjs-samples/bar/border-radius", "Bar Chart Border Radius", "Border Radius"),
            new("chartjs-samples/bar/floating", "Floating Bars", "Floating"),
            new("chartjs-samples/bar/horizontal", "Horizontal Bar Chart", "Horizontal"),
            new("chartjs-samples/bar/stacked", "Stacked Bar Chart", "Stacked"),
            new("chartjs-samples/bar/stacked-groups", "Stacked Bar Chart with Groups", "Stacked Groups"),
            new("chartjs-samples/bar/vertical", "Vertical Bar Chart", "Vertical"),
        ]),
        new("line", "Line Charts", "Chart types", "Interpolation, segments and point styles.", "line",
        [
            new("chartjs-samples/line/interpolation", "Interpolation Modes", "Interpolation"),
            new("chartjs-samples/line/line", "Line Chart", "Line"),
            new("chartjs-samples/line/multi-axis", "Multi Axis Line Chart", "Multi Axis"),
            new("chartjs-samples/line/point-styling", "Point Styling"),
            new("chartjs-samples/line/segments", "Line Segment Styling", "Segments"),
            new("chartjs-samples/line/stepped", "Stepped Line Charts", "Stepped"),
            new("chartjs-samples/line/styling", "Line Styling", "Styling"),
        ]),
        new("area", "Area Charts", "Chart types", "Fill boundaries and stack line or radar charts.", "line-boundaries",
        [
            new("chartjs-samples/area/line-boundaries", "Line Chart Boundaries", "Line Boundaries"),
            new("chartjs-samples/area/line-datasets", "Line Chart Datasets", "Line Datasets"),
            new("chartjs-samples/area/line-drawtime", "Line Chart drawTime", "Line drawTime"),
            new("chartjs-samples/area/line-stacked", "Line Chart Stacked", "Line Stacked"),
            new("chartjs-samples/area/radar-stacked", "Radar Chart Stacked", "Radar Stacked"),
        ]),
        new("other", "Other Charts", "Chart types", "Pie, doughnut, radar, scatter and mixed charts.", "bubble",
        [
            new("chartjs-samples/other/bubble", "Bubble"),
            new("chartjs-samples/other/combo-bar-line", "Combo bar/line"),
            new("chartjs-samples/other/doughnut", "Doughnut"),
            new("chartjs-samples/other/multi-series-pie", "Multi Series Pie"),
            new("chartjs-samples/other/pie", "Pie"),
            new("chartjs-samples/other/polar-area", "Polar area"),
            new("chartjs-samples/other/polar-area-center-labels", "Polar area centered point labels", "Polar centered labels"),
            new("chartjs-samples/other/radar", "Radar"),
            new("chartjs-samples/other/radar-skip-points", "Radar skip points"),
            new("chartjs-samples/other/scatter", "Scatter"),
            new("chartjs-samples/other/scatter-multi-axis", "Scatter - Multi axis", "Scatter multi-axis"),
            new("chartjs-samples/other/stacked-bar-line", "Stacked bar/line"),
        ]),
        new("scales", "Scales", "Configuration", "Linear, logarithmic and time axes.", "linear-min-max",
        [
            new("chartjs-samples/scales/linear-min-max", "Linear Scale - Min-Max", "Linear Min-Max"),
            new("chartjs-samples/scales/linear-min-max-suggested", "Linear Scale - Suggested Min-Max", "Linear Suggested"),
            new("chartjs-samples/scales/linear-step-size", "Linear Scale - Step Size", "Linear Step Size"),
            new("chartjs-samples/scales/log", "Log Scale", "Log"),
            new("chartjs-samples/scales/stacked", "Stacked Linear / Category"),
            new("chartjs-samples/scales/time-line", "Time Scale", "Time"),
            new("chartjs-samples/scales/time-max-span", "Time Scale - Max Span", "Time Max Span"),
            new("chartjs-samples/scales/time-combo", "Time Scale - Combo Chart", "Time Combo"),
        ]),
        new("scale-options", "Scale Options", "Configuration", "Grid lines, ticks and axis positioning.", ChartJsBacklogSamples.ResolveDefaultSample("scale-options"),
        [
            new("chartjs-samples/scale-options/center", "Center Positioning"),
            new("chartjs-samples/scale-options/grid", "Grid Configuration"),
            new("chartjs-samples/scale-options/ticks", "Tick Configuration"),
            new("chartjs-samples/scale-options/titles", "Title Configuration"),
        ]),
        new("legend", "Legend", "Configuration", "Placement, point styles and HTML legends.", ChartJsBacklogSamples.ResolveDefaultSample("legend"),
        [
            new("chartjs-samples/legend/events", "Events"),
            new("chartjs-samples/legend/html", "HTML Legend"),
            new("chartjs-samples/legend/point-style", "Point Style"),
            new("chartjs-samples/legend/position", "Position"),
            new("chartjs-samples/legend/title", "Alignment and Title Position", "Alignment and Title"),
        ]),
        new("title", "Title", "Configuration", "Align the chart title.", ChartJsBacklogSamples.ResolveDefaultSample("title"),
        [
            new("chartjs-samples/title/alignment", "Alignment"),
        ]),
        new("subtitle", "Subtitle", "Configuration", "Add a subtitle to a chart.", ChartJsBacklogSamples.ResolveDefaultSample("subtitle"),
        [
            new("chartjs-samples/subtitle/basic", "Basic"),
        ]),
        new("tooltip", "Tooltip", "Configuration", "Custom content, positioning and interactions.", ChartJsBacklogSamples.ResolveDefaultSample("tooltip"),
        [
            new("chartjs-samples/tooltip/content", "Custom Tooltip Content", "Custom Content"),
            new("chartjs-samples/tooltip/html", "External HTML Tooltip", "External HTML"),
            new("chartjs-samples/tooltip/interactions", "Interaction Modes", "Interactions"),
            new("chartjs-samples/tooltip/point-style", "Point Style"),
            new("chartjs-samples/tooltip/position", "Position"),
        ]),
        new("scriptable", "Scriptable Options", "Customization", "Style data points with functions.", ChartJsBacklogSamples.ResolveDefaultSample("scriptable"),
        [
            new("chartjs-samples/scriptable/bar", "Bar Chart"),
            new("chartjs-samples/scriptable/bubble", "Bubble Chart"),
            new("chartjs-samples/scriptable/line", "Line Chart"),
            new("chartjs-samples/scriptable/pie", "Pie Chart"),
            new("chartjs-samples/scriptable/polar", "Polar Area Chart"),
            new("chartjs-samples/scriptable/radar", "Radar Chart"),
        ]),
        new("animations", "Animations", "Customization", "Delays, loops and progressive lines.", ChartJsBacklogSamples.ResolveDefaultSample("animations"),
        [
            new("chartjs-samples/animations/delay", "Delay"),
            new("chartjs-samples/animations/drop", "Drop"),
            new("chartjs-samples/animations/loop", "Loop"),
            new("chartjs-samples/animations/progressive-line", "Progressive Line"),
            new("chartjs-samples/animations/progressive-line-easing", "Progressive Line With Easing", "Progressive Easing"),
        ]),
        new("plugins", "Plugins", "Customization", "Chart borders, empty states and quadrants.", "chart-area-border",
        [
            new("chartjs-samples/plugins/chart-area-border", "Chart Area Border"),
            new("chartjs-samples/plugins/doughnut-empty-state", "Doughnut Empty State"),
            new("chartjs-samples/plugins/quadrants", "Quadrants"),
        ]),
        new("advanced", "Advanced", "Customization", "Decimation, gradients and custom chart types.", "data-decimation",
        [
            new("chartjs-samples/advanced/data-decimation", "Data Decimation"),
            new("chartjs-samples/advanced/derived-axis-type", "Derived Axis Type"),
            new("chartjs-samples/advanced/derived-chart-type", "Derived Chart Type"),
            new("chartjs-samples/advanced/linear-gradient", "Linear Gradient"),
            new("chartjs-samples/advanced/programmatic-events", "Programmatic Event Triggers", "Programmatic Events"),
            new("chartjs-samples/advanced/progress-bar", "Animation Progress Bar"),
            new("chartjs-samples/advanced/radial-gradient", "Radial Gradient"),
        ]),
    ];

    public static readonly SampleGroup[] Library =
    [
        new("Getting started", [
            new("minchart", "Minimal chart", Description: "Render the README example and randomize its data."),
            new("multiplecharts", "Multiple charts", Description: "Handle several charts on one page."),
        ]),
        new("Chart types", [
            new("barchart", "Bar chart", Description: "Add, remove and randomize datasets."),
            new("linechart", "Line chart", Description: "Change points and datasets."),
            new("bubblechart", "Bubble chart", Description: "Plot points with a variable radius."),
            new("scatterchart", "Scatter chart", Description: "Plot pairs of numeric values."),
            new("stackedchart", "Stacked chart", Description: "Stack multiple datasets."),
            new("multiaxis", "Multi-axis chart", Description: "Combine different scales."),
        ]),
        new("Events & callbacks", [
            new("eventschart", "Chart events", Description: "Handle clicks, hover and resize events."),
            new("callbackchart", "Callbacks", Description: "Connect JavaScript callbacks to a chart."),
            new("tooltipcallbackchart", "Tooltip callbacks", Description: "Customize tooltip text."),
            new("scriptablepaddingchart", "Scriptable padding", Description: "Adapt spacing to the chart width."),
        ]),
        new("Plugins & legends", [
            new("datalabelschart", "Data labels", Description: "Configure datalabels per dataset."),
            new("preloadpluginchart", "Preload a plugin", Description: "Load a plugin before chart creation."),
            new("htmllegendchart", "HTML legend", Description: "Build an interactive external legend."),
            new("htmllegendpiechart", "HTML pie legend", Description: "Toggle slices from a custom legend."),
        ]),
        new("Updates", [
            new("udpatechart", "Update dataset", Description: "Change data on a running chart."),
            new("synergysmoothchart", "Smooth updates", Description: "Animate large dataset changes."),
        ]),
        new("Lifecycle & diagnostics", [
            new("timeschart", "Time chart", Description: "Initialize a time series and change its date range."),
            new("disposechart", "Dispose chart", Description: "Show and dispose chart instances."),
            new("chart-errors", "Error handling", Description: "Recover from failures with Blazor error boundaries."),
        ]),
    ];

    public static readonly SampleGroup[] ChartMenu = Sections.GroupBy(section => section.Topic)
        .Select(group => new SampleGroup(group.Key, group.Select(section => new SampleLink(section.Href, section.Title)).ToArray()))
        .ToArray();

    public static readonly SampleGroup[] AllGroups = Sections
        .Select(section => new SampleGroup(section.Title, section.Links))
        .Concat(Library).ToArray();

    public static string DefaultId(string key) => Sections.Single(section => section.Key == key).DefaultId;

    public static (SampleGroup? Group, string ActiveHref) Resolve(string path)
    {
        var section = Sections.FirstOrDefault(s => path.Equals(s.Href, StringComparison.OrdinalIgnoreCase)
            || path.StartsWith(s.Href + "/", StringComparison.OrdinalIgnoreCase));
        if (section is not null)
        {
            var active = section.Links.FirstOrDefault(link => link.Href == path)?.Href
                ?? $"{section.Href}/{section.DefaultId}";
            return (new SampleGroup(section.Title, section.Links), active);
        }

        var group = Library.FirstOrDefault(g => g.Links.Any(link => link.Href.Equals(path, StringComparison.OrdinalIgnoreCase)));
        return (group, path);
    }
}
