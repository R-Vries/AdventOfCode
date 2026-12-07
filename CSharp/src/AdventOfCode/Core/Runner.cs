namespace AdventOfCode.Core;

public sealed class Runner(int year, int day)
{
    public void Run()
    {
        var typeName =
            $"AdventOfCode.Years.Y{year}.Day{day:D2}";

        Type? type = Type.GetType(typeName) ?? throw new InvalidOperationException(
                $"Could not find solver '{typeName}'.");
        
        if (Activator.CreateInstance(type) is not ISolver solver)
        {
            throw new InvalidOperationException(
                $"'{typeName}' does not implement ISolver.");
        }

        var input = InputProvider.Load(year, day);
        
        RunPart(solver, 1, input);
        RunPart(solver, 2, input);
    }

    private static void RunPart(ISolver solver, int part, string input)
    {
        string result;
        try
        {
            result = (part == 1 ? solver.Part1(input) : solver.Part2(input)).ToString() ?? "";

        } catch (NotImplementedException)
        {
            result = "Not implemented";
        }
        Console.WriteLine(
            $"Part {part}: {result}");
    }
}