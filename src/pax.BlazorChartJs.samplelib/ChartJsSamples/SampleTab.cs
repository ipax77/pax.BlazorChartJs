namespace pax.BlazorChartJs.samplelib.ChartJsSamples;

/// <summary>First tab opens initially. Only the visible pair of snippets is evaluated.</summary>
public sealed record SampleTab(string Id, string Label, Func<SampleCode> Render)
{
    internal static SampleTab Config(ChartJsConfig config) =>
        new("config", "Config", () => SampleCode.Config(config.Type, config.Options));

    internal static SampleTab Setup(ChartJsConfig config) => new("setup", "Setup", () => SampleCode.Data(config));

    internal static SampleTab Update(Func<SampleCode> render) => new("update", "Update", render);
}
