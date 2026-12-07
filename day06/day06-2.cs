var (inputPath, target1, target2, target3, targetId) = args switch
{
    [] => ("input.txt", new Point(47, 30), new Point(29, 59), new Point(56, 35), 2026),
    [var path] => (path, new Point(47, 30), new Point(29, 59), new Point(56, 35), 2026),
    [var path, var p1, var p2, var p3, var target] =>
        (path, Point.Parse(p1), Point.Parse(p2), Point.Parse(p3), int.Parse(target)),
    _ => throw new InvalidOperationException("Usage: day06-2.cs [inputPath [x1,y1 x2,y2 x3,y3 targetId]]"),
};

var lines = File.ReadAllLines(inputPath)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

if (lines.Length == 0)
    throw new InvalidOperationException("Input file is empty.");

var adj = ParseGraph(lines);
var grid = UnfoldGrid(adj);

var rows = grid.GetLength(0);
var cols = grid.GetLength(1);

var positions = new Dictionary<int, Point>(adj.Count);
for (var r = 0; r < rows; r++)
{
    for (var c = 0; c < cols; c++)
        positions[grid[r, c]] = new Point(r, c);
}

foreach (var requiredId in new[] { 1, 2, 3, targetId })
{
    if (!positions.ContainsKey(requiredId))
        throw new InvalidOperationException($"Light ID {requiredId} not found in grid.");
}

var (transform, offset) = FindAlignment(
    positions[1], target1,
    positions[2], target2,
    positions[3], target3);

var localTarget = positions[targetId];
var worldTarget = transform(localTarget) + offset;

Console.WriteLine($"Result: {worldTarget.X},{worldTarget.Y}");

static (Func<Point, Point> Transform, Point Offset) FindAlignment(
    Point p1, Point target1,
    Point p2, Point target2,
    Point p3, Point target3)
{
    Func<Point, Point>[] orientations =
    [
        p => p,
        p => new(p.X, -p.Y),
        p => new(-p.X, p.Y),
        p => new(-p.X, -p.Y),
        p => new(p.Y, p.X),
        p => new(p.Y, -p.X),
        p => new(-p.Y, p.X),
        p => new(-p.Y, -p.X),
    ];

    var matches = orientations
        .Select(t => (Transform: t, Offset: target1 - t(p1)))
        .Where(m => m.Transform(p2) + m.Offset == target2 && m.Transform(p3) + m.Offset == target3)
        .ToArray();

    if (matches.Length != 1)
        throw new InvalidOperationException($"Expected exactly 1 valid orientation, found {matches.Length}.");

    return matches[0];
}

static Dictionary<int, HashSet<int>> ParseGraph(string[] lines)
{
    var adj = new Dictionary<int, HashSet<int>>();

    foreach (var line in lines)
    {
        if (line.Split('-', 2) is not [var left, var right])
            throw new InvalidOperationException($"Invalid line format: '{line}'.");

        var u = int.Parse(left.Trim());
        foreach (var part in right.Split(','))
        {
            var v = int.Parse(part.Trim());
            AddEdge(adj, u, v);
            AddEdge(adj, v, u);
        }
    }

    return adj;

    static void AddEdge(Dictionary<int, HashSet<int>> graph, int a, int b)
    {
        if (!graph.TryGetValue(a, out var neighbors))
        {
            neighbors = [];
            graph[a] = neighbors;
        }

        neighbors.Add(b);
    }
}

static int[,] UnfoldGrid(Dictionary<int, HashSet<int>> adj)
{
    var corners = adj.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToArray();
    if (corners.Length != 4)
        throw new InvalidOperationException($"Expected 4 corner nodes (degree 2), found {corners.Length}.");

    var topLeft = corners[0];
    var distFromTopLeft = BfsDistances(adj, topLeft);
    if (distFromTopLeft.Count != adj.Count)
        throw new InvalidOperationException($"Graph is disconnected: reached {distFromTopLeft.Count} of {adj.Count} nodes.");

    if (corners.Skip(1).OrderBy(c => distFromTopLeft[c]).ToArray() is not [var topRight, var bottomLeft, var bottomRight])
        throw new InvalidOperationException("Failed to order corners.");

    if (distFromTopLeft[topRight] + distFromTopLeft[bottomLeft] != distFromTopLeft[bottomRight])
        throw new InvalidOperationException("Corner distances do not form a valid rectangle.");

    var cols = distFromTopLeft[topRight] + 1;
    var rows = distFromTopLeft[bottomLeft] + 1;
    if (rows * cols != adj.Count)
        throw new InvalidOperationException($"Grid size {rows}x{cols} does not match node count {adj.Count}.");

    var distFromTopRight = BfsDistances(adj, topRight);
    var grid = new int[rows, cols];
    var occupied = new bool[rows, cols];

    foreach (var node in adj.Keys)
    {
        var d0 = distFromTopLeft[node];
        var d1 = distFromTopRight[node];
        var r2 = d0 + d1 - (cols - 1);
        var c2 = d0 - d1 + (cols - 1);

        if ((r2 & 1) != 0 || (c2 & 1) != 0)
            throw new InvalidOperationException($"Node {node} has non-integer grid coordinates.");

        var r = r2 / 2;
        var c = c2 / 2;
        if (r < 0 || r >= rows || c < 0 || c >= cols)
            throw new InvalidOperationException($"Node {node} mapped out of bounds to ({r}, {c}).");

        if (occupied[r, c])
            throw new InvalidOperationException($"Duplicate node placement at ({r}, {c}).");

        grid[r, c] = node;
        occupied[r, c] = true;
    }

    return grid;
}

static Dictionary<int, int> BfsDistances(Dictionary<int, HashSet<int>> adj, int start)
{
    var dist = new Dictionary<int, int> { [start] = 0 };
    var queue = new Queue<int>();
    queue.Enqueue(start);

    while (queue.Count > 0)
    {
        var cur = queue.Dequeue();
        var nextDist = dist[cur] + 1;

        foreach (var next in adj[cur])
        {
            if (dist.TryAdd(next, nextDist))
                queue.Enqueue(next);
        }
    }

    return dist;
}

readonly record struct Point(int X, int Y)
{
    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);

    public static Point Parse(string s) => s.Split(',', 2) is [var x, var y]
        ? new(int.Parse(x.Trim()), int.Parse(y.Trim()))
        : throw new InvalidOperationException($"Invalid coordinate '{s}'.");
}
