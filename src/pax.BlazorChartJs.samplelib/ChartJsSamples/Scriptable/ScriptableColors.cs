namespace pax.BlazorChartJs.samplelib.ChartJsSamples.Scriptable;

internal static class ScriptableColors
{
    internal const string ScriptableColorHelpersCode =
        """
        function colorByDataset(datasetIndex) {
          const colors = ['#ff6384', '#36a2eb', '#ffcd56', '#4bc0c0', '#9966ff', '#ff9f40'];
          return colors[datasetIndex % colors.length];
        }

        function transparentizeHex(hex, alpha = 0.5) {
          const value = hex.replace('#', '');
          const r = parseInt(value.substring(0, 2), 16);
          const g = parseInt(value.substring(2, 4), 16);
          const b = parseInt(value.substring(4, 6), 16);
          return `rgba(${r}, ${g}, ${b}, ${alpha})`;
        }
        """;
}
