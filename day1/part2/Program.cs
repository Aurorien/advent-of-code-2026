var path = args.Length > 0 ? args[0] : "../puzzle-input.txt";

var numbers = File.ReadLines(path)
    .Where(line => !string.IsNullOrWhiteSpace(line))
    .Select(int.Parse);

var bottom3 = numbers
    .GroupBy(n => n)
    .OrderBy(g => g.Count())
    .Take(3);

long product = 1;
foreach (var g in bottom3)
{
  Console.WriteLine($"{g.Key}: {g.Count()}");
  product *= g.Key;
}

Console.WriteLine($"Product: {product}");