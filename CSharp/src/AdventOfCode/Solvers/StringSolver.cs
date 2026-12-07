using AdventOfCode.Core;

public abstract class StringSolver : Solver<List<string>>
{
    public override List<string> Parse(string input)
    {
        return input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .ToList();
    }
}