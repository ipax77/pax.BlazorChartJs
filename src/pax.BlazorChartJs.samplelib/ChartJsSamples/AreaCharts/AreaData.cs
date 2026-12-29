namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AreaCharts;

internal static class AreaData
{
    internal const int DataCount = 8;
    internal const int StackedDataCount = 7;
    internal const int RandomMin = -100;
    internal const int RandomMax = 100;
    internal const int PositiveMin = 20;
    internal const int PositiveMax = 80;
    internal const int RadarMin = 8;
    internal const int RadarMax = 16;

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

    internal static readonly string[] ColorPalette = [Red, Orange, Yellow, Green, Blue, Purple, Grey];

    internal static List<object> RandomNumbers(int count, int min, int max)
    {
        List<object> data = new(count);
        for (var i = 0; i < count; i++)
        {
            data.Add(Random.Shared.Next(min, max + 1));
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

    internal static string GetMonthLabel(int index)
    {
        return MonthLabels[index % MonthLabels.Length];
    }
}
