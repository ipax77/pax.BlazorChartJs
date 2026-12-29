namespace pax.BlazorChartJs.samplelib.ChartJsSamples.OtherCharts;

internal static class OtherChartData
{
    internal const int DataCount = 7;
    internal const int SliceCount = 5;
    internal const int PositiveMin = 0;
    internal const int PositiveMax = 100;
    internal const int MixedMin = -100;
    internal const int MixedMax = 100;
    internal const int BubbleMinRadius = 5;
    internal const int BubbleMaxRadius = 15;
    internal const int ScatterRadius = 1;

    internal const string Red = "rgb(255, 99, 132)";
    internal const string RedTransparent = "rgba(255, 99, 132, 0.5)";
    internal const string Orange = "rgb(255, 159, 64)";
    internal const string OrangeTransparent = "rgba(255, 159, 64, 0.5)";
    internal const string Yellow = "rgb(255, 205, 86)";
    internal const string YellowTransparent = "rgba(255, 205, 86, 0.5)";
    internal const string Green = "rgb(75, 192, 192)";
    internal const string GreenTransparent = "rgba(75, 192, 192, 0.5)";
    internal const string Blue = "rgb(54, 162, 235)";
    internal const string BlueTransparent = "rgba(54, 162, 235, 0.5)";
    internal const string Purple = "rgb(153, 102, 255)";
    internal const string PurpleTransparent = "rgba(153, 102, 255, 0.5)";
    internal const string Grey = "rgb(201, 203, 207)";
    internal const string GreyTransparent = "rgba(201, 203, 207, 0.5)";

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

    internal static readonly string[] SliceLabels = ["Red", "Orange", "Yellow", "Green", "Blue"];

    internal static readonly string[] ColorPalette = [Red, Orange, Yellow, Green, Blue, Purple, Grey];

    internal static readonly string[] TransparentColorPalette =
    [
        RedTransparent,
        OrangeTransparent,
        YellowTransparent,
        GreenTransparent,
        BlueTransparent,
        PurpleTransparent,
        GreyTransparent,
    ];

    internal static ChartJsConfig CreateChart(
        ChartType type,
        string title,
        IList<ChartJsDataset> datasets,
        IList<string>? labels = null,
        string? legendPosition = "top",
        ChartJsOptionsScales? scales = null)
    {
        return new ChartJsConfig
        {
            Type = type,
            Data = new ChartJsData
            {
                Labels = labels ?? [],
                Datasets = datasets,
            },
            Options = new ChartJsOptions
            {
                Responsive = true,
                Scales = scales,
                Plugins = new Plugins
                {
                    Legend = legendPosition is null ? null : new Legend { Position = legendPosition },
                    Title = new Title { Display = true, Text = title },
                },
            },
        };
    }

    internal static BarDataset CreateBarDataset(
        string? label,
        string borderColor,
        string backgroundColor,
        IList<object> data,
        string? stack = null,
        int? borderWidth = null,
        ChartType? type = null)
    {
        return new BarDataset
        {
            Label = label,
            Data = data,
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
            BorderWidth = borderWidth.HasValue ? new IndexableOption<double>(borderWidth.Value) : null,
            Stack = stack,
            Type = type,
        };
    }

    internal static LineDataset CreateLineDataset(
        string? label,
        string borderColor,
        string backgroundColor,
        IList<object> data,
        string? stack = null,
        int? borderWidth = null,
        ChartType? type = null)
    {
        return new LineDataset
        {
            Label = label,
            Data = data,
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
            BorderWidth = borderWidth.HasValue ? new IndexableOption<double>(borderWidth.Value) : null,
            Stack = stack,
            Type = type,
        };
    }

    internal static RadarDataset CreateRadarDataset(string label, string borderColor, string backgroundColor, IList<object> data)
    {
        return new RadarDataset
        {
            Label = label,
            Data = data,
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
        };
    }

    internal static BubbleDataset CreateBubbleDataset(string label, string borderColor, string backgroundColor, IList<object> data)
    {
        return new BubbleDataset
        {
            Label = label,
            Data = data,
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
        };
    }

    internal static ScatterDataset CreateScatterDataset(string label, string borderColor, string backgroundColor, IList<object> data, string? yAxisId = null)
    {
        return new ScatterDataset
        {
            Label = label,
            Data = data,
            BorderColor = borderColor,
            BackgroundColor = backgroundColor,
            YAxisID = yAxisId,
        };
    }

    internal static PieDataset CreatePieDataset(string? label, IList<object> data, IList<string> backgroundColor)
    {
        return new PieDataset
        {
            Label = label,
            Data = data,
            BackgroundColor = new IndexableOption<string>(backgroundColor),
        };
    }

    internal static DoughnutDataset CreateDoughnutDataset(string label, IList<object> data, IList<string> backgroundColor)
    {
        return new DoughnutDataset
        {
            Label = label,
            Data = data,
            BackgroundColor = new IndexableOption<string>(backgroundColor),
        };
    }

    internal static PolarAreaDataset CreatePolarAreaDataset(string label, IList<object> data, IList<string> backgroundColor)
    {
        return new PolarAreaDataset
        {
            Label = label,
            Data = data,
            BackgroundColor = new IndexableOption<string>(backgroundColor),
        };
    }

    internal static List<object> RandomNumbers(int count, int min, int max)
    {
        List<object> data = new(count);
        for (var i = 0; i < count; i++)
        {
            data.Add(Random.Shared.Next(min, max));
        }

        return data;
    }

    internal static List<object> CreateBubbleData(int count, int min, int max, int minRadius, int maxRadius)
    {
        List<object> data = new(count);
        for (var i = 0; i < count; i++)
        {
            data.Add(CreateBubblePoint(min, max, minRadius, maxRadius));
        }

        return data;
    }

    internal static BubbleDataPoint CreateBubblePoint(int min, int max, int minRadius, int maxRadius)
    {
        return new BubbleDataPoint
        {
            X = Random.Shared.Next(min, max),
            Y = Random.Shared.Next(min, max),
            R = Random.Shared.Next(minRadius, maxRadius + 1),
        };
    }

    internal static List<string> CreateIndexedColors(int count, bool transparent)
    {
        List<string> colors = new(count);
        for (var i = 0; i < count; i++)
        {
            colors.Add(transparent ? GetTransparentColor(i) : GetColor(i));
        }

        return colors;
    }

    internal static string GetColor(int index)
    {
        return ColorPalette[index % ColorPalette.Length];
    }

    internal static string GetTransparentColor(int index)
    {
        return TransparentColorPalette[index % TransparentColorPalette.Length];
    }

    internal static string GetMonthLabel(int index)
    {
        return MonthLabels[index % MonthLabels.Length];
    }
}
