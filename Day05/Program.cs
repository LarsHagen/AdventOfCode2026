var input = File.ReadAllText("Input.txt");

Button[] buttons = input.Split('[', StringSplitOptions.RemoveEmptyEntries)
    .Select(x => new Button(x.Replace("]","").Trim())).ToArray();

HashSet<int> possibleNumbers = new();
Recurse("0", 3);
Console.WriteLine("Part 1: " + possibleNumbers.Sum());

possibleNumbers.Clear();
RecursePart2("0");
Console.WriteLine("Part 2: " + possibleNumbers.Sum());

void Recurse(string currentNumber, int remainingPresses)
{
    var asInt = int.Parse(currentNumber);
    possibleNumbers.Add(asInt);
    if (remainingPresses == 0)
        return;

    foreach (var button in buttons)
    {
        var newNumber = button.Operate(currentNumber);
        Recurse(newNumber, remainingPresses - 1);
    }
}

void RecursePart2(string currentNumber)
{
    var asInt = int.Parse(currentNumber);
    if (!possibleNumbers.Add(asInt))
        return;

    foreach (var button in buttons)
    {
        var newNumber = button.Operate(currentNumber);
        if (newNumber.Length > 4)
            continue;
        RecursePart2(newNumber);
    }
}

class Button(string value)
{
    public string Operate(string input)
    {
        var intInput = int.Parse(input);
        if (value.Contains("*"))
            return (intInput * int.Parse(value.Replace("*", ""))).ToString();
        if (value.Contains("/"))
            return (intInput / int.Parse(value.Replace("/", ""))).ToString();
        if (value.Contains("->"))
            return input.Replace(value.Split("->")[0], value.Split("->")[1]);
        if (value.Contains("oct"))
            return Convert.ToString(intInput, 8);
        if (value.Contains("bksp"))
            return input.Length == 1 ? "0" : input.Substring(0, input.Length - 1);
        return input + value;
    }
}