using System.Globalization;
using Lab1;

var persons = new List<Person>();

foreach (string line in File.ReadLines("sex_bmi_smokers.csv").Skip(1))
{
  var values = line.Split(",").Select(x => x.Trim('\"')).GetEnumerator();
  values.MoveNext();
  Gender gender = values.Current == "male" ? Gender.Male : Gender.Female;
  values.MoveNext();
  double bmi = Convert.ToDouble(values.Current, CultureInfo.InvariantCulture);
  values.MoveNext();
  bool isSmoker = values.Current == "yes";

  persons.Add(new Person(gender, bmi, isSmoker));
}

Console.WriteLine($"From {persons.Count} people, there are:");
var groups = persons.GroupBy(p => (p.Gender, p.IsSmoker)).OrderByDescending(g => g.Count());
foreach (var group in groups)
{
  int count = group.Count();
  Console.WriteLine($"| {GetGroupName(group.Key.IsSmoker, group.Key.Gender)}" +
    $": {Convert.ToDouble(count) / persons.Count:P} ({count})");
}

Console.WriteLine("General stats:");
PrintGroupInfo(persons);

foreach (var group in groups)
{
  Console.WriteLine($"Stats for {GetGroupName(group.Key.IsSmoker, group.Key.Gender)}:");
  PrintGroupInfo(group.ToList());
}

Console.WriteLine("Creating plots for all persons...");
GeneratePlots(persons, "persons");

foreach (var group in groups)
{
  string groupSimpleName = GetGroupName(group.Key.IsSmoker, group.Key.Gender);

  Console.WriteLine($"Creating plots for {groupSimpleName}...");
  string fileGroupName = string.Join("_", groupSimpleName.Split(' '));
  GeneratePlots(group.ToList(), fileGroupName);
}

static string GetGroupName(bool isSmoker, Gender gender)
{
  string smokes = isSmoker ? "smoking" : "non smoking";
  return $"{smokes} {gender.ToString().ToLower()}s";
}

static void GeneratePlots(IReadOnlyCollection<Person> group, string groupName)
{
  var ploting = new Graphics(group.Select(g => g.Bmi).ToList());

  ploting.DrawCDF($"results/{groupName}/cdf");
  ploting.DrawHistogram($"results/{groupName}/histogram");
  ploting.DrawBoxPlot($"results/{groupName}/box-plot");
  ploting.DrawViolinPlot($"results/{groupName}/violin-plot");
}

static void PrintGroupInfo(IReadOnlyCollection<Person> group)
{
  var groupBmis = group.Select(g => g.Bmi).ToList();
  Console.WriteLine($"| Mean: {groupBmis.SampleMean()}");
  Console.WriteLine($"| Variance {groupBmis.SampleVariance()}");
  Console.WriteLine($"| Median: {groupBmis.SampleMedian()}");
  Console.WriteLine($"| Quantile 0.7: {groupBmis.SampleQuantile(0.7)}");
}