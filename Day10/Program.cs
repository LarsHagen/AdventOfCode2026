var input = File.ReadAllText("Input.txt");
List<string> regions = input.Split("\n\n", StringSplitOptions.RemoveEmptyEntries).ToList();

long part1 = 1;
long part2 = 1;
foreach (var region in regions)
{
    var regionObj = new Region(region);
    part1 *= regionObj.ShortestPathToShelter();
    var p2 = regionObj.BroadcastSolve();
    Console.WriteLine(p2);
    part2 *= p2;
}
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");


class Region
{
    public int sectionCount;
    public string[] regionMap;
    public List<RegionSection> sections;

    public Region(string input)
    {
        sectionCount = input.Count(c => c == '@');
        regionMap = input.Split("\n", StringSplitOptions.RemoveEmptyEntries);
        var sectionWidth = regionMap[0].Length / sectionCount;

        sections = new List<RegionSection>();
        for (int i = 0; i < sectionCount; i++)
        {
            var section = new RegionSection(i * sectionWidth, sectionWidth + 1, this);
            sections.Add(section);
        }
    }

    public int ShortestPathToShelter()
    {
        return sections.Sum(section => section.ShortestPathToShelter((1,1)));
    }

    public int ShortestPathToShelter(List<(int x, int y)> robotPositions)
    {
        /*int sum = 0;
        for (int i = 0; i < robotPositions.Count; i++)
        {
            sum += sections[i].ShortestPathToShelter(robotPositions[i]);
        }
        return sum;*/

        var minStepsToShelter = int.MinValue;
        for (int i = 0; i < sectionCount; i++)
        {
            var section = sections[i];
            var stepsToShelter = section.ShortestPathToShelter(robotPositions[i]);
            minStepsToShelter = Math.Max(minStepsToShelter, stepsToShelter);
        }
        return minStepsToShelter;
    }

    public int BroadcastSolve()
    {
        int theoreticalMinSteps = 0;

        List<(List<(int x, int y)> robotPositions, int steps, int minStepsLeft)> queue = new ();
        List<(int x, int y)> initialPositions = sections.Select(_ => (x: 1, y: 1)).ToList();
        queue.Add((initialPositions, 0, ShortestPathToShelter(initialPositions)));

        HashSet<string> visitedStates = new HashSet<string>();

        while (queue.Count > 0)
        {
            queue = queue.OrderBy(item => item.steps + item.minStepsLeft).ToList();
            var current = queue[0];
            queue.RemoveAt(0);

            if (current.steps + current.minStepsLeft > theoreticalMinSteps)
            {
                theoreticalMinSteps = current.steps + current.minStepsLeft;
                Console.WriteLine($"Theoretical min steps is now: {theoreticalMinSteps}");
            }

            string stateKey = string.Join(";", current.robotPositions.Select(pos => $"{pos.x},{pos.y}"));
            if (!visitedStates.Add(stateKey))
            {
                continue;
            }

            //If all robots are at the shelter, return the number of steps
            if (current.robotPositions.All(pos => pos.x == sections[0].sectionMap[0].Length - 2 && pos.y == regionMap.Length - 2))
            {
                return current.steps;
            }

            var directions = new[] { (dx: 0, dy: -1), (dx: 0, dy: 1), (dx: -1, dy: 0), (dx: 1, dy: 0) };
            foreach (var dir in directions)
            {
                var newPositions = new List<(int x, int y)>();
                for (int i = 0; i < sectionCount; i++)
                {
                    var section = sections[i];
                    var newPosition = section.HandleBroadcastMove(current.robotPositions[i], dir);
                    newPositions.Add(newPosition);
                }

                queue.Add((newPositions, current.steps + 1, ShortestPathToShelter(newPositions)));
            }
        }

        throw new Exception();
    }
}

class RegionSection
{
    public string[] sectionMap;

    public RegionSection(int x, int width, Region region)
    {
        sectionMap = region.regionMap.Select(line => line.Substring(x, width)).ToArray();
    }

    public (int x, int y) HandleBroadcastMove((int x, int y) position, (int dx, int dy) direction)
    {
        (int x, int y) nextPosition = (position.x + direction.dx, position.y + direction.dy);
        var charAtNewPosition = sectionMap[nextPosition.y][nextPosition.x];
        if (charAtNewPosition == '#')
        {
            return position;
        }
        return (nextPosition.x, nextPosition.y);
    }

    public int ShortestPathToShelter((int x, int y) robot)
    {
        var shelter = (x: sectionMap[0].Length - 2, y: sectionMap.Length - 2);

        var queue = new Queue<(int x, int y, int steps)>();
        queue.Enqueue((robot.x, robot.y, 0));
        var visited = new HashSet<(int x, int y)>();
        visited.Add((robot.x, robot.y));

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current.x == shelter.x && current.y == shelter.y)
            {
                return current.steps;
            }

            foreach (var dir in new[] { (dx: 0, dy: -1), (dx: 0, dy: 1), (dx: -1, dy: 0), (dx: 1, dy: 0) })
            {
                var next = (x: current.x + dir.dx, y: current.y + dir.dy);

                if (sectionMap[next.y][next.x] == '#')
                {
                    continue;
                }
                if (visited.Contains(next))
                {
                    continue;
                }

                visited.Add(next);
                queue.Enqueue((next.x, next.y, current.steps + 1));
            }
        }

        throw new Exception();
    }
}