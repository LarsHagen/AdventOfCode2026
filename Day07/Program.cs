using Google.OrTools.LinearSolver;

var instructions = File.ReadAllLines("Input.txt");

Solver solver = Solver.CreateSolver("GLOP");
Dictionary<string, Variable> variables = new Dictionary<string, Variable>();

foreach (var instruction in instructions)
{
    var nodeName = instruction.Split(' ')[0];

    if (instruction.Contains("from"))
    {
        var fromNodeName = instruction.Split(' ')[^1];
        var coordinates = instruction
            .Replace(nodeName + " is ", "")
            .Replace(" from " + fromNodeName, "")
            .Split(',').Select(x => int.Parse(x.Trim())).ToArray();

        AddOffsetConstraint(nodeName, fromNodeName, coordinates[0], coordinates[1]);
    }
    if (instruction.Contains("between"))
    {
        var betweenNames = instruction
            .Replace(nodeName + " is between ", "")
            .Split(" and ");
        AddBetweenConstraint(nodeName, betweenNames[0].Trim(), betweenNames[1].Trim());
    }
    if (instruction.Contains("is at"))
    {
        var coordinates = instruction
            .Replace(nodeName + " is at ", "")
            .Split(',').Select(x => int.Parse(x.Trim())).ToArray();
        AddIsAtConstraint(nodeName, coordinates[0], coordinates[1]);
    }
}

var resultStatus = solver.Solve();
Console.WriteLine("Solver status: " + resultStatus);
Console.WriteLine("Part 1: " + GetSolutionValue("SHOVEL"));
Console.WriteLine("Part 2: " + GetSolutionValue("X"));
return;

string GetSolutionValue(string nodeName)
{
    return variables[nodeName + "_X"].SolutionValue() + "," + variables[nodeName + "_Y"].SolutionValue();
}


void CreateVariableIfNotExists(string nodeName)
{
    if (!variables.ContainsKey(nodeName + "_X"))
        variables[nodeName + "_X"] = solver.MakeIntVar(double.NegativeInfinity, double.PositiveInfinity, nodeName + "_X");
    if (!variables.ContainsKey(nodeName + "_Y"))
        variables[nodeName + "_Y"] = solver.MakeIntVar(double.NegativeInfinity, double.PositiveInfinity, nodeName + "_Y");

    solver.MakeIntVar(double.NegativeInfinity, double.PositiveInfinity, nodeName + "_X");
    solver.MakeIntVar(double.NegativeInfinity, double.PositiveInfinity, nodeName + "_X");
    solver.MakeIntVar(double.NegativeInfinity, double.PositiveInfinity, nodeName + "_X");
}

void AddOffsetConstraint(string nodeName, string fromNodeName, int offsetX, int offsetY)
{
    CreateVariableIfNotExists(nodeName);
    CreateVariableIfNotExists(fromNodeName);

    solver.Add(variables[nodeName + "_X"] == variables[fromNodeName + "_X"] + offsetX);
    solver.Add(variables[nodeName + "_Y"] == variables[fromNodeName + "_Y"] + offsetY);
}

void AddBetweenConstraint(string nodeName, string betweenNodeA, string betweenNodeB)
{
    CreateVariableIfNotExists(nodeName);
    CreateVariableIfNotExists(betweenNodeA);
    CreateVariableIfNotExists(betweenNodeB);

    solver.Add(variables[nodeName + "_X"] == (variables[betweenNodeA + "_X"] + variables[betweenNodeB + "_X"]) / 2);
    solver.Add(variables[nodeName + "_Y"] == (variables[betweenNodeA + "_Y"] + variables[betweenNodeB + "_Y"]) / 2);
}

void AddIsAtConstraint(string nodeName, int x, int y)
{
    CreateVariableIfNotExists(nodeName);

    solver.Add(variables[nodeName + "_X"] == x);
    solver.Add(variables[nodeName + "_Y"] == y);
}