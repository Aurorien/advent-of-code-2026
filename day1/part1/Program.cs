var path = args.Length > 0 ? args[0] : "../puzzle-input.txt";

var numbers = File.ReadLines(path)
    .Where(line => !string.IsNullOrWhiteSpace(line))
    .Select(int.Parse);

var top3 = numbers
    .GroupBy(n => n)
    .OrderByDescending(g => g.Count())
    .Take(3);

long product = 1;
foreach (var g in top3)
{
    Console.WriteLine($"{g.Key}: {g.Count()}");
    product *= g.Key;
}

Console.WriteLine($"Product: {product}");