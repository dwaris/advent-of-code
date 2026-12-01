var counts = new Dictionary<long, int>();

foreach (var line in File.ReadLines("input.txt"))
{
    if (string.IsNullOrWhiteSpace(line))
        continue;

    var number = long.Parse(line.Trim());
    counts[number] = counts.GetValueOrDefault(number) + 1;
}

var top3 = counts
    .OrderByDescending(kv => kv.Value)
    .Take(3)
    .ToList();

var result = top3.Aggregate(1L, (acc, kv) => acc * kv.Key);

foreach (var (number, count) in top3)
{
    Console.WriteLine($"{number}: {count}");
}

Console.WriteLine($"Result: {result}");
