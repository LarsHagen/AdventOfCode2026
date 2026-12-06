var input = await File.ReadAllLinesAsync("Input.txt");

Console.WriteLine($"Part 1: {input.Sum(FindMinPatternLength)}");
Console.WriteLine($"Part 2: {FindMinPatternLength(string.Concat(input))}");

int FindMinPatternLength(string line)
{
    for (int i = 1; i <= line.Length; i++)
    {
        if (DoesPatternMatch(line, i))
            return i;
    }
    throw new Exception("No matching pattern found");
}

bool DoesPatternMatch(string line, int barcodeLength)
{
    var pattern = line[..barcodeLength];
    var numSegments = line.Length / barcodeLength;

    for (int segmentIndex = 0; segmentIndex <= numSegments; segmentIndex++)
    {
        var startIndex = segmentIndex * barcodeLength;
        var segment = line[startIndex..Math.Min(startIndex + barcodeLength, line.Length)];

        for (int i = 0; i < segment.Length; i++)
        {
            if (pattern[i] == '?' && segment[i] != '?')
            {
                //Collapse
                pattern = pattern.Remove(i, 1).Insert(i, segment[i].ToString());
                continue;
            }

            if (segment[i] == '?' || pattern[i] == '?')
                continue;

            if (segment[i] != pattern[i])
                return false;
        }
    }
    return true;
}