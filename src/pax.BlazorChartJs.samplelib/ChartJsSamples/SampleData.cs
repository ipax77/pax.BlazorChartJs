namespace pax.BlazorChartJs.samplelib.ChartJsSamples;

internal static class SampleData
{
    internal const string CallbackModuleLocation = "/_content/pax.BlazorChartJs.samplelib/chartJsCallbacks.js";

    internal const string Red = "rgb(255, 99, 132)";
    internal const string RedTransparent = "rgba(255, 99, 132, 0.5)";
    internal const string Blue = "rgb(54, 162, 235)";
    internal const string BlueTransparent = "rgba(54, 162, 235, 0.5)";
    internal const string Yellow = "rgb(255, 205, 86)";
    internal const string Green = "rgb(75, 192, 192)";
    internal const string Purple = "rgb(153, 102, 255)";
    internal const string Orange = "rgb(255, 159, 64)";
    internal static readonly string[] Months = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    internal static readonly string[] PieColors = ["#CB4335", "#1F618D", "#F1C40F", "#27AE60", "#884EA0", "#D35400"];
    internal static readonly string[] Palette = [Red, Blue, Yellow, Green, Purple, Orange];

    internal static Plugins TitlePlugin(string title) => new() { Title = new Title { Display = true, Text = title } };

    internal static LineDataset Line(string label, string color, IList<object> data, string? pointStyle = null)
    {
        var dataset = new LineDataset { Label = label, Data = data, BorderColor = color, BackgroundColor = ToTransparent(color) };
        if (pointStyle is not null)
        {
            dataset.PointStyle = pointStyle;
        }

        return dataset;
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

    internal static List<string> MonthLabels(int count)
    {
        List<string> labels = new(count);
        for (var i = 0; i < count; i++)
        {
            labels.Add(Months[i % Months.Length]);
        }

        return labels;
    }

    internal static string ToTransparent(string rgb)
    {
        return rgb.Replace("rgb(", "rgba(", StringComparison.Ordinal).Replace(")", ", 0.5)", StringComparison.Ordinal);
    }

    internal static string CallbackModuleCode(string callbackMembers, string helpers = "", string exports = "")
    {
        return $$"""
        // Register this once with AddChartJs in the host app.
        options.ChartJsCallbacksModuleLocation = "{{CallbackModuleLocation}}";

        // chartJsCallbacks.js
        {{helpers}}
        const callbacks = Object.assign(Object.create(null), {
        {{callbackMembers}}
        });

        {{exports}}
        export const chartJsCallbacks = Object.freeze(callbacks);
        """;
    }
}
