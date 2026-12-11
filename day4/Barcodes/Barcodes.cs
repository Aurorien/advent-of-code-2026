// Shared code for day 4. part1.cs and part2.cs reference it with `#:project Barcodes`
// and differ only in which reader they use.

namespace Barcodes;

// ---------- Abstractions ----------

// Turns the puzzle input into the barcodes to reprint.
public interface IBarcodeReader
{
  IEnumerable<string> Read(string path);
}

// How many printer instructions one barcode needs.
public interface IInstructionCounter
{
  int Count(string barcode);
}

// ---------- Readers ----------

// Part 1: one barcode per non-empty line.
public sealed class LineBarcodeReader : IBarcodeReader
{
  public IEnumerable<string> Read(string path) =>
      File.ReadLines(path).Where(line => line.Length > 0);
}

// Part 2: the whole file is one barcode, with the newlines removed.
public sealed class JoinedBarcodeReader : IBarcodeReader
{
  public IEnumerable<string> Read(string path) =>
      [string.Concat(File.ReadLines(path))];
}

// ---------- Counter ----------

// The printer repeats its instructions, so the cost of a barcode is its
// shortest period: the smallest p where every position i % p agrees on one
// known colour. O(n²) worst case; fast enough for both parts.
public sealed class ShortestPeriodCounter : IInstructionCounter
{
  const char Unknown = '?';

  // The full length always fits, and an empty barcode still needs one instruction.
  public int Count(string barcode) =>
      Enumerable.Range(1, barcode.Length)
                .FirstOrDefault(period => IsValidPeriod(barcode, period), defaultValue: 1);

  // True if each position i % period is given at most one known colour.
  static bool IsValidPeriod(string barcode, int period)
  {
    var colourAt = new char[period];
    Array.Fill(colourAt, Unknown);
    for (int i = 0; i < barcode.Length; i++)
    {
      if (barcode[i] == Unknown) continue;
      int slot = i % period;
      if (colourAt[slot] == Unknown) colourAt[slot] = barcode[i];
      else if (colourAt[slot] != barcode[i]) return false;
    }
    return true;
  }
}

// ---------- Use case ----------

// Sums the cost over all barcodes; the counting rule is injected.
public sealed class ReprintCostCalculator(IInstructionCounter counter)
{
  public long TotalInstructions(IEnumerable<string> barcodes) =>
      barcodes.Sum(barcode => (long)counter.Count(barcode));
}
