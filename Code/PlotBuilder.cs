using ScottPlot;
using ScottPlot.AxisPanels;
using ScottPlot.AxisPanels.Experimental;

namespace Code;

public static class PlotBuilder
{
    public static Plot AddScatter(
        this Plot plot,
        float[] xs,
        float[] ys,
        Color color,
        string legendText)
    {
        var scatter1 = plot.Add.Scatter(
            xs,
            ys
        );
        scatter1.Color = color;
        scatter1.LegendText = legendText;

        return plot;
    }

    public static Plot AddAxisText(
        this Plot plot,
        string bottomText,
        string leftText,
        string title)
    {
        var customAxisY = new LeftAxisWithSubtitle() { LabelText = leftText };
        plot.Axes.Remove(plot.Axes.Left);
        plot.Axes.AddLeftAxis(customAxisY);

        var bottomAxis = new BottomAxis() { LabelText = bottomText };
        plot.Axes.Remove(plot.Axes.Bottom);
        plot.Axes.AddBottomAxis(bottomAxis);

        plot.Title(title);
        plot.ShowLegend();
        plot.ShowGrid();

        return plot;
    }

    public static Plot SaveAndOpen(
        this Plot plot,
        string fileName)
    {
        plot.SavePng(fileName, 1024, 1024).LaunchFile();

        return plot;
    }
}
