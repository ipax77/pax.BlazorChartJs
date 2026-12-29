using System.Text.Json.Serialization;
using pax.BlazorChartJs;

namespace pax.BlazorChartJs.Benchmarks;

// Keep metadata-heavy source generation in the non-packable benchmark assembly.
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    GenerationMode = JsonSourceGenerationMode.Metadata | JsonSourceGenerationMode.Serialization
)]
[JsonSerializable(typeof(ChartJsConfig))]
internal sealed partial class BenchmarkChartJsJsonContext : JsonSerializerContext
{
}
