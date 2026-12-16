using AdventOfCode.Core;

namespace AdventOfCode.Solvers;

public abstract class GridSolver : Solver<char[][]>
{
    public override char[][] Parse(string input)
    {
        return [.. input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim().ToCharArray())];
    }
}