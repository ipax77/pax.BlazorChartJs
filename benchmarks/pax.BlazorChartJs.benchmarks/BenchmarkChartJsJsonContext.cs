using System.Text.Json.Serialization;
using pax.BlazorChartJs;

namespace pax.BlazorChartJs.Benchmarks;

// Compare the benchmark's combined generation modes with production's metadata-only context.
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    GenerationMode = JsonSourceGenerationMode.Metadata | JsonSourceGenerationMode.Serialization
)]
[JsonSerializable(typeof(ChartJsConfig))]
internal sealed partial class BenchmarkChartJsJsonContext : JsonSerializerContext
{
}
