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
var points = new List<(int R, int C)>();

for (var r = 0; r < rows; r++)
{
    for (var c = 0; c < cols; c++)
    {
        var ch = lines[r][c];
        if (ch != '#' && ch != '.')
            throw new InvalidOperationException($"Unexpected character '{ch}' at ({r}, {c}).");

        grid[r, c] = ch;
        if (ch == '#')
            points.Add((r, c));
    }
}

var visited = new bool[rows, cols];
long count = 0;

for (var i = 0; i < points.Count; i++)
{
    var (r1, c1) = points[i];

    for (var j = i + 1; j < points.Count; j++)
    {
        var (r2, c2) = points[j];
        var dr = r2 - r1;
        var dc = c2 - c1;

        var r3 = r1 + dc;
        var c3 = c1 - dr;
        var r4 = r2 + dc;
        var c4 = c2 - dr;

        if (r3 < 0 || r3 >= rows || c3 < 0 || c3 >= cols ||
            r4 < 0 || r4 >= rows || c4 < 0 || c4 >= cols)
        {
            continue;
        }

        if (grid[r3, c3] == '#' && grid[r4, c4] == '#' &&
            !visited[r3, c3] && !visited[r4, c4])
        {
            count++;
        }
    }

    visited[r1, c1] = true;
}

Console.WriteLine($"Result: {count}");
