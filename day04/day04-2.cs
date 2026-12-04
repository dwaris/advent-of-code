using System.Diagnostics;

const string validChars = "roygbv?";

var inputPath = args.Length > 0 ? args[0] : "input.txt";

var barcode = string.Concat(
    File.ReadAllLines(inputPath).Select(l => l.Trim())
);

if (barcode.Length == 0)
    throw new InvalidOperationException("Input file is empty.");

foreach (var ch in barcode)
{
    if (!validChars.Contains(ch))
        throw new InvalidOperationException($"Unexpected character '{ch}' in barcode.");
}

var sw = Stopwatch.StartNew();
var result = MinInstructions(barcode);
sw.Stop();

Console.WriteLine($"Length: {barcode.Length}");
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");

static int MinInstructions(string line)
{
    for (var k = 1; k <= line.Length; k++)
    {
        var slots = new char[k];
        var conflict = false;

        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (ch == '?')
                continue;

            var slot = i % k;
            if (slots[slot] == '\0')
            {
                slots[slot] = ch;
            }
            else if (slots[slot] != ch)
            {
                conflict = true;
                break;
            }
        }

        if (!conflict)
            return k;
    }

    return line.Length;
}
