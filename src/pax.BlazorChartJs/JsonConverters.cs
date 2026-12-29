
using System.Text.Json;
using System.Text.Json.Serialization;

namespace pax.BlazorChartJs;

internal abstract class IndexableOptionConverter<T> : JsonConverter<IndexableOption<T>>
{
    public override IndexableOption<T>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => throw new NotSupportedException("Chart configuration serialization is write-only.");

    public override void Write(Utf8JsonWriter writer, IndexableOption<T> value, JsonSerializerOptions options)
    {
        switch (value.Kind)
        {
            case IndexableOptionKind.SingleValue:
                WriteSingle(writer, value.SingleValue ?? throw new InvalidOperationException("Single value is null."), options);
                break;
            case IndexableOptionKind.Indexed:
                var values = value.IndexedValues ?? throw new InvalidOperationException("Indexed values are null.");
                JsonSerializer.Serialize(writer, values, options.GetTypeInfo(typeof(IList<T>)));
                break;
            case IndexableOptionKind.Function:
                ChartJsSerializer.WriteFunction(writer, value.FunctionValue);
                break;
            default:
                throw new InvalidOperationException($"Unsupported {nameof(IndexableOptionKind)}: {value.Kind}.");
        }
    }

    protected abstract void WriteSingle(Utf8JsonWriter writer, T value, JsonSerializerOptions options);
}

internal sealed class IndexableOptionStringConverter : IndexableOptionConverter<string>
{
    protected override void WriteSingle(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        => writer.WriteStringValue(value);
}

internal sealed class IndexableOptionDoubleConverter : IndexableOptionConverter<double>
{
    protected override void WriteSingle(Utf8JsonWriter writer, double value, JsonSerializerOptions options)
        => writer.WriteNumberValue(value);
}

internal sealed class IndexableOptionIntConverter : IndexableOptionConverter<int>
{
    protected override void WriteSingle(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
        => writer.WriteNumberValue(value);
}

internal sealed class IndexableOptionBoolConverter : IndexableOptionConverter<bool>
{
    protected override void WriteSingle(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        => writer.WriteBooleanValue(value);
}

internal sealed class IndexableOptionFontConverter : IndexableOptionConverter<Font>
{
    protected override void WriteSingle(Utf8JsonWriter writer, Font value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value, options.GetTypeInfo(typeof(Font)));
}

internal sealed class IndexableOptionObjectConverter : IndexableOptionConverter<object>
{
    protected override void WriteSingle(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value, options.GetTypeInfo(value.GetType()));
}

internal sealed class StringOrDoubleValueConverter : JsonConverter<StringOrDoubleValue>
{
    public override StringOrDoubleValue? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        throw new NotSupportedException("Chart configuration serialization is write-only.");
    }

    public override void Write(Utf8JsonWriter writer, StringOrDoubleValue value, JsonSerializerOptions options)
    {
        if (value.StringValue is string text)
        {
            writer.WriteStringValue(text);
        }
        else if (value.DoubleValue is double number)
        {
            writer.WriteNumberValue(number);
        }
        else
        {
            throw new JsonException("Missing string or numeric value.");
        }
    }
}

internal sealed class PaddingJsonConverter : JsonConverter<Padding>
{
    public override Padding? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        throw new NotSupportedException("Chart configuration serialization is write-only.");
    }

    public override void Write(Utf8JsonWriter writer, Padding value, JsonSerializerOptions options)
    {
        switch (value.Kind)
        {
            case PaddingKind.Number:
                writer.WriteNumberValue(value.NumericValue ?? throw new InvalidOperationException("Numeric padding value is null."));
                break;

            case PaddingKind.Function:
                ChartJsSerializer.WriteFunction(writer, value.FunctionValue);
                break;

            case PaddingKind.Object:
                WriteObject(writer, value);
                break;

            default:
                throw new InvalidOperationException($"Unsupported {nameof(PaddingKind)}: {value.Kind}.");
        }
    }

    private static void WriteObject(Utf8JsonWriter writer, Padding value)
    {
        writer.WriteStartObject();
        WriteNumber(writer, "left", value.Left);
        WriteNumber(writer, "top", value.Top);
        WriteNumber(writer, "right", value.Right);
        WriteNumber(writer, "bottom", value.Bottom);
        WriteNumber(writer, "x", value.X);
        WriteNumber(writer, "y", value.Y);
        WriteNumber(writer, "z", value.Z);
        writer.WriteEndObject();
    }

    private static void WriteNumber(Utf8JsonWriter writer, string propertyName, double? value)
    {
        if (value.HasValue)
        {
            writer.WriteNumber(propertyName, value.Value);
        }
    }
}

internal sealed class ChartJsRuntimeTypeConverter<T> : JsonConverter<T> where T : class
{
    // The generated context constructs these converters while initializing its own
    // default options. Wait until the first write before copying those options.
    private static readonly Lazy<JsonSerializerOptions> WriteOptions = new(() => ChartJsSerializer.CreateOptions(typeof(T)));

    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => throw new NotSupportedException("Chart configuration serialization is write-only.");

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value, WriteOptions.Value.GetTypeInfo(value.GetType()));
}
