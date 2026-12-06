var orders = await File.ReadAllTextAsync("Input.txt");

Console.WriteLine("Part 1: " + ExecuteRobotProgram(orders));

//Arrange instructions of first all r, then all v, b, g, y then o
var arrangedOrders = orders.Where(x => x == 'r')
        .Concat(orders.Where(x => x == 'v'))
        .Concat(orders.Where(x => x == 'b'))
        .Concat(orders.Where(x => x == 'g'))
        .Concat(orders.Where(x => x == 'y'))
        .Concat(orders.Where(x => x == 'o')).ToArray();

Console.WriteLine("Part 2: " + ExecuteRobotProgram(arrangedOrders));

int ExecuteRobotProgram(IEnumerable<char> s)
{
    var waypoints = "roygbvroygbv";
    var currentPosition = 'r';
    var distance = 0;
    foreach (var order in s)
    {
        var positionCurrent = waypoints.IndexOf(currentPosition);
        var positionNext = waypoints.IndexOf(order, positionCurrent + 1);
        distance += positionNext - positionCurrent;
        currentPosition = order;
    }

    return distance;
}