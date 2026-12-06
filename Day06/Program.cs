using System.Numerics;

var input = File.ReadAllLines("Input.txt");

//Build node graph
foreach (var line in input)
{
    var uuid = int.Parse(line.Split('-')[0]);
    var uuidConnections = line.Split('-')[1].Split(',').Select(int.Parse).ToList();
    if (!LightNode.AllNodes.TryGetValue(uuid, out var node))
    {
        node = new LightNode(uuid);
    }
    node.AddConnections(uuidConnections);
}
int gridSize = (int)Math.Sqrt(LightNode.AllNodes.Count);

//Find first corner and set it to (0,0)
var workingNode = LightNode.AllNodes.Values.First(x => x.PositionType == LightNode.GridPosition.Corner);
workingNode.Position = (0, 0);

//Unfold along x
for (int x = 1; x < gridSize; x++)
{
    workingNode = workingNode.Connections
        .First(x => x.Position == (-1,-1) && x.PositionType != LightNode.GridPosition.Center);
    workingNode.Position = (x, 0);
}

//Unfold along y
for (int y = 0; y < gridSize-1; y++)
{
    for (int x = 0; x < gridSize; x++)
    {
        var nodeAtPosition = LightNode.AllNodes.Values.First(n => n.Position == (x, y));
        var nodeBelow = nodeAtPosition.Connections.First(n => n.Position == (-1,-1));
        nodeBelow.Position = (x, y + 1);
    }
}

var center = LightNode.AllNodes.Values.First(x => x.Position == (gridSize / 2, gridSize / 2));
Console.WriteLine($"Part 1: {center.Uuid}");

var matrix = GetPartTwoTransformationMatrix();
var nodeToTransform = LightNode.AllNodes[2026];
//var nodeToTransform = LightNode.AllNodes[7];
var transformedNode = Vector2.Transform(new Vector2(nodeToTransform.Position.x, nodeToTransform.Position.y), matrix);
Console.WriteLine($"Part 2: {transformedNode.X},{transformedNode.Y}");


static Matrix3x2 GetPartTwoTransformationMatrix()
{
    (int x, int y) node1Position = LightNode.AllNodes[1].Position;
    (int x, int y) node2Position = LightNode.AllNodes[2].Position;
    (int x, int y) node3Position = LightNode.AllNodes[3].Position;
    (int x, int y) node1TargetPosition = (47, 30);
    (int x, int y) node2TargetPosition = (29, 59);
    (int x, int y) node3TargetPosition = (56, 35);
    /*(int x, int y) node1TargetPosition = (11, 20);
    (int x, int y) node2TargetPosition = (10, 22);
    (int x, int y) node3TargetPosition = (12, 20);*/

    //Define the two spanning edge vectors for source and target
    (int x, int y) sourceV1 = (node2Position.x - node1Position.x, node2Position.y - node1Position.y);
    (int x, int y) sourceV2 = (node3Position.x - node1Position.x, node3Position.y - node1Position.y);

    (int x, int y) targetV1 = (node2TargetPosition.x - node1TargetPosition.x, node2TargetPosition.y - node1TargetPosition.y);
    (int x, int y) targetV2 = (node3TargetPosition.x - node1TargetPosition.x, node3TargetPosition.y - node1TargetPosition.y);

    // Build 3x2 affine matrices for source
    Matrix3x2 S = new Matrix3x2(
        sourceV1.x, sourceV1.y,
        sourceV2.x, sourceV2.y,
        node1Position.x, node1Position.y
    );
//Build 3x2 affine matrices for target
    Matrix3x2 T = new Matrix3x2(
        targetV1.x, targetV1.y,
        targetV2.x, targetV2.y,
        node1TargetPosition.x, node1TargetPosition.y
    );

    //Transformation matrix M that maps source points to target points: (M = S^-1 * T)
    Matrix3x2.Invert(S, out Matrix3x2 S_inv);
    return S_inv * T;
}


class LightNode
{
    public static Dictionary<int, LightNode> AllNodes { get; } = new();

    public int Uuid { get; }
    public HashSet<LightNode> Connections { get; } = new();
    public enum GridPosition { Corner = 2, Edge = 3, Center = 4 }
    public GridPosition PositionType => (GridPosition)Connections.Count;
    public (int x, int y) Position { get; set; } = (-1,-1);

    public LightNode(int uuid)
    {
        Uuid = uuid;
        AllNodes.Add(uuid, this);
    }

    public void AddConnections(List<int> uuidConnections)
    {
        foreach (var uuid in uuidConnections)
        {
            if (!AllNodes.TryGetValue(uuid, out var node))
                node = new LightNode(uuid);

            Connections.Add(node);
            node.Connections.Add(this);
        }
    }
}