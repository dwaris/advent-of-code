const string colors = "roygbv";

var input = args.Length > 0
    ? args[0].Trim()
    : File.ReadAllText("input.txt").Trim();

var counts = new int[colors.Length];
foreach (var ch in input)
{
    var index = colors.IndexOf(ch);
    if (index < 0)
        throw new InvalidOperationException($"Unknown color '{ch}'.");

    counts[index]++;
}

var remaining = input.Length;
var currentColor = 0; // start at 'r'
long result = 0;

while (remaining > 0)
{
    var bestColor = -1;
    var bestDistance = -1;

    for (var color = 0; color < colors.Length; color++)
    {
        if (counts[color] == 0)
            continue;

        var distance = (color - currentColor + colors.Length) % colors.Length;
        if (distance == 0)
            distance = colors.Length;

        if (distance > bestDistance)
        {
            bestDistance = distance;
            bestColor = color;
        }
    }

    counts[bestColor]--;
    remaining--;
    currentColor = bestColor;
    result += bestDistance;
}

Console.WriteLine($"Result: {result}");
