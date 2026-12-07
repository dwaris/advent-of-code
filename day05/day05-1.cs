using System.Text.RegularExpressions;

var (inputPath, maxPresses) = args switch
{
    [] => ("input.txt", 3),
    [var single] when !File.Exists(single) && int.TryParse(single, out var presses) => ("input.txt", presses),
    [var path] => (path, 3),
    [var path, var pressesArg, ..] => (path, int.Parse(pressesArg)),
};

if (maxPresses < 0)
    throw new InvalidOperationException("Max presses must be non-negative.");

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

for (var step = 0; step < maxPresses && frontier.Length > 0; step++)
{
    frontier = frontier
        .SelectMany(value => buttons.Select(button => button.Apply(value)))
        .Where(visited.Add)
        .ToArray();
}

var sum = visited.Sum();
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
            return text.Contains(From, StringComparison.Ordinal)
                ? long.Parse(text.Replace(From, To, StringComparison.Ordinal))
                : state;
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
