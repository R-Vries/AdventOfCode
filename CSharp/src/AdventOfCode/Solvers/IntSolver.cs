using AdventOfCode.Core;

public abstract class IntSolver : Solver<List<int>>
{
    public override List<int> Parse(string input)
    {
        return input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();
    }
}