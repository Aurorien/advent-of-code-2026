// File-based app (.NET 10+): no project needed.
// Run with `dotnet run part1.cs -- puzzle-input.txt`

using System.Numerics;

var path = args.Length > 0 ? args[0] : "puzzle-input.txt";
var grid = File.ReadAllLines(path).Where(l => l.Length > 0).ToArray();
Console.WriteLine(CountSquares(grid));


static long CountSquares(string[] grid)
{
  var rows = grid.Select(ToBitRow).ToArray();
  long total = 0;
  for (int top = 0; top < rows.Length; top++)
    for (int bottom = top + 1; bottom < rows.Length; bottom++)
      total += CountSquaresBetweenRows(rows[top], rows[bottom], bottom - top);
  return total;
}

// One row of the map → bits (1 = tree), 64 cells per ulong.
static ulong[] ToBitRow(string line)
{
  var bits = new ulong[(line.Length + 63) / 64 + 1];   // +1 spare word for shifting
  for (int c = 0; c < line.Length; c++)
    if (line[c] == '#') bits[c / 64] |= 1UL << (c % 64);
  return bits;
}

// Squares whose top and bottom edges lie on these two rows.
static long CountSquaresBetweenRows(ulong[] top, ulong[] bottom, int side)
{
  var shared = SharedTrees(top, bottom);
  return CountPairsAtDistance(shared, side);
}

// Columns where both rows have a tree.
static ulong[] SharedTrees(ulong[] a, ulong[] b) =>
    a.Zip(b, (x, y) => x & y).ToArray();

// Columns c where both c and c+distance are set.
static long CountPairsAtDistance(ulong[] bits, int distance)
{
  long count = 0;
  for (int i = 0; i < bits.Length - 1; i++)
    count += BitOperations.PopCount(bits[i] & ShiftedWord(bits, i, distance));
  return count;
}

// Word i of (bits >> distance), carrying bits across ulong boundaries.
static ulong ShiftedWord(ulong[] bits, int i, int distance)
{
  int word = i + distance / 64, bit = distance % 64;
  ulong low = word < bits.Length ? bits[word] >> bit : 0;
  ulong high = bit != 0 && word + 1 < bits.Length ? bits[word + 1] << (64 - bit) : 0;
  return low | high;
}