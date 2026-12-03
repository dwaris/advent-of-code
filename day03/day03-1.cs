var inputPath = args.Length > 0 ? args[0] : "input.txt";

var lines = File.ReadAllLines(inputPath)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

if (lines.Length == 0)
    throw new InvalidOperationException("Input file is empty.");

var rows = lines.Length;
var cols = lines[0].Length;

for (var r = 1; r < rows; r++)
{
    if (lines[r].Length != cols)
        throw new InvalidOperationException($"Line {r + 1} has length {lines[r].Length}, expected {cols}.");
}

var grid = new char[rows, cols];
for (var r = 0; r < rows; r++)
{
    for (var c = 0; c < cols; c++)
    {
        var ch = lines[r][c];
        if (ch != '#' && ch != '.')
            throw new InvalidOperationException($"Unexpected character '{ch}' at ({r}, {c}).");

        grid[r, c] = ch;
    }
}

long count = 0;

for (var r = 0; r < rows; r++)
{
    for (var c = 0; c < cols; c++)
    {
        if (grid[r, c] != '#')
            continue;

        for (var c2 = c + 1; c2 < cols; c2++)
        {
            if (grid[r, c2] != '#')
                continue;

            var side = c2 - c;
            if (r + side >= rows)
                break;

            if (grid[r + side, c] == '#' && grid[r + side, c2] == '#')
                count++;
        }
    }
}

Console.WriteLine($"Result: {count}");
