var inputPath = args.Length > 0 ? args[0] : "input.txt";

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
if (rows % 2 == 0 || cols % 2 == 0)
    throw new InvalidOperationException($"Grid dimensions {rows}x{cols} do not have a unique middle node.");

var middle = grid[rows / 2, cols / 2];
Console.WriteLine($"Result: {middle}");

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
