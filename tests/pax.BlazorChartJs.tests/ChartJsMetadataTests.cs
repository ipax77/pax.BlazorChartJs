using System.Text.Json;

namespace pax.BlazorChartJs.tests;

[TestClass]
public sealed class ChartJsMetadataTests
{
    [TestMethod]
    public void BuiltInContractsComeFromTheGeneratedContext()
    {
        Type[] contracts =
        [
            typeof(ChartJsConfig), typeof(ChartJsOptions), typeof(ChartJsDefaultsOptions),
            typeof(Dictionary<string, SetDataObject>), typeof(IList<ChartJsDataset>),
            typeof(BarDataset), typeof(BubbleDataset), typeof(DoughnutDataset), typeof(LineDataset),
            typeof(PieDataset), typeof(PolarAreaDataset), typeof(RadarDataset), typeof(ScatterDataset),
            typeof(DataPoint), typeof(BubbleDataPoint), typeof(ChartJsPoint),
            typeof(TimeCartesianAxis), typeof(TimeCartesianAxisTicks), typeof(LinearAxisTick)
        ];

        foreach (var type in contracts)
        {
            Assert.AreSame(ChartJsJsonContext.Default, ChartJsSerializer.Options.GetTypeInfo(type).OriginatingResolver, type.Name);
        }
    }

    [TestMethod]
    public void BuiltInRuntimeValuesSurviveInitializationAndUpdates()
    {
        var dataset = new LineDataset
        {
            Id = "trend",
            Data = [new DataPoint { X = 1, Y = 2 }, new ChartJsPoint(2, 4)],
            BorderDash = new List<double> { 4, 2 },
            BorderColor = ChartJsFunction.FromName("trendColor")
        };
        var config = new ChartJsConfig
        {
            Type = ChartType.line,
            Data = new()
            {
                Datasets =
                [
                    dataset,
                    new BubbleDataset { Data = [new BubbleDataPoint { X = 1, Y = 3, R = 5 }] },
                    new BarDataset { Data = [new int[] { 1, 2 }, 1700000000000L, 3.5m] },
                    new ChartJsDataset { Id = "base" }
                ]
            },
            Options = new()
            {
                Scales = new()
                {
                    X = new TimeCartesianAxis { Min = "2024-01-01", Ticks = new TimeCartesianAxisTicks { Source = "auto" } },
                    Y = new ChartJsAxis { Ticks = new ChartJsAxisTick { Display = false } }
                }
            }
        };

        var payload = ChartJsSerializer.SerializeConfig(config);
        Assert.IsTrue(payload.HasChartJsFunctions);
        using var chart = JsonDocument.Parse(payload.Json!);
        var data = chart.RootElement.GetProperty("data").GetProperty("datasets");
        Assert.AreEqual("""[{"x":1,"y":2},{"x":2,"y":4}]""", data[0].GetProperty("data").GetRawText());
        Assert.AreEqual("[4,2]", data[0].GetProperty("borderDash").GetRawText());
        Assert.AreEqual(5, data[1].GetProperty("data")[0].GetProperty("r").GetInt32());
        Assert.AreEqual("[[1,2],1700000000000,3.5]", data[2].GetProperty("data").GetRawText());
        Assert.AreEqual("base", data[3].GetProperty("id").GetString());
        Assert.AreEqual(data.GetRawText(), ChartJsSerializer.Serialize(config.Data.Datasets).Json);
        Assert.AreEqual(data[0].GetRawText(), ChartJsSerializer.Serialize<object>(dataset).Json);

        var options = chart.RootElement.GetProperty("options");
        var scales = options.GetProperty("scales");
        Assert.AreEqual("2024-01-01", scales.GetProperty("x").GetProperty("min").GetString());
        Assert.AreEqual("auto", scales.GetProperty("x").GetProperty("ticks").GetProperty("source").GetString());
        Assert.IsFalse(scales.GetProperty("y").GetProperty("ticks").GetProperty("display").GetBoolean());
        Assert.AreEqual(options.GetRawText(), ChartJsSerializer.SerializeOptions(config).Json);
    }

    [TestMethod]
    public void CustomModelsUseReflectionOnlyWhenAvailable()
    {
        ChartJsConfig config = new CustomConfig
        {
            Data = new() { Datasets = [new CustomDataset { Data = [new { Value = 7 }] }] }
        };
        if (!JsonSerializer.IsReflectionEnabledByDefault)
        {
            Assert.ThrowsExactly<NotSupportedException>(() => ChartJsSerializer.SerializeConfig(config));
            Assert.ThrowsExactly<NotSupportedException>(() => ChartJsSerializer.Serialize(config.Data.Datasets));
            return;
        }

        using var chart = JsonDocument.Parse(ChartJsSerializer.SerializeConfig(config).Json!);
        Assert.AreEqual("derivedBubble", chart.RootElement.GetProperty("type").GetString());
        var dataset = chart.RootElement.GetProperty("data").GetProperty("datasets")[0];
        Assert.AreEqual("blue", dataset.GetProperty("boxStrokeStyle").GetString());
        Assert.AreEqual(7, dataset.GetProperty("data")[0].GetProperty("value").GetInt32());
        Assert.AreEqual(dataset.GetRawText(), ChartJsSerializer.Serialize<object>(config.Data.Datasets[0]).Json);
    }

    private sealed class CustomConfig : ChartJsConfig
    {
        public new string Type { get; set; } = "derivedBubble";
    }

    private sealed record CustomDataset : BubbleDataset
    {
        public string BoxStrokeStyle { get; set; } = "blue";
    }
}
