const string target = "SHOVEL";

var inputPath = args.Length > 0 ? args[0] : "input.txt";

var rawClues = new Dictionary<string, List<string>>();
foreach (var rawLine in File.ReadLines(inputPath))
{
    var line = rawLine.Trim();
    if (line.Length == 0)
        continue;

    var space = line.IndexOf(' ');
    if (space <= 0)
        throw new InvalidOperationException($"Invalid clue: '{line}'.");

    var name = line[..space];
    if (!rawClues.TryGetValue(name, out var list))
    {
        list = [];
        rawClues[name] = list;
    }

    list.Add(line);
}

if (rawClues.Count == 0)
    throw new InvalidOperationException("Input file is empty.");

var positions = new Dictionary<string, Point>();
var visiting = new HashSet<string>();

if (!TryResolve(target, out var shovel))
    throw new InvalidOperationException($"Could not resolve coordinates for '{target}'.");

Console.WriteLine($"Result: {shovel.X},{shovel.Y}");

bool TryResolve(string name, out Point position)
{
    if (positions.TryGetValue(name, out position))
        return true;

    if (!rawClues.TryGetValue(name, out var candidates) || !visiting.Add(name))
        return false;

    try
    {
        foreach (var candidate in candidates)
        {
            switch (Clue.Parse(candidate))
            {
                case Clue.At(_, var p):
                    positions[name] = position = p;
                    return true;

                case Clue.From(_, var origin, var offset) when TryResolve(origin, out var originPos):
                    positions[name] = position = originPos + offset;
                    return true;

                case Clue.Between(_, var first, var second)
                    when TryResolve(first, out var p1) && TryResolve(second, out var p2):
                    positions[name] = position = Point.Midpoint(p1, p2);
                    return true;
            }
        }
    }
    finally
    {
        visiting.Remove(name);
    }

    return false;
}

abstract record Clue(string Target)
{
    public static Clue Parse(string line) => line.Split(' ', StringSplitOptions.RemoveEmptyEntries) switch
    {
        [var name, "is", "at", var coords] => new At(name, Point.Parse(coords)),
        [var name, "is", var offset, "from", var origin] => new From(name, origin, Point.Parse(offset)),
        [var name, "is", "between", var first, "and", var second] => new Between(name, first, second),
        _ => throw new InvalidOperationException($"Invalid clue: '{line}'."),
    };

    public sealed record At(string target, Point Position) : Clue(target);

    public sealed record From(string target, string Origin, Point Offset) : Clue(target);

    public sealed record Between(string target, string First, string Second) : Clue(target);
}

readonly record struct Point(long X, long Y)
{
    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);

    public static Point Midpoint(Point a, Point b)
    {
        var sumX = a.X + b.X;
        var sumY = a.Y + b.Y;
        if ((sumX & 1) != 0 || (sumY & 1) != 0)
            throw new InvalidOperationException($"Midpoint between {a} and {b} is not an integer coordinate.");

        return new(sumX / 2, sumY / 2);
    }

    public static Point Parse(string s) => s.Split(',', 2) is [var x, var y]
        ? new(long.Parse(x), long.Parse(y))
        : throw new InvalidOperationException($"Invalid coordinate '{s}'.");
}
