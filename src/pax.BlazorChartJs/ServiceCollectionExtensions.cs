using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

namespace pax.BlazorChartJs;

/// <summary>
/// ServiceCollectionExtensions
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers scoped chart interop and optional script locations, callback module, and defaults.
    /// Register in each host that renders charts, including the client for Interactive Auto.
    /// </summary>
    public static IServiceCollection AddChartJs(this IServiceCollection services,
                        Action<ChartJsSetupOptions> setupAction = default!)
    {
        if (setupAction != null)
        {
            _ = services.Configure(setupAction);
        }

        return services.AddScoped<ChartJsInterop, ChartJsInterop>();
    }


}

public record ChartJsSetupOptions
{
    /// <summary>
    /// Chart.js JavaScript location (defaults to the latest 4.x UMD bundle on cdn.jsdelivr.net).
    /// It can also be a local path to wwwroot folder e.g. "/_content/myrazorclasslib/js/chart.umd.min.js".
    /// </summary>
    public string ChartJsLocation { get; set; } = "https://cdn.jsdelivr.net/npm/chart.js@4/dist/chart.umd.min.js";
    /// <summary>
    /// chartjs-plugin-datalabels.js location (default cdn.jsdelivr.net)
    /// The plugin will only be loaded if it is set in the chart options.
    /// It can also be a local path to wwwroot folder e.g. "/_content/myrazorclasslib/js/chartjs-plugin-annotation.min.js".
    /// </summary>
    public string ChartJsPluginDatalabelsLocation { get; set; } = "https://cdn.jsdelivr.net/npm/chartjs-plugin-datalabels@2";

    /// <summary>
    /// JavaScript module location exporting a chartJsCallbacks object for no-eval callback resolution.
    /// </summary>
    public string? ChartJsCallbacksModuleLocation { get; set; }

    /// <summary>
    /// Global Chart.js defaults applied to Chart.defaults after Chart.js is loaded.
    /// </summary>
    [JsonIgnore]
    public ChartJsDefaultsOptions? Defaults { get; set; }
}
