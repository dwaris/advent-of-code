const string validChars = "roygbv?";

var inputPath = args.Length > 0 ? args[0] : "input.txt";

var lines = File.ReadAllLines(inputPath)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

if (lines.Length == 0)
    throw new InvalidOperationException("Input file is empty.");

long total = 0;

foreach (var line in lines)
{
    foreach (var ch in line)
    {
        if (!validChars.Contains(ch))
            throw new InvalidOperationException($"Unexpected character '{ch}' in line '{line}'.");
    }

    total += MinInstructions(line);
}

Console.WriteLine($"Result: {total}");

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
