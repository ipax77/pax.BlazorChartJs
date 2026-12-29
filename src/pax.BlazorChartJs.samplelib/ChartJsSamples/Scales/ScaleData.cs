namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scales;

internal static class ScaleData
{
    internal const int DataCount = 7;
    internal const int PositiveMin = 0;
    internal const int PositiveMax = 100;
    internal const int LogMin = 1;
    internal const int LogMax = 1000000;

    internal const string Red = "rgb(255, 99, 132)";
    internal const string RedTransparent = "rgba(255, 99, 132, 0.5)";
    internal const string Orange = "rgb(255, 159, 64)";
    internal const string OrangeTransparent = "rgba(255, 159, 64, 0.5)";
    internal const string Yellow = "rgb(255, 205, 86)";
    internal const string Green = "rgb(75, 192, 192)";
    internal const string GreenTransparent = "rgba(75, 192, 192, 0.5)";
    internal const string Blue = "rgb(54, 162, 235)";
    internal const string BlueTransparent = "rgba(54, 162, 235, 0.5)";
    internal const string Purple = "rgb(153, 102, 255)";
    internal const string PurpleTransparent = "rgba(153, 102, 255, 0.5)";
    internal const string Grey = "rgb(201, 203, 207)";

    internal static readonly string[] MonthLabels =
    [
        "January",
        "February",
        "March",
        "April",
        "May",
        "June",
        "July",
        "August",
        "September",
        "October",
        "November",
        "December",
    ];

    internal static readonly string[] ColorPalette = [Red, Orange, Yellow, Green, Blue, Purple, Grey];
    internal static readonly string[] TransparentColorPalette = [RedTransparent, OrangeTransparent, "rgba(255, 205, 86, 0.5)", GreenTransparent, BlueTransparent, PurpleTransparent, "rgba(201, 203, 207, 0.5)"];
    internal static readonly DateOnly TimeStart = new(2021, 11, 6);

    internal static ChartJsConfig CreateLineChart(string title, IList<ChartJsDataset> datasets, ChartJsOptionsScales scales)
    {
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Labels = CreateMonthLabels(DataCount),
                Datasets = datasets,
            },
            Options = new ChartJsOptions
            {
                Responsive = true,
                Plugins = new Plugins
                {
                    Title = new Title { Display = true, Text = title },
                },
                Scales = scales,
            },
        };
    }

    internal static LineDataset CreateLineDataset(
        string label,
        string borderColor,
        string backgroundColor,
        IList<object> data,
        string? yAxisId = null,
        ChartType? type = null)
    {
        return new LineDataset
        {
            Type = type,
            Label = label,
            Data = data,
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
            YAxisID = yAxisId,
        };
    }

    internal static BarDataset CreateBarDataset(string label, string borderColor, string backgroundColor, IList<object> data)
    {
        return new BarDataset
        {
            Type = ChartType.bar,
            Label = label,
            Data = data,
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
        };
    }

    internal static List<object> RandomNumbers(int count, int min, int max)
    {
        List<object> data = new(count);
        for (var i = 0; i < count; i++)
        {
            data.Add(Random.Shared.Next(min, max + 1));
        }

        return data;
    }

    internal static List<object> TimePointData(IReadOnlyList<int> values)
    {
        return TimePointData(values, [0, 5, 7, 15]);
    }

    internal static List<object> TimePointData(IReadOnlyList<int> values, IReadOnlyList<int> dayOffsets)
    {
        List<object> data = new(Math.Min(values.Count, dayOffsets.Count));
        var pointCount = Math.Min(values.Count, dayOffsets.Count);
        for (var i = 0; i < pointCount; i++)
        {
            data.Add(new { x = GetDateLabel(dayOffsets[i]), y = values[i] });
        }

        return data;
    }

    internal static List<string> CreateMonthLabels(int count)
    {
        List<string> labels = new(count);
        for (var i = 0; i < count; i++)
        {
            labels.Add(GetMonthLabel(i));
        }

        return labels;
    }

    internal static List<string> CreateDateLabels(int count)
    {
        List<string> labels = new(count);
        for (var i = 0; i < count; i++)
        {
            labels.Add(GetDateLabel(i));
        }

        return labels;
    }

    internal static string GetMonthLabel(int index)
    {
        return MonthLabels[index % MonthLabels.Length];
    }

    internal static string GetDateLabel(int dayOffset)
    {
        return TimeStart.AddDays(dayOffset).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
    }
}
