var data = await File.ReadAllTextAsync("Input.txt");

short[] numbers = data.Split(Environment.NewLine).Select(short.Parse).ToArray();

Dictionary<short, int> counts = new();

foreach (var number in numbers)
{
    counts.TryAdd(number, 0);
    counts[number]++;
}

var result = counts.OrderByDescending(x => x.Value).Select(x => x.Key).ToArray();

Console.WriteLine("Part 1: " + (result[0] * result[1] * result[2]));
Console.WriteLine("Part 2: " + (result[^1] * result[^2] * result[^3]));