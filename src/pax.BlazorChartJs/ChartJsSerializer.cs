using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace pax.BlazorChartJs;

internal readonly record struct SerializedChartJsPayload(string? Json, bool HasChartJsFunctions);

internal static class ChartJsSerializer
{
    private static readonly ConcurrentDictionary<Type, PropertyInfo> OptionsProperties = new();
    internal static JsonSerializerOptions Options { get; } = CreateOptions();

    internal static SerializedChartJsPayload SerializeConfig(ChartJsConfig config)
        => Serialize<object>(config);

    internal static SerializedChartJsPayload SerializeOptions(ChartJsConfig config)
    {
        // Custom plugin configs can hide Options with a more specific property.
        var type = config.GetType();
        var options = type == typeof(ChartJsConfig)
            ? config.Options
            : OptionsProperties.GetOrAdd(type, FindOptionsProperty).GetValue(config);
        return options is null ? default : Serialize(options);
    }

    private static PropertyInfo FindOptionsProperty(Type type)
    {
        for (var current = type; current != null; current = current.BaseType)
        {
            var property = current.GetProperty(nameof(ChartJsConfig.Options),
                BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance);
            if (property != null)
            {
                return property;
            }
        }

        throw new InvalidOperationException($"Missing Options property on {type}.");
    }

    internal static SerializedChartJsPayload Serialize<T>(T value)
    {
        var json = JsonSerializer.Serialize(value, Options.GetTypeInfo(typeof(T)));
        return new(json, ContainsChartJsFunctionMarker(json));
    }

    internal static bool ContainsChartJsFunctionMarker(string json)
        => json.Contains("\"__chartJsFunction\"", StringComparison.Ordinal);

    internal static void WriteFunction(Utf8JsonWriter writer, ChartJsFunction? value)
    {
        var function = value ?? throw new InvalidOperationException("Function value is null.");
        writer.WriteStartObject();
        writer.WriteString("__chartJsFunction", function.Name);
        writer.WriteEndObject();
    }

    // Omit the active base converter when writing its concrete value, which can
    // itself be an exact ChartJsDataset, ChartJsAxis or ChartJsAxisTick.
    internal static JsonSerializerOptions CreateOptions(Type? omitConverterFor = null)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters =
            {
                new JsonStringEnumConverter<ChartType>(),
                new JsonStringEnumConverter<ChartJsEventType>(),
                new JsonStringEnumConverter<ChartJsEventSource>(),
                new IndexableOptionStringConverter(),
                new IndexableOptionDoubleConverter(),
                new IndexableOptionIntConverter(),
                new IndexableOptionBoolConverter(),
                new IndexableOptionObjectConverter(),
                new IndexableOptionFontConverter(),
                new PaddingJsonConverter(),
                new StringOrDoubleValueConverter()
            }
        };

        if (omitConverterFor != typeof(ChartJsDataset))
        {
            // Historically custom enums inside dataset lists use numeric values.
            options.Converters.Add(new JsonStringEnumConverter());
            options.Converters.Add(new ChartJsRuntimeTypeConverter<ChartJsDataset>());
        }
        if (omitConverterFor != typeof(ChartJsAxis))
        {
            options.Converters.Add(new ChartJsRuntimeTypeConverter<ChartJsAxis>());
        }
        if (omitConverterFor != typeof(ChartJsAxisTick))
        {
            options.Converters.Add(new ChartJsRuntimeTypeConverter<ChartJsAxisTick>());
        }

        options.MakeReadOnly(populateMissingResolver: true);
        return options;
    }
}
