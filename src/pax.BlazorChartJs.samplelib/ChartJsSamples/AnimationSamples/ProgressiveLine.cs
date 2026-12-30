using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleData;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AnimationSamples;

internal static class ProgressiveLine
{
    internal static ChartJsConfig ProgressiveLineConfig(string easing, bool includeTitle = false)
    {
        var data = ProgressiveData(1000, 100);
        var data2 = ProgressiveData(1000, 80);
        return new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new ChartJsData
            {
                Datasets =
                [
                    new LineDataset
                    {
                        BorderColor = Red,
                        BorderWidth = 1,
                        PointRadius = 0,
                        Data = data,
                        Parsing = false,
                        Normalized = true,
                    },
                    new LineDataset
                    {
                        BorderColor = Blue,
                        BorderWidth = 1,
                        PointRadius = 0,
                        Data = data2,
                        Parsing = false,
                        Normalized = true,
                    },
                ],
            },
            Options = new ChartJsOptions
            {
                Animation = new Animation { Duration = 5000, Easing = easing },
                Animations = new Animations
                {
                    X = new Animations
                    {
                        Type = "number",
                        Easing = "linear",
                        Duration = 10,
                        From = ChartJsFunction.FromName("animationProgressiveFromNaN"),
                        Delay = ChartJsFunction.FromName(includeTitle ? "animationProgressiveEasingDelay" : "animationProgressiveDelay"),
                    },
                    Y = new Animations
                    {
                        Type = "number",
                        Easing = "linear",
                        Duration = 10,
                        From = ChartJsFunction.FromName("animationProgressivePreviousY"),
                        Delay = ChartJsFunction.FromName(includeTitle ? "animationProgressiveEasingYDelay" : "animationProgressiveYDelay"),
                    },
                },
                Interaction = new Interactions { Intersect = false },
                Plugins = new Plugins
                {
                    Legend = new Legend { Display = false },
                    Title = includeTitle ? new Title { Display = true, Text = ChartJsFunction.FromName("animationProgressiveEasingTitle") } : null,
                },
                Scales = new ChartJsOptionsScales { X = new CartesianAxis { Type = "linear" } },
            },
        };
    }

    internal static List<object> ProgressiveData(int count, double start)
    {
        List<object> data = new(count);
        var previous = start;
        for (var i = 0; i < count; i++)
        {
            previous += 5 - Random.Shared.NextDouble() * 10;
            data.Add(new DataPoint { X = i, Y = previous });
        }

        return data;
    }

    internal static SampleCode Generator() => new(
        """
        static List<object> Points(double previous)
        {
            List<object> points = [];
            for (var x = 0; x < 1000; x++)
            {
                previous += 5 - Random.Shared.NextDouble() * 10;
                points.Add(new DataPoint { X = x, Y = previous });
            }
            return points;
        }

        var data = new ChartJsData
        {
            Datasets =
            [
                new LineDataset { BorderColor = "rgb(255, 99, 132)", BorderWidth = 1, PointRadius = 0, Data = Points(100), Parsing = false, Normalized = true },
                new LineDataset { BorderColor = "rgb(54, 162, 235)", BorderWidth = 1, PointRadius = 0, Data = Points(80), Parsing = false, Normalized = true },
            ],
        };
        """,
        """
        function points(previous) {
          return Array.from({ length: 1000 }, (_, x) => {
            previous += 5 - Math.random() * 10;
            return { x, y: previous };
          });
        }

        const data = {
          datasets: [
            { borderColor: 'rgb(255, 99, 132)', borderWidth: 1, pointRadius: 0, data: points(100), parsing: false, normalized: true },
            { borderColor: 'rgb(54, 162, 235)', borderWidth: 1, pointRadius: 0, data: points(80), parsing: false, normalized: true }
          ]
        };
        """);
}
