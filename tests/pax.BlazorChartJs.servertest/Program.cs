using Microsoft.AspNetCore.Components.Server.Circuits;
using pax.BlazorChartJs;
using pax.BlazorChartJs.servertest;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
builder.Services.AddRazorComponents().AddInteractiveServerComponents(options =>
{
    options.JSInteropDefaultCallTimeout = TimeSpan.FromSeconds(1);
    options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromSeconds(30);
});
builder.Services.AddChartJs(options =>
    options.ChartJsCallbacksModuleLocation = "/_content/pax.BlazorChartJs.samplelib/chartJsCallbacks.js");
builder.Services.AddSingleton<CircuitObservations>();
builder.Services.AddScoped<DisconnectProbe>();
builder.Services.AddScoped<CircuitHandler>(services => services.GetRequiredService<DisconnectProbe>());
var app = builder.Build();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapGet("/health", () => "ready");
// Test-only observation endpoint: the host is launched on loopback by Playwright.
app.MapGet("/observations/{id}", (string id, CircuitObservations observations) =>
    observations.States.TryGetValue(id, out var state) ? Results.Ok(state) : Results.NotFound());
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
