var map = File.ReadAllLines("Input.txt").Select(line => line.ToCharArray()).ToArray();
var mapHeight = map.Length;
var mapWidth = map[0].Length;

bool IsOpenTowards(int x, int y, char[][] currentMap, bool allowDot, string direction)
{
    if (x < 0 || x >= mapWidth || y < 0 || y >= mapHeight)
        return false;

    var charAtPosition = currentMap[y][x];
    if (!allowDot && charAtPosition == '.')
        charAtPosition = '#';

    return direction switch
    {
        "up" => charAtPosition == 'L' || charAtPosition == 'J' || charAtPosition == '|' || charAtPosition == '.',
        "down" => charAtPosition == 'F' || charAtPosition == '7' || charAtPosition == '|' || charAtPosition == '.',
        "left" => charAtPosition == '7' || charAtPosition == 'J' || charAtPosition == '-' || charAtPosition == '.',
        "right" => charAtPosition == 'F' || charAtPosition == 'L' || charAtPosition == '-' || charAtPosition == '.',
        _ => false
    };
}

List<char> GetPossibleCollapses(int x, int y, char[][] currentMap, bool allowDot)
{
    if (currentMap[y][x] != '.')
    {
        return [currentMap[y][x]];
    }

    List<char> possibleChars = new();

    bool fixedConnectDown = IsOpenTowards(x, y + 1, currentMap, false, "up");
    bool fixedConnectUp = IsOpenTowards(x, y - 1, currentMap, false, "down");
    bool fixedConnectLeft = IsOpenTowards(x - 1, y, currentMap, false, "right");
    bool fixedConnectRight = IsOpenTowards(x + 1, y, currentMap, false, "left");

    bool connectDown = IsOpenTowards(x, y + 1, currentMap, allowDot, "up");
    bool connectUp = IsOpenTowards(x, y - 1, currentMap, allowDot, "down");
    bool connectLeft = IsOpenTowards(x - 1, y, currentMap, allowDot, "right");
    bool connectRight = IsOpenTowards(x + 1, y, currentMap, allowDot, "left");

    if (connectDown && connectUp && !fixedConnectLeft && !fixedConnectRight)
        possibleChars.Add('|');
    if (connectLeft && connectRight && !fixedConnectDown && !fixedConnectUp)
        possibleChars.Add('-');
    if (connectDown && connectRight && !fixedConnectUp && !fixedConnectLeft)
        possibleChars.Add('F');
    if (connectDown && connectLeft && !fixedConnectUp && !fixedConnectRight)
        possibleChars.Add('7');
    if (connectUp && connectRight && !fixedConnectDown && !fixedConnectLeft)
        possibleChars.Add('L');
    if (connectUp && connectLeft && !fixedConnectDown && !fixedConnectRight)
        possibleChars.Add('J');

    return possibleChars;
}

bool CollapseAtPosition(int x, int y, char[][] currentMap, bool allowDot, out char newChar)
{
    if (currentMap[y][x] != '.')
    {
        newChar = currentMap[y][x];
        return false;
    }

    List<char> possibleChars = GetPossibleCollapses(x, y, currentMap, allowDot);

    if (possibleChars.Count == 1)
    {
        newChar = possibleChars[0];
        return true;
    }

    newChar = currentMap[y][x];
    return false;
}

bool CollapseMap(char[][] currentMap)
{
    bool mapWasChanged = false;
    for (int y = 0; y < mapHeight; y++)
    {
        for (int x = 0; x < mapWidth; x++)
        {
            if (CollapseAtPosition(x, y, currentMap, true, out char newChar))
            {
                currentMap[y][x] = newChar;
                mapWasChanged = true;
            }
            else if (CollapseAtPosition(x, y, currentMap, false, out newChar))
            {
                currentMap[y][x] = newChar;
                mapWasChanged = true;
            }
        }
    }
    return mapWasChanged;
}

bool mapWasChanged = true;
while (mapWasChanged)
{
    mapWasChanged = CollapseMap(map);
    //PrintMap();
}

long GetPrintTime(char[][] currentMap)
{
    Dictionary<char, int> printTimes = new();
    printTimes.Add('#', 0);
    printTimes.Add('.', 0);
    printTimes.Add('|', 2);
    printTimes.Add('-', 3);
    printTimes.Add('F', 5);
    printTimes.Add('7', 7);
    printTimes.Add('L', 11);
    printTimes.Add('J', 13);

    long totalPrintTime = 0;
    for (int y = 0; y < mapHeight; y++)
    {
        for (int x = 0; x < mapWidth; x++)
        {
            var printFactor = 1 + y + 1000 * x;
            totalPrintTime += printTimes[currentMap[y][x]] * printFactor;
        }
    }
    return totalPrintTime;
}

Console.WriteLine($"Part 1: {GetPrintTime(map)}");

int targetLength = map.Select(line => line.Count(c => c != '#')).Sum();
Loop startLoop = new(0, 0, map[0][0]);
startLoop.positions.Add((0, 1, map[1][0]));
startLoop.Advance(map);

List<(Loop Loop, char[][] map)> queue = new();
queue.Add((startLoop, map));

