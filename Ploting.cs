using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.SkiaSharp;

namespace Lab1;

public class Graphics
{
  private readonly Lazy<double[]> sorted;
  private readonly Lazy<(double[] x, double[] y)> ecdf;
  private readonly Lazy<(double[] binCenters, double[] counts)> histogram;

  public Graphics(IReadOnlyCollection<double> values)
  {
    sorted = new Lazy<double[]>(() => values.OrderBy(v => v).ToArray());

    ecdf = new Lazy<(double[] x, double[] y)>(() =>
    {
      var s = sorted.Value;
      int n = s.Length;
      var x = s;
      var y = Enumerable.Range(1, n).Select(i => (double)i / n).ToArray();
      return (x, y);
    });

    histogram = new Lazy<(double[] binCenters, double[] counts)>(() =>
    {
      var s = sorted.Value;
      int bins = 20;
      double min = s.First();
      double max = s.Last();
      double step = (max - min) / bins;

      var counts = new double[bins];
      foreach (var v in s)
      {
        int idx = (int)Math.Min((v - min) / step, bins - 1);
        counts[idx]++;
      }

      var binCenters = Enumerable.Range(0, bins)
                .Select(i => min + step * (i + 0.5))
                .ToArray();

      var normCounts = counts.Select(c => (double)c / (s.Length * step)).ToArray();
      return (binCenters, normCounts);
    });
  }

  public void DrawCDF(string filename)
  {
    var (x, y) = ecdf.Value;
    var model = new PlotModel { Title = "Empirical CDF", Background = OxyColors.White };

    var series = new LineSeries();
    for (int i = 0; i < x.Length; i++)
      series.Points.Add(new DataPoint(x[i], y[i]));

    model.Series.Add(series);
    Save(model, filename);
  }

  public void DrawHistogram(string filename)
  {
    var s = sorted.Value;
    int bins = 20;
    double min = s.First();
    double max = s.Last();
    double step = (max - min) / bins;
    if (step == 0)
      step = 1.0;

    var counts = new double[bins];
    foreach (var v in s)
    {
      int idx = (int)Math.Min((v - min) / step, bins - 1);
      counts[idx]++;
    }

    var model = new PlotModel { Title = "Empirical Histogram", Background = OxyColors.White };

    model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Minimum = min, Maximum = max });
    model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Minimum = 0 });

    var series = new RectangleBarSeries { FillColor = OxyColors.SteelBlue };

    for (int i = 0; i < bins; i++)
    {
      double x0 = min + i * step;
      double x1 = x0 + step;
      series.Items.Add(new RectangleBarItem(x0, 0, x1, counts[i]));
    }

    model.Series.Add(series);
    Save(model, filename);
  }

  public void DrawBoxPlot(string filename)
  {
    var s = sorted.Value;
    var model = new PlotModel { Title = "BoxPlot", Background = OxyColors.White };
    var q1 = s.SampleQuantile(0.25);
    var median = s.SampleQuantile(0.5);
    var q3 = s.SampleQuantile(0.75);
    var iqr = q3 - q1;
    var lowerWhisker = s.Where(v => v >= q1 - 1.5 * iqr).First();
    var upperWhisker = s.Where(v => v <= q3 + 1.5 * iqr).Last();

    var boxPlotSeries = new BoxPlotSeries
    {
      Fill = OxyColors.GhostWhite,
      Stroke = OxyColors.BlueViolet,
      StrokeThickness = 1.5,
      WhiskerWidth = 0.5
    };
    boxPlotSeries.Items.Add(new BoxPlotItem(0, lowerWhisker, q1, median, q3, upperWhisker));
    model.Series.Add(boxPlotSeries);

    model.Axes.Add(new CategoryAxis { Position = AxisPosition.Bottom });
    Save(model, filename);
  }

  public void DrawViolinPlot(string filename)
  {
    var s = sorted.Value;
    var model = new PlotModel { Title = "Violin plot", Background = OxyColors.White };

    var hist = histogram.Value;
    var series = new LineSeries();

    for (int i = 0; i < hist.binCenters.Length; i++)
    {
      series.Points.Add(new DataPoint(hist.binCenters[i], hist.counts[i]));
    }
    for (int i = hist.binCenters.Length - 1; i >= 0; i--)
    {
      series.Points.Add(new DataPoint(hist.binCenters[i], -hist.counts[i]));
    }

    model.Series.Add(series);
    Save(model, filename);
  }

  private static void Save(PlotModel model, string filename)
  {
    filename = $"{filename}.png";
    var directoryPath = Path.GetDirectoryName(filename);
    if (!string.IsNullOrEmpty(directoryPath))
    {
      Directory.CreateDirectory(directoryPath);
    }
    using var stream = File.Create(filename);
    var pngExporter = new PngExporter { Width = 800, Height = 600 };

    pngExporter.Export(model, stream);
  }
}
