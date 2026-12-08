var input = File.ReadAllLines("Input.txt");
var seed = input[0].Split(':')[1].Trim().ToCharArray().ToList();
var start = int.Parse(input[1].Split(':')[1]);
var length = int.Parse(input[2].Split(':')[1]);

int i = 0;
while (seed.Count < start + length)
{
    var copy = seed.GetRange(i, i + 1);
    copy.Reverse();
    seed.AddRange(copy);
    i++;
}

var passPasswordWord = new string(seed.GetRange(start - 1, length).ToArray());
Console.WriteLine("Part 1: " + passPasswordWord);

//Reset seed for part 2
seed = input[0].Split(':')[1].Trim().ToCharArray().ToList();
Dictionary<long, char> part2Seed = new();
foreach (var c in seed)
{
    part2Seed.Add(part2Seed.Count, c);
}

long j = 0;
long part2Start = 100000000000000 + start;
long simulatedLength = seed.Count;

//Get iterations needed to reach part2Start + length
while (simulatedLength < part2Start + length)
{
    simulatedLength += j + 1;
    j++;
}
//Get max length we need to write
long maxReadingIndex = j * 2 + 1;

j = 0;
simulatedLength = seed.Count;
while (simulatedLength < part2Start + length)
{
    long copyStartIndex = j + 1;
    long copyEndIndex = j * 2 + 1;

    if (simulatedLength > maxReadingIndex && simulatedLength + copyStartIndex < part2Start)
    {
        //Will never need to read this part of the seed, so we can skip it
        simulatedLength += j + 1;
        j++;
        continue;
    }

    List<char> copy = new();
    for (long k = copyStartIndex - 1; k < copyEndIndex; k++)
    {
        copy.Add(part2Seed[k]);
    }
    copy.Reverse();
    for (var l = 0; l < copy.Count; l++)
    {
        var c = copy[l];
        part2Seed.Add(simulatedLength + l, c);
    }

    simulatedLength += j + 1;
    j++;
}

string part2PasswordWord = "";
for (long k = part2Start - 1; k < part2Start + length - 1; k++)
{
    part2PasswordWord += part2Seed[k];
}
Console.WriteLine($"Part 2: {part2PasswordWord}");