while (queue.Count > 0)
{
    queue = queue.OrderBy(t => t.Loop.positions.Count).ToList();

    var (currentLoop, currentMap) = queue[^1];
    Console.WriteLine("Current loop length: " + currentLoop.positions.Count + " / " + targetLength);
    queue.RemoveAt(queue.Count - 1);

    var (nextX, nextY) = currentLoop.Advance(currentMap);
    List<char> possibleCollapses = GetPossibleCollapses(nextX, nextY, currentMap, true);

    foreach (var possibleChar in possibleCollapses)
    {
        char[][] newMap = currentMap.Select(line => line.ToArray()).ToArray();
        newMap[nextY][nextX] = possibleChar;
        while (CollapseMap(newMap)){}

        if (MapContainsUncollapsable(newMap))
        {
            continue;
        }

        if (MapContainsUnreachableDots(currentLoop, newMap))
        {
            continue;
        }

        Loop newLoop = currentLoop.Clone();
        newLoop.Advance(newMap);

        if (newLoop.isClosed)
        {
            if (newLoop.positions.Count == targetLength)
            {
                Console.WriteLine($"Part 2: {GetPrintTime(newMap)}");
                Environment.Exit(0);
            }
            continue;
        }

        queue.Add((newLoop, newMap));
    }
}

bool MapContainsUncollapsable(char[][] chars)
{
    for (int y = 0; y < mapHeight; y++)
    {
        for (int x = 0; x < mapWidth; x++)
        {
            if (chars[y][x] != '.') continue;

            if (GetPossibleCollapses(x, y, chars, true).Count == 0)
            {
                return true;
            }
        }
    }

    return false;
}

bool MapContainsUnreachableDots(Loop l, char[][] chars)
{
    var directions = new[]
    {
        (dx: 0, dy: -1, outgoing: "up", incoming: "down"),
        (dx: 0, dy: 1, outgoing: "down", incoming: "up"),
        (dx: -1, dy: 0, outgoing: "left", incoming: "right"),
        (dx: 1, dy: 0, outgoing: "right", incoming: "left")
    };

    var visited = new bool[mapHeight, mapWidth];
    var queue = new Queue<(int x, int y)>();
    foreach (var position in l.positions)
    {
        visited[position.y, position.x] = true;
    }

    var startPosition = l.GetNextPosition();
    queue.Enqueue(startPosition);

    while (queue.Count > 0)
    {
        var current = queue.Dequeue();

        foreach (var direction in directions)
        {
            var next = (x: current.x + direction.dx, y: current.y + direction.dy);

            if (IsOpenTowards(current.x, current.y, chars, true, direction.outgoing) &&
                IsOpenTowards(next.x, next.y, chars, true, direction.incoming) &&
                !visited[next.y, next.x])
            {
                visited[next.y, next.x] = true;
                queue.Enqueue(next);
            }
        }
    }

    for (int y = 0; y < mapHeight; y++)
    for (int x = 0; x < mapWidth; x++)
        if (chars[y][x] != '#' && !visited[y, x])
            return true;

    return false;
}

class Loop
{
    public List<(int x, int y, char c)> positions = new();
    public bool isClosed = false;

    public Loop(int startX, int startY, char startChar)
    {
        positions.Add((startX, startY, startChar));
    }

    public Loop Clone()
    {
        Loop newLoop = new(positions[0].x, positions[0].y, positions[0].c);
        for (int i = 1; i < positions.Count; i++)
        {
            newLoop.positions.Add(positions[i]);
        }
        newLoop.isClosed = isClosed;
        return newLoop;
    }

    public (int x, int y) GetNextPosition()
    {
        var (nx, ny, nc) = positions[^1]; //Last
        var (px, py, pc) = positions[^2]; //Second last

        if (nc == '-')
        {
            if (px == nx - 1)
                return (nx + 1, ny);
            if (px == nx + 1)
                return (nx - 1, ny);
            throw new Exception("Should not happen");
        }
        if (nc == '|')
        {
            if (py == ny - 1)
                return (nx, ny + 1);
            if (py == ny + 1)
                return (nx, ny - 1);
            throw new Exception("Should not happen");
        }
        if (nc == 'F')
        {
            if (px == nx + 1)
                return (nx, ny + 1);
            if (py == ny + 1)
                return (nx + 1, ny);
            throw new Exception("Should not happen");
        }
        if (nc == '7')
        {
            if (px == nx - 1)
                return (nx, ny + 1);
            if (py == ny + 1)
                return (nx - 1, ny);
            throw new Exception("Should not happen");
        }
        if (nc == 'L')
        {
            if (px == nx + 1)
                return (nx, ny - 1);
            if (py == ny - 1)
                return (nx + 1, ny);
            throw new Exception("Should not happen");
        }
        if (nc == 'J')
        {
            if (px == nx - 1)
                return (nx, ny - 1);
            if (py == ny - 1)
                return (nx - 1, ny);
            throw new Exception("Should not happen");
        }

        throw new Exception("Should not happen: " + nc);
    }

    public (int x, int y) Advance(char[][] currentMap)
    {
        (int x, int y) next = (positions[^1].x, positions[^1].y);
        char c = currentMap[positions[^1].y][positions[^1].x];
        while (c != '.')
        {
            next = GetNextPosition();
            if (next.x == positions[0].x && next.y == positions[0].y)
            {
                isClosed = true;
                return next;
            }
            c = currentMap[next.y][next.x];
            if (c == '.')
                break;

            positions.Add((next.x, next.y, c));
        }
        return next;
    }
}