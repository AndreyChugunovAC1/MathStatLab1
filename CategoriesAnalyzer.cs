using System.Data;

namespace Lab1;

public static class CategoriesAnalyzer
{
  public static double SampleMean(this IReadOnlyCollection<double> group) => group.Average();

  public static double SampleVariance(this IReadOnlyCollection<double> group)
  {
    double sampleMean = SampleMean(group);
    return group.Select(g => Math.Pow(g - sampleMean, 2)).Average();
  }

  public static double SampleQuantile(this IReadOnlyCollection<double> group, double probability)
  {
    var sortedBmi = group.OrderBy(bmi => bmi).ToArray();
    double position = probability * (sortedBmi.Length - 1) + 1;
    int index = (int)Math.Floor(position) - 1;
    double fraction = position - Math.Floor(position);

    if (index < 0) return sortedBmi[0];
    if (index >= sortedBmi.Length - 1) return sortedBmi[^1];

    // интерполяция
    return sortedBmi[index] + fraction * (sortedBmi[index + 1] - sortedBmi[index]);
  }

  public static double SampleMedian(this IReadOnlyCollection<double> group) => group.SampleQuantile(0.5);
}