using System.Text.Json.Serialization;

namespace pax.BlazorChartJs;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    GenerationMode = JsonSourceGenerationMode.Metadata,
    Converters = new[]
    {
        typeof(JsonStringEnumConverter<ChartType>),
        typeof(JsonStringEnumConverter<ChartJsEventType>),
        typeof(JsonStringEnumConverter<ChartJsEventSource>),
        typeof(IndexableOptionStringConverter),
        typeof(IndexableOptionDoubleConverter),
        typeof(IndexableOptionIntConverter),
        typeof(IndexableOptionBoolConverter),
        typeof(IndexableOptionObjectConverter),
        typeof(IndexableOptionFontConverter),
        typeof(PaddingJsonConverter),
        typeof(StringOrDoubleValueConverter),
        typeof(ChartJsRuntimeTypeConverter<ChartJsDataset>),
        typeof(ChartJsRuntimeTypeConverter<ChartJsAxis>),
        typeof(ChartJsRuntimeTypeConverter<ChartJsAxisTick>)
    }
)]

// This context defines all *built-in* ChartJs types known at compile-time.
[JsonSerializable(typeof(ChartJsConfig))]
[JsonSerializable(typeof(ChartJsDataset))]
[JsonSerializable(typeof(ChartJsDatasetTooltip))]
[JsonSerializable(typeof(ChartJsAxis))]
[JsonSerializable(typeof(ChartJsAxisTick))]
[JsonSerializable(typeof(ChartJsScalePosition))]
// Indexable converters serialize these interfaces directly, outside the model graph.
[JsonSerializable(typeof(IList<string>))]
[JsonSerializable(typeof(IList<double>))]
[JsonSerializable(typeof(IList<int>))]
[JsonSerializable(typeof(IList<bool>))]
[JsonSerializable(typeof(IList<object>))]
[JsonSerializable(typeof(IList<Font>))]
[JsonSerializable(typeof(IndexableOption<string>))]
[JsonSerializable(typeof(IndexableOption<double>))]
[JsonSerializable(typeof(IndexableOption<int>))]
[JsonSerializable(typeof(IndexableOption<bool>))]
[JsonSerializable(typeof(IndexableOption<object>))]
[JsonSerializable(typeof(IndexableOption<Font>))]
[JsonSerializable(typeof(StringOrDoubleValue))]
[JsonSerializable(typeof(ChartJsOptions))]
[JsonSerializable(typeof(ChartJsCoreOptions))]
[JsonSerializable(typeof(ChartJsDefaultsOptions))]
[JsonSerializable(typeof(ChartJsOptionsDatasets))]
[JsonSerializable(typeof(ChartJsElementsOptions))]
[JsonSerializable(typeof(ChartJsBarElementOptions))]
[JsonSerializable(typeof(ChartJsLineElementOptions))]
[JsonSerializable(typeof(ChartJsPointElementOptions))]
[JsonSerializable(typeof(ChartJsArcElementOptions))]
[JsonSerializable(typeof(ChartJsSetupOptions))]
[JsonSerializable(typeof(Plugins))]
[JsonSerializable(typeof(FillerOptions))]
[JsonSerializable(typeof(BlazorLegend.ChartJsLegendItem[]))]
[JsonSerializable(typeof(HtmlLegendOptions))]
[JsonSerializable(typeof(ChartJsData))]
[JsonSerializable(typeof(AddDataObject))]
[JsonSerializable(typeof(SetDataObject))]
[JsonSerializable(typeof(Dictionary<string, SetDataObject>))]
[JsonSerializable(typeof(CartesianAxisTick))]
[JsonSerializable(typeof(ChartJsFunction))]

// Datasets
[JsonSerializable(typeof(IList<ChartJsDataset>))]
[JsonSerializable(typeof(DataPoint))]
[JsonSerializable(typeof(BubbleDataPoint))]
[JsonSerializable(typeof(ChartJsPoint))]
[JsonSerializable(typeof(BarDataset))]
[JsonSerializable(typeof(BubbleDataset))]
[JsonSerializable(typeof(LineDataset))]
[JsonSerializable(typeof(ChartJsFillOptions))]
[JsonSerializable(typeof(ChartJsFillTarget))]
[JsonSerializable(typeof(PieDataset))]
[JsonSerializable(typeof(DoughnutDataset))]
[JsonSerializable(typeof(PolarAreaDataset))]
[JsonSerializable(typeof(RadarDataset))]
[JsonSerializable(typeof(ScatterDataset))]

// Axis
[JsonSerializable(typeof(ChartJsGrid))]
[JsonSerializable(typeof(ChartJsAxisBorder))]
[JsonSerializable(typeof(AngleLines))]
[JsonSerializable(typeof(CartesianAxis))]
[JsonSerializable(typeof(TimeCartesianAxis))]
[JsonSerializable(typeof(TimeCartesianAxisTicks))]
[JsonSerializable(typeof(TimeCartesianAxisTime))]
[JsonSerializable(typeof(TimeSeriesAxis))]
[JsonSerializable(typeof(LinearAxis))]
[JsonSerializable(typeof(LinearAxisTick))]
[JsonSerializable(typeof(LinearRadialAxis))]
[JsonSerializable(typeof(PointLabels))]

// Options
[JsonSerializable(typeof(Animation))]
[JsonSerializable(typeof(Animations))]
[JsonSerializable(typeof(ChartJsLayout))]
[JsonSerializable(typeof(ChartJsOptionsScales))]
[JsonSerializable(typeof(Font))]
[JsonSerializable(typeof(Interactions))]
[JsonSerializable(typeof(Labels))]
[JsonSerializable(typeof(Legend))]
[JsonSerializable(typeof(Padding))]
[JsonSerializable(typeof(Title))]
[JsonSerializable(typeof(Tooltip))]
[JsonSerializable(typeof(TooltipCallbacks))]

// Plugins
[JsonSerializable(typeof(ArbitraryLineConfig))]
[JsonSerializable(typeof(BarAvatarConfig))]
[JsonSerializable(typeof(DataLabelsConfig))]
[JsonSerializable(typeof(DecimationConfig))]

// Enums
[JsonSerializable(typeof(ChartType))]
[JsonSerializable(typeof(ChartJsEventType))]
[JsonSerializable(typeof(ChartJsEventSource))]

// Common values stored in object-typed data, transitions and scriptable options.
[JsonSerializable(typeof(object))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(byte))]
[JsonSerializable(typeof(sbyte))]
[JsonSerializable(typeof(short))]
[JsonSerializable(typeof(ushort))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(uint))]
[JsonSerializable(typeof(long))]
[JsonSerializable(typeof(ulong))]
[JsonSerializable(typeof(float))]
[JsonSerializable(typeof(double))]
[JsonSerializable(typeof(decimal))]
[JsonSerializable(typeof(DateTime))]
[JsonSerializable(typeof(DateTimeOffset))]
[JsonSerializable(typeof(DateOnly))]
[JsonSerializable(typeof(System.Text.Json.JsonElement))]
[JsonSerializable(typeof(Dictionary<string, object>))]
[JsonSerializable(typeof(int[]))]
[JsonSerializable(typeof(double[]))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(object[]))]
[JsonSerializable(typeof(List<int>))]
[JsonSerializable(typeof(List<double>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(List<object>))]

internal sealed partial class ChartJsJsonContext : JsonSerializerContext;
