var inputPath = args.Length > 0 ? args[0] : "input.txt";
var target = args.Length > 1 ? args[1] : "X";

var lines = File.ReadAllLines(inputPath)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

if (lines.Length == 0)
    throw new InvalidOperationException("Input file is empty.");

var clues = lines.Select(Clue.Parse).ToArray();
var component = ExtractComponent(clues, target);
var componentClues = clues.Where(c => component.Contains(c.Target)).ToArray();

var pos = SolveTarget(component, componentClues, target);
Console.WriteLine($"Result: {pos.X},{pos.Y}");

static HashSet<string> ExtractComponent(Clue[] clues, string target)
{
    var adj = new Dictionary<string, HashSet<string>>();

    foreach (var clue in clues)
    {
        EnsureNode(adj, clue.Target);
        switch (clue)
        {
            case Clue.From(_, var origin, _):
                Link(adj, clue.Target, origin);
                break;

            case Clue.Between(_, var first, var second):
                Link(adj, clue.Target, first);
                Link(adj, clue.Target, second);
                break;
        }
    }

    if (!adj.ContainsKey(target))
        throw new InvalidOperationException($"Location '{target}' not found in input.");

    HashSet<string> component = [target];
    var queue = new Queue<string>();
    queue.Enqueue(target);

    while (queue.Count > 0)
    {
        var cur = queue.Dequeue();
        foreach (var next in adj[cur])
        {
            if (component.Add(next))
                queue.Enqueue(next);
        }
    }

    return component;

    static void EnsureNode(Dictionary<string, HashSet<string>> graph, string node)
    {
        if (!graph.ContainsKey(node))
            graph[node] = [];
    }

    static void Link(Dictionary<string, HashSet<string>> graph, string a, string b)
    {
        EnsureNode(graph, a);
        EnsureNode(graph, b);
        graph[a].Add(b);
        graph[b].Add(a);
    }
}

static Point SolveTarget(HashSet<string> component, Clue[] clues, string target)
{
    const double pivotEps = 1e-9;
    const double tol = 1e-6;

    var varIndex = new Dictionary<string, int>(component.Count);
    foreach (var name in component)
        varIndex[name] = varIndex.Count;

    var nVars = varIndex.Count;
    var nEqs = clues.Length;
    var matrix = new double[nEqs][];

    for (var i = 0; i < nEqs; i++)
    {
        var row = new double[nVars + 2];
        switch (clues[i])
        {
            case Clue.At(var a, var p):
                row[varIndex[a]] += 1;
                row[nVars] = p.X;
                row[nVars + 1] = p.Y;
                break;

            case Clue.From(var a, var b, var d):
                row[varIndex[a]] += 1;
                row[varIndex[b]] -= 1;
                row[nVars] = d.X;
                row[nVars + 1] = d.Y;
                break;

            case Clue.Between(var a, var b, var c):
                row[varIndex[a]] += 2;
                row[varIndex[b]] -= 1;
                row[varIndex[c]] -= 1;
                break;
        }

        matrix[i] = row;
    }

    var pivotRowForCol = new int[nVars];
    Array.Fill(pivotRowForCol, -1);

    var pivotRow = 0;
    for (var c = 0; c < nVars && pivotRow < nEqs; c++)
    {
        var best = pivotRow;
        var bestAbs = Math.Abs(matrix[pivotRow][c]);
        for (var i = pivotRow + 1; i < nEqs; i++)
        {
            var abs = Math.Abs(matrix[i][c]);
            if (abs > bestAbs)
            {
                bestAbs = abs;
                best = i;
            }
        }

        if (bestAbs <= pivotEps)
            continue;

        (matrix[pivotRow], matrix[best]) = (matrix[best], matrix[pivotRow]);

        var pivot = matrix[pivotRow][c];
        for (var j = c; j <= nVars + 1; j++)
            matrix[pivotRow][j] /= pivot;

        for (var i = 0; i < nEqs; i++)
        {
            if (i == pivotRow || Math.Abs(matrix[i][c]) <= 1e-12)
                continue;

            var factor = matrix[i][c];
            for (var j = c; j <= nVars + 1; j++)
                matrix[i][j] -= factor * matrix[pivotRow][j];
        }

        pivotRowForCol[c] = pivotRow;
        pivotRow++;
    }

    for (var i = pivotRow; i < nEqs; i++)
    {
        if (Math.Abs(matrix[i][nVars]) > tol || Math.Abs(matrix[i][nVars + 1]) > tol)
            throw new InvalidOperationException("Clues contain inconsistent equations.");
    }

    var targetCol = varIndex[target];
    var rowIdx = pivotRowForCol[targetCol];
    if (rowIdx < 0)
        throw new InvalidOperationException($"Location '{target}' is underdetermined (free variable).");

    for (var j = 0; j < nVars; j++)
    {
        if (j != targetCol && Math.Abs(matrix[rowIdx][j]) > tol)
            throw new InvalidOperationException($"Location '{target}' depends on free variables and is not uniquely determined.");
    }

    var rx = matrix[rowIdx][nVars];
    var ry = matrix[rowIdx][nVars + 1];
    var x = (long)Math.Round(rx);
    var y = (long)Math.Round(ry);

    if (Math.Abs(rx - x) > tol || Math.Abs(ry - y) > tol)
        throw new InvalidOperationException($"Solved coordinates for '{target}' are non-integer: ({rx}, {ry}).");

    return new Point(x, y);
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
    public static Point Parse(string s) => s.Split(',', 2) is [var x, var y]
        ? new(long.Parse(x), long.Parse(y))
        : throw new InvalidOperationException($"Invalid coordinate '{s}'.");
}
