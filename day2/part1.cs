// File-based app (.NET 10+): no project needed.
// Run with `dotnet run part1.cs -- puzzle-input.txt`

var path = args.Length > 0 ? args[0] : "puzzle-input.txt";
var program = File.ReadAllText(path).Trim();

var waypointPattern = "roygbv";

var ring = new Queue<char>(waypointPattern);   // front of the queue = where the robot stands (r)
long steps = 0;

foreach (char target in program)
{
  do
  {
    ring.Enqueue(ring.Dequeue());   // take the front letter and put it at the back = one step
    steps++;
  } while (ring.Peek() != target);    // keep stepping until the target is at the front
}

Console.WriteLine($"Total steps: {steps}");