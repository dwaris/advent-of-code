var counts = new Dictionary<long, int>();

foreach (var line in File.ReadLines("input.txt"))
{
    if (string.IsNullOrWhiteSpace(line))
        continue;

    var number = long.Parse(line.Trim());
    counts[number] = counts.GetValueOrDefault(number) + 1;
}

var bottom3 = counts
    .OrderBy(kv => kv.Value)
    .Take(3)
    .ToList();

var result = bottom3.Aggregate(1L, (acc, kv) => acc * kv.Key);

foreach (var (number, count) in bottom3)
{
    Console.WriteLine($"{number}: {count}");
}

Console.WriteLine($"Result: {result}");
