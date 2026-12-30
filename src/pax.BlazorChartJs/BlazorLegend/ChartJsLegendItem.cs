namespace pax.BlazorChartJs.BlazorLegend;

public record ChartJsLegendItem
{
    /// <summary>Stable identity for the rendered button and Chart.js interaction target.</summary>
    public string Key { get; init; } = String.Empty;
    /// <summary>Stable dataset ID, or null for a slice or a dataset without an ID.</summary>
    public string? DatasetId { get; init; }
    /// <summary>Number of entries in the dataset's data array, or null for a non-dataset item.</summary>
    public int? DataCount { get; init; }
    public bool HasDatasetIndex { get; init; }
    public bool HasIndex { get; init; }
    public double? BorderRadiusPixels { get; init; }
    public string? Text { get; init; }
    public string? FillStyle { get; init; }
    public string? FontColor { get; init; }
    public bool Hidden { get; set; }
    public string? LineCap { get; init; }
#pragma warning disable CA1002 // Do not expose generic lists
    public List<double>? LineDash { get; init; }
#pragma warning restore CA1002 // Do not expose generic lists
    public double LineDashOffset { get; init; }
    public string? LineJoin { get; init; }
    public double LineWidth { get; init; }
    public string? PointStyle { get; init; }
    public double? Rotation { get; init; }
    public string? StrokeStyle { get; init; }
    public int Index { get; init; }
    public int DatasetIndex { get; init; }
    public string? TextAlign { get; init; }
    public bool? Borderradius { get; init; }
}
