using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Text.Json.Serialization;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples;

// Format the explicitly assigned sample model, before Chart.js resolves its defaults.
internal static class SampleValueWriter
{
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> Properties = new();

    internal static string Cs(object? value, int depth = 0) => Write(value, depth, false);

    internal static string Js(object? value, int depth = 0) => Write(value, depth, true);

    private static string Write(object? value, int depth, bool js)
    {
        switch (value)
        {
            case null: return js ? "null" : "null!";
            case string text: return Quote(text, js);
            case bool flag: return flag ? "true" : "false";
            case Enum option: return js ? Quote(option.ToString(), true) : $"{option.GetType().Name}.{option}";
            case ChartJsFunction function: return js ? function.Name : $"ChartJsFunction.FromName({Quote(function.Name, false)})";
            case StringOrDoubleValue scalar: return Write(scalar.StringValue ?? (object?)scalar.DoubleValue, depth, js);
            case DateOnly date: return Quote(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), js);
            case double number when double.IsNaN(number): return js ? "NaN" : "double.NaN";
            case double.MaxValue: return js ? "Number.MAX_VALUE" : "double.MaxValue";
            // Floating bars are pairs stored in IList<object>, so C# needs the element type.
            case int[] range when !js: return $"new int[] {{ {string.Join(", ", range)} }}";
            case IndexableOption<string> option: return WriteOption(option, depth, js);
            case IndexableOption<double> option: return WriteOption(option, depth, js);
            case IndexableOption<bool> option: return WriteOption(option, depth, js);
            case IndexableOption<int> option: return WriteOption(option, depth, js);
            case IndexableOption<Font> option: return WriteOption(option, depth, js);
            case IndexableOption<object> option: return WriteOption(option, depth, js);
            case IFormattable number: return number.ToString(null, CultureInfo.InvariantCulture);
        }

        var type = value.GetType();
        var indent = new string(' ', depth * (js ? 2 : 4));
        var next = indent + (js ? "  " : "    ");
        if (value is IEnumerable items)
        {
            var entries = items.Cast<object?>().Select(item => Write(item, depth + 1, js)).ToArray();
            if (entries.Sum(e => e.Length + 2) <= 68 && !entries.Any(e => e.Contains('\n', StringComparison.Ordinal)))
            {
                return "[" + string.Join(", ", entries) + "]";
            }

            return $"[\n{next}{string.Join(",\n" + next, entries)},\n{indent}]";
        }

        var anonymous = type.Name.Contains("AnonymousType", StringComparison.Ordinal);
        var prefix = js ? "" : anonymous ? "new " : $"new {type.Name} ";
        var members = new List<string>();
        foreach (var property in Properties.GetOrAdd(type, GetProperties))
        {
            if (property.GetValue(value) is not { } member)
            {
                continue;
            }

            var name = property.Name;
            var key = js ? char.ToLowerInvariant(name[0]) + name[1..] + ": " : name + " = ";
            var code = Write(member, depth + 1, js);
            members.Add(key + code);
        }

        if (members.Count == 0)
        {
            return prefix + "{ }";
        }

        return $"{prefix}{{\n{next}{string.Join(",\n" + next, members)},\n{indent}}}";
    }

    private static string WriteOption<T>(IndexableOption<T> option, int depth, bool js)
    {
        object? value = option.Kind switch
        {
            IndexableOptionKind.Indexed => option.IndexedValues,
            IndexableOptionKind.Function => option.FunctionValue,
            _ => option.SingleValue,
        };
        if (!js && value is List<double> dash)
        {
            return $"new List<double> {{ {string.Join(", ", dash.Select(n => Cs(n)))} }}";
        }

        return Write(value, depth, js);
    }

    private static PropertyInfo[] GetProperties(Type type) => type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
        .Where(p => p.GetMethod is not null && p.GetIndexParameters().Length == 0 &&
            !p.IsDefined(typeof(JsonIgnoreAttribute)) && p.Name != nameof(ChartJsConfig.ChartJsConfigGuid) &&
            !(p.DeclaringType == typeof(ChartJsDataset) && p.Name == nameof(ChartJsDataset.Id)))
        .OrderBy(p => p.DeclaringType == type ? 0 : 1)
        .ThenBy(p => p.MetadataToken)
        .ToArray();

    private static string Quote(string text, bool js)
    {
        var quote = js ? "'" : "\"";
        return quote + text.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace(quote, "\\" + quote, StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal)
            .Replace("\t", "\\t", StringComparison.Ordinal) + quote;
    }
}
