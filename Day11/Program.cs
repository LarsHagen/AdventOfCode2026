var lines = File.ReadAllLines("Input.txt");
List<Instruction> instructions = new();
foreach (var line in lines)
{
    var instruction = line.Split(" = ")[1].Trim();
    Condition? c = null;
    if (instruction.Contains(" if "))
    {
        var condition = instruction.Split(" if ")[1].Trim();
        instruction = instruction.Split(" if ")[0].Trim();

        if (condition.Contains(" > "))
        {
            var value = long.Parse(condition.Split(" > ")[1].Trim());
            c = new Condition(true, value);
        }
        else if (condition.Contains(" < "))
        {
            var value = long.Parse(condition.Split(" < ")[1].Trim());
            c = new Condition(false, value);
        }
    }

    if (instruction.Contains(" + "))
    {
        var value = long.Parse(instruction.Split(" + ")[1].Trim());
        instructions.Add(new Instruction(false, value, c));
    }
    else if (instruction.Contains(" - "))
    {
        var value = long.Parse(instruction.Split(" - ")[0].Trim());
        instructions.Add(new Instruction(true, value, c));
    }
}

long acc = 2026;
foreach (var instruction in instructions)
{
    acc = instruction.Evaluate(acc);
}
Console.WriteLine($"Part 1: {acc}");

HashSet<(long low, long high)> possibleStartingAccs = new() { (2026,2026) };

for (int i = instructions.Count - 1; i >= 0; i--)
{
    var instruction = instructions[i];

    Console.WriteLine("i: " + i + ". Possibilities: " + possibleStartingAccs.Count);

    HashSet<(long low, long high)> newPossibleStartingAccs = new();

    foreach(var input in possibleStartingAccs)
    {
        var possibleInputs = instruction.GetPossibleInputsForTarget(input);
        foreach (var possibleInput in possibleInputs)
        {
            newPossibleStartingAccs.Add(possibleInput);
        }
    }
    possibleStartingAccs = MergeRanges(newPossibleStartingAccs);
}
long totalPossibilities = 0;
foreach (var range in possibleStartingAccs)
{
    totalPossibilities += range.high - range.low + 1;
}
Console.WriteLine($"Part 2: {totalPossibilities}");

HashSet<(long, long)> MergeRanges(HashSet<(long low, long high)> ranges)
{
    bool wasModified = true;
    HashSet<(long low, long high)> copyFrom = new(ranges);
    HashSet<(long low, long high)> copyTo = new();

    while (wasModified)
    {
        copyTo.Clear();
        wasModified = false;
        foreach (var range in copyFrom)
        {
            //Contained
            if (copyTo.Any(r => r.low <= range.low && r.high >= range.high))
            {
                wasModified = true;
                continue;
            }

            //Contains
            var contains = copyTo.FirstOrDefault(r => r.low >= range.low && r.high <= range.high);
            if (contains != default)
            {
                copyTo.Remove(contains);
                copyTo.Add(range);
                wasModified = true;
                continue;
            }

            //Overlap
            var overlap = copyTo.FirstOrDefault(r => r.high >= range.low && r.high <= range.high);
            if (overlap == default)
                overlap = copyTo.FirstOrDefault(r => r.low >= range.low && r.low <= range.high);

            if (overlap != default)
            {
                copyTo.Remove(overlap);
                overlap.low = Math.Min(overlap.low, range.low);
                overlap.high = Math.Max(overlap.high, range.high);
                copyTo.Add(overlap);
                wasModified = true;
                continue;
            }

            //Adjacent
            var adjacent = copyTo.FirstOrDefault(r => r.high + 1 == range.low || r.low - 1 == range.high);
            if (adjacent != default)
            {
                copyTo.Remove(adjacent);
                adjacent.low = Math.Min(adjacent.low, range.low);
                adjacent.high = Math.Max(adjacent.high, range.high);
                copyTo.Add(adjacent);
                wasModified = true;
                continue;
            }

            //No overlap
            copyTo.Add(range);
        }
        copyFrom = new(copyTo);
    }

    return copyTo;
}

class Condition(bool larger, long value)
{
    public bool Evaluate(long acc)
    {
        return larger ? acc > value : acc < value;
    }

    public long LowestThatCanPass()
    {
        return larger ? value + 1 : long.MinValue;
    }
    public long HighestThatCanPass()
    {
        return larger ? long.MaxValue : value - 1;
    }
}

class Instruction(bool substraction, long value, Condition? condition)
{
    public long Evaluate(long acc)
    {
        if (condition != null && !condition.Evaluate(acc))
        {
            return acc;
        }

        return substraction ? value - acc : acc + value;
    }

    public List<(long low, long high)> GetPossibleInputsForTarget((long low, long high) targetAcc)
    {
        (long low, long high) possibleInput = (0,0);

        List<(long low, long high)> possibleRanges = new();

        if (substraction)
        {
            possibleInput = (value - targetAcc.high, value - targetAcc.low);
        }
        else
        {
            possibleInput = (targetAcc.low - value, targetAcc.high - value);
        }

        if (condition != null)
        {
            var lowestThatCanPass = condition.LowestThatCanPass();
            var highestThatCanPass = condition.HighestThatCanPass();

            possibleInput = (
                Math.Max(possibleInput.low, lowestThatCanPass),
                Math.Min(possibleInput.high, highestThatCanPass));

            if (targetAcc.low < lowestThatCanPass)
            {
                if (targetAcc.low <= Math.Min(targetAcc.high, lowestThatCanPass - 1))
                {
                    possibleRanges.Add((targetAcc.low, Math.Min(targetAcc.high, lowestThatCanPass - 1)));
                }
            }
            if (targetAcc.high > highestThatCanPass)
            {
                if (targetAcc.high >= Math.Max(targetAcc.low, highestThatCanPass + 1))
                {
                    possibleRanges.Add((Math.Max(targetAcc.low, highestThatCanPass + 1), targetAcc.high));
                }
            }

        }

        if (possibleInput.low <= possibleInput.high)
            possibleRanges.Add(possibleInput);


        return possibleRanges;
    }
}