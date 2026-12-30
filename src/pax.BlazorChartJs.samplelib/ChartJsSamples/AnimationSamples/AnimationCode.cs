using System.Text;

namespace pax.BlazorChartJs.samplelib.ChartJsSamples.AnimationSamples;

internal static class AnimationCode
{
    internal static string CreateCSharpAnimationCode(ChartJsConfig config, string title)
    {
        StringBuilder builder = new();
        builder.Append("// ").Append(title).AppendLine(": animation-related options from the typed chart config.");
        if (config.Options?.Animation is not null)
        {
            builder.Append("var animation = ").Append(SampleValueWriter.Cs(config.Options.Animation, 0)).AppendLine(";");
        }

        if (config.Options?.Animations is not null)
        {
            builder.Append("var animations = ").Append(SampleValueWriter.Cs(config.Options.Animations, 0)).AppendLine(";");
        }

        if (config.Data.Datasets.Any(dataset => dataset.Animations is not null))
        {
            builder.AppendLine("// Dataset-specific Animations values are shown in the Setup tab.");
        }

        return builder.ToString();
    }

    internal static string CreateJavaScriptAnimationCode(ChartJsConfig config, string title)
    {
        StringBuilder builder = new();
        builder.Append("// ").Append(title).AppendLine(": animation-related options mirrored from the official sample.");
        if (config.Options?.Animation is not null)
        {
            builder.Append("const animation = ").Append(SampleValueWriter.Js(config.Options.Animation, 0)).AppendLine(";");
        }

        if (config.Options?.Animations is not null)
        {
            builder.Append("const animations = ").Append(SampleValueWriter.Js(config.Options.Animations, 0)).AppendLine(";");
        }

        if (config.Data.Datasets.Any(dataset => dataset.Animations is not null))
        {
            builder.AppendLine("// Dataset-specific animations are shown in the Setup tab.");
        }

        return builder.ToString();
    }
}
