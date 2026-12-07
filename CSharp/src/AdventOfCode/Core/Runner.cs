namespace AdventOfCode.Core;

public sealed class Runner
{
    public void Run(int year, int day)
    {
        var typeName =
            $"AdventOfCode.Years.Y{year}.Day{day:D2}";

        Type? type = Type.GetType(typeName);

        if (type is null)
        {
            throw new InvalidOperationException(
                $"Could not find solver '{typeName}'.");
        }

        if (Activator.CreateInstance(type) is not ISolver solver)
        {
            throw new InvalidOperationException(
                $"'{typeName}' does not implement ISolver.");
        }

        var input = InputProvider.Load(year, day);

        Console.WriteLine(
            $"Part 1: {solver.Part1(input)}");

        Console.WriteLine(
            $"Part 2: {solver.Part2(input)}");
    }
}