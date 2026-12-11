// File-based app (.NET 10+): no project needed.
// Run with `dotnet run part2.cs -- puzzle-input.txt`

using System.Numerics;
using System.Runtime.Intrinsics;

var path = args.Length > 0 ? args[0] : "puzzle-input.txt";
var grid = File.ReadAllLines(path).Where(l => l.Length > 0).ToArray();
Console.WriteLine(CountRotatedSquares(grid));

static long CountRotatedSquares(string[] grid)
{
  var rows = grid.Select(ToBitRow).ToArray();
  int maxSpan = Math.Min(rows.Length, grid[0].Length) - 1;
  long total = 0;
  for (int a = 1; a <= maxSpan; a++)
    for (int b = 0; a + b <= maxSpan; b++)
      total += CountSquaresWithEdge(rows, a, b);
  return total;
}

// All squares whose first edge goes a columns right and b rows down.
static long CountSquaresWithEdge(ulong[][] rows, int a, int b)
{
  long count = 0;
  for (int r = 0; r + a + b < rows.Length; r++)
  {
    count += AndPopCount(rows[r],
                         ShiftColumns(rows[r + b], a),
                         ShiftColumns(rows[r + a + b], a - b),
                         ShiftColumns(rows[r + a], -b));
  }
  return count;
}

static ulong[] ToBitRow(string line)
{
  // pad to a multiple of 4 for SIMD (Single Instruction, Multiple Data)
  int words = ((line.Length + 63) / 64 + 3) / 4 * 4;

  var bits = new ulong[words];
  for (int c = 0; c < line.Length; c++)
    if (line[c] == '#') bits[c >> 6] |= 1UL << (c & 63);
  return bits;
}

// Result bit c = source bit c + offset (offset may be negative).
static ulong[] ShiftColumns(ulong[] src, int offset)
{
  var result = new ulong[src.Length];
  for (int i = 0; i < src.Length; i++)
    result[i] = WordAt(src, i * 64 + offset);
  return result;
}

// 64 bits starting at any bit position; bits outside the row read as 0.
static ulong WordAt(ulong[] src, int bitPos)
{
  // >> floors, so negatives work
  int word = bitPos >> 6, bit = bitPos & 63;

  ulong low = Word(src, word) >> bit;
  ulong high = bit == 0 ? 0 : Word(src, word + 1) << (64 - bit);
  return low | high;
}

static ulong Word(ulong[] src, int i) => i >= 0 && i < src.Length ? src[i] : 0;

// SIMD: AND four rows and count the 1-bits, 256 bits (4 ulongs) per step.
static long AndPopCount(ulong[] w, ulong[] x, ulong[] y, ulong[] z)
{
  long count = 0;
  for (int i = 0; i < w.Length; i += 4)
  {
    var v = Vector256.Create<ulong>(w.AsSpan(i, 4)) & Vector256.Create<ulong>(x.AsSpan(i, 4))
          & Vector256.Create<ulong>(y.AsSpan(i, 4)) & Vector256.Create<ulong>(z.AsSpan(i, 4));

    // no corners match in this block
    if (v == Vector256<ulong>.Zero) continue;

    for (int j = 0; j < 4; j++) count += BitOperations.PopCount(v[j]);
  }
  return count;
}