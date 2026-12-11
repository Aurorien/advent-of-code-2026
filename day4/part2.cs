// File-based app (.NET 10+). Shared code lives in Barcodes/Barcodes.cs.
// Run with `dotnet run part2.cs -- puzzle-input.txt`
#:project Barcodes

using Barcodes;

var path = args.Length > 0 ? args[0] : "puzzle-input.txt";
IBarcodeReader reader = new JoinedBarcodeReader();
var solver = new ReprintCostCalculator(new ShortestPeriodCounter());
Console.WriteLine(solver.TotalInstructions(reader.Read(path)));
