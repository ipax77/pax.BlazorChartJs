using static pax.BlazorChartJs.samplelib.ChartJsSamples.SampleValueWriter;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples;

public sealed record SampleCode(string CSharp, string JavaScript)
{
    internal static SampleCode Config(ChartType? chartType, ChartJsOptions? chartOptions,
        string configType = nameof(ChartJsConfig), string? customType = null, string? plugin = null)
    {
        var type = chartType is null ? "" : $"    Type = {Cs(chartType)},\n";
        var jsName = customType ?? chartType?.ToString();
        var jsType = jsName is null ? "" : $"  type: {Js(jsName)},\n";
        var options = chartOptions is null ? "" : $"\n    Options = {Cs(chartOptions, 1)},";
        var jsOptions = chartOptions is null ? "" : $"\n  options: {Js(chartOptions, 1)},";
        var jsPlugins = plugin is null ? "" : $"\n  plugins: [{plugin}],";
        return new(
            $"var config = new {configType}\n{{\n{type}    Data = data,{options}\n}};",
            $"const config = {{\n{jsType}  data,{jsOptions}{jsPlugins}\n}};");
    }

    internal static SampleCode Data(ChartJsConfig config) =>
        new($"var data = {Cs(config.Data)};", $"const data = {Js(config.Data)};");

    internal static SampleCode Option(string property, string jsProperty, object? value) => new(
        $"config.Options!.{property} = {Cs(value)};\nconfig.UpdateChartOptions();",
        $"chart.options.{jsProperty} = {Js(value)};\nchart.update();");

    internal static SampleCode DataUpdate(ChartJsConfig config, string? action)
    {
        var datasets = config.Data.Datasets;
        switch (action)
        {
            case "add-dataset" when datasets.Count > 0:
                return new(
                    $"config.AddDataset({Cs(datasets[^1])});",
                    $"chart.data.datasets.push({Js(datasets[^1])});\nchart.update();");
            case "remove-dataset":
                return new(
                    "config.RemoveDataset(config.Data.Datasets[^1]);",
                    "chart.data.datasets.pop();\nchart.update();");
            case "remove-data":
                var popColor = IndexedColors(datasets) is null ? "" : "chart.data.datasets.forEach(d => d.backgroundColor.pop());\n";
                return new(
                    "config.RemoveData();",
                    $"chart.data.labels.pop();\nchart.data.datasets.forEach(d => d.data.pop());\n{popColor}chart.update();");
            case "add-data":
                return AddData(config.Data);
            default:
                return SetData(datasets);
        }
    }

    // Slice samples append the same indexed color to each dataset.
    private static IList<string>? IndexedColors(IList<ChartJsDataset> datasets) => datasets.FirstOrDefault() switch
    {
        PieDataset pie => pie.BackgroundColor?.IndexedValues,
        PolarAreaDataset polar => polar.BackgroundColor?.IndexedValues,
        _ => null,
    };

    private static SampleCode AddData(ChartJsData data)
    {
        var label = data.Labels.LastOrDefault();
        var values = data.Datasets.Select(d => d.Data.LastOrDefault()).ToArray();
        var color = IndexedColors(data.Datasets)?.LastOrDefault();
        var colorArgument = color is null ? "" : $", backgroundColor: {Cs(color)}";
        var pushColor = color is null ? "" : $"chart.data.datasets.forEach(d => d.backgroundColor.push({Js(color)}));\n";
        var pushLabel = label is null ? "" : $"chart.data.labels.push({Js(label)});\n";
        return new(
            $$"""
            object[] values = {{Cs(values)}};
            var changes = new Dictionary<ChartJsDataset, AddDataObject>();
            for (var i = 0; i < values.Length; i++)
            {
                changes[config.Data.Datasets[i]] = new AddDataObject(values[i]{{colorArgument}});
            }
            config.AddData({{(label is null ? "null" : Cs(label))}}, null, changes);
            """,
            $$"""
            const values = {{Js(values)}};
            {{pushLabel}}chart.data.datasets.forEach((d, i) => d.data.push(values[i]));
            {{pushColor}}chart.update();
            """);
    }

    private static SampleCode SetData(IList<ChartJsDataset> datasets)
    {
        var rows = datasets.Select(d => d.Data).ToArray();
        return new(
            $$"""
            IList<object>[] values = {{Cs(rows)}};
            var changes = new Dictionary<ChartJsDataset, SetDataObject>();
            for (var i = 0; i < values.Length; i++)
            {
                changes[config.Data.Datasets[i]] = new SetDataObject(values[i]);
            }
            config.SetData(changes);
            """,
            $$"""
            const values = {{Js(rows)}};
            chart.data.datasets.forEach((d, i) => d.data = values[i]);
            chart.update();
            """);
    }

    internal static SampleCode DatasetProperty(ChartJsConfig config, string property, object? value)
    {
        var type = config.Data.Datasets[0].GetType().Name;
        var jsName = char.ToLowerInvariant(property[0]) + property[1..];
        return new(
            $"foreach (var dataset in config.Data.Datasets.OfType<{type}>())\n{{\n    dataset.{property} = {Cs(value)};\n}}\nconfig.UpdateDatasets(config.Data.Datasets);",
            $"chart.data.datasets.forEach(d => d.{jsName} = {Js(value)});\nchart.update();");
    }
}
