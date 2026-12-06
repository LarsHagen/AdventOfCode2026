var map = File.ReadAllLines("Input.txt");

int squareCount = 0;

for (var y = 0; y < map.Length; y++)
{
    for (var x = 0; x < map[0].Length; x++)
    {
        var c = map[y][x];
        if (c == '.') continue;

        List<int> candidates = new();
        for (int x2 = x + 1; x2 < map.Length; x2++)
        {
            if (map[y][x2] == '.') continue;
            candidates.Add(x2 - x);
        }

        foreach (var candidate in candidates)
        {
            if (y + candidate >= map.Length) continue;
            if (map[y + candidate][x] == '.') continue;
            if (map[y + candidate][x + candidate] == '.') continue;
            squareCount++;
        }
    }
}

Console.WriteLine($"Part 1: {squareCount}");

squareCount = 0;
for (var y = 0; y < map.Length; y++)
{
    for (var x = 0; x < map[0].Length; x++)
    {
        var c = map[y][x];
        if (c == '.') continue;

        List<(int x, int y)> candidates = new();
        for (int x2 = x + 1; x2 < map.Length; x2++)
        {
            for (int y2 = y; y2 < map.Length; y2++)
            {
                if (map[y2][x2] == '.') continue;
                candidates.Add((x2 - x, y2 - y));
            }
        }

        foreach (var candidate in candidates)
        {
            var cornerA = (x, y);
            var cornerB = (x + candidate.x, y + candidate.y);
            var cornerC = (cornerA.x - candidate.y, cornerA.y + candidate.x);
            var cornerD = (cornerB.Item1 - candidate.y, cornerB.Item2 + candidate.x);

            if (cornerC.Item1 < 0 || cornerC.Item2 >= map.Length) continue;
            if (map[cornerC.Item2][cornerC.Item1] == '.') continue;
            if (cornerD.Item1 < 0 || cornerD.Item2 >= map.Length) continue;
            if (map[cornerD.Item2][cornerD.Item1] == '.') continue;

            squareCount++;
        }
    }
}

Console.WriteLine($"Part 2: {squareCount}");