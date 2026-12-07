using System.Text.RegularExpressions;

var (inputPath, maxValue) = args switch
{
    [] => ("input.txt", 9999L),
    [var single] when !File.Exists(single) && long.TryParse(single, out var limit) => ("input.txt", limit),
    [var path] => (path, 9999L),
    [var path, var limitArg, ..] => (path, long.Parse(limitArg)),
};

if (maxValue < 0)
    throw new InvalidOperationException("Max value must be non-negative.");

var line = File.ReadAllText(inputPath).Trim();
if (line.Length == 0)
    throw new InvalidOperationException("Input file is empty.");

var invalidText = Regex.Replace(line, @"\[[^\[\]]+\]", "").Trim();
if (invalidText.Length > 0)
    throw new InvalidOperationException($"Unexpected input outside brackets: '{invalidText}'.");

var buttons = Regex.Matches(line, @"\[([^\[\]]+)\]")
    .Select(m => Button.Parse(m.Groups[1].Value))
    .ToArray();

HashSet<long> visited = [0];
long[] frontier = [0];
var maxDepth = 0;

while (frontier.Length > 0)
{
    frontier = frontier
        .SelectMany(value => buttons.Select(button => button.Apply(value)))
        .Where(next => next >= 0 && next <= maxValue && visited.Add(next))
        .ToArray();

    if (frontier.Length > 0)
        maxDepth++;
}

var sum = visited.Sum();
Console.WriteLine($"Buttons: {buttons.Length}, MaxValue: {maxValue}, MaxDepth: {maxDepth}, Distinct: {visited.Count}");
Console.WriteLine($"Result: {sum}");

abstract record Button
{
    public abstract long Apply(long state);

    public static Button Parse(string token) => token switch
    {
        "oct" => new Octal(),
        "bksp" => new Backspace(),
        ['*', .. var arg] => new Multiply(ParseLong(arg)),
        ['/', .. var arg] => ParseLong(arg) is > 0 and var divisor
            ? new Divide(divisor)
            : throw new InvalidOperationException("Division by zero is not allowed."),
        var s when s.Split("->") is [var from, var to] && IsDigits(from) && IsDigits(to) => new Replace(from, to),
        var digits when IsDigits(digits) => new Append(digits),
        _ => throw new InvalidOperationException($"Unknown instruction '[{token}]'."),
    };

    private static bool IsDigits(string s) => s.Length > 0 && s.All(char.IsAsciiDigit);

    private static long ParseLong(string s) => IsDigits(s)
        ? long.Parse(s)
        : throw new InvalidOperationException($"Expected ASCII digits, got '{s}'.");

    sealed record Append(string Digits) : Button
    {
        private readonly long _value = long.Parse(Digits);
        private readonly long _scale = Digits.Aggregate(1L, (acc, _) => checked(acc * 10));

        public override long Apply(long state) => checked(state == 0 ? _value : state * _scale + _value);
    }

    sealed record Multiply(long Factor) : Button
    {
        public override long Apply(long state) => checked(state * Factor);
    }

    sealed record Divide(long Divisor) : Button
    {
        public override long Apply(long state) => state / Divisor;
    }

    sealed record Replace(string From, string To) : Button
    {
        public override long Apply(long state)
        {
            var text = state.ToString();
            if (!text.Contains(From, StringComparison.Ordinal))
                return state;

            return long.TryParse(text.Replace(From, To, StringComparison.Ordinal), out var parsed)
                ? parsed
                : -1;
        }
    }

    sealed record Octal : Button
    {
        public override long Apply(long state) => long.Parse(Convert.ToString(state, 8));
    }

    sealed record Backspace : Button
    {
        public override long Apply(long state) => state / 10;
    }
}
