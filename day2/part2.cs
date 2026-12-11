// File-based app (.NET 10+): no project needed.
// Run with `dotnet run part1.cs -- puzzle-input.txt`

var path = args.Length > 0 ? args[0] : "puzzle-input.txt";
var program = File.ReadAllText(path).Trim();

var waypointPattern = "roygbv";


// Count how many of each letter we have
var counts = new Dictionary<char, int>();
foreach (char c in program)
  counts[c] = counts.GetValueOrDefault(c) + 1;

// Rearrange: all r's first as the robot starts on red
// and the longest distance is to the next of the same color,
// then walk backwards around the pattern (v, b, g, y, o),
// adding all of each letter we have. Letters we don't have are skipped.
var arranged = new List<char>();
for (int i = 0; i < waypointPattern.Length; i++)
{
  int index = (6 - i) % 6;  // 0, 5, 4, 3, 2, 1 = r, v, b, g, y, o
  char letter = waypointPattern[index];
  if (counts.TryGetValue(letter, out int howMany))
    arranged.AddRange(Enumerable.Repeat(letter, howMany));
}

// Count the total steps
var ring = new Queue<char>(waypointPattern);
long steps = 0;

foreach (char target in arranged)
{
  do
  {
    ring.Enqueue(ring.Dequeue());
    steps++;
  } while (ring.Peek() != target);
}

Console.WriteLine($"Total steps: {steps}");