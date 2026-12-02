const string colors = "roygbv";

var input = args.Length > 0
    ? args[0].Trim()
    : File.ReadAllText("input.txt").Trim();

int currentColor = -1;
long result = 0;

foreach (var ch in input)
{
    var target = colors.IndexOf(ch);
    if (target < 0)
        throw new InvalidOperationException($"Unknown color '{ch}'.");

    if (currentColor < 0)
    {
        result += target;
    }
    else
    {
        var step = (target - currentColor + colors.Length) % colors.Length;
        if (step == 0)
            step = colors.Length;

        result += step;
    }

    currentColor = target;
}

Console.WriteLine($"Result: {result}");
