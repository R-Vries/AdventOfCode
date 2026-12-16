using AdventOfCode.Solvers;

namespace AdventOfCode.Years.Y2026;

public class Day01: IntSolver
{
    public override object Part1(List<int> input)
    {
        return input
            .GroupBy(id => id)
            .Select(g => new { id = g.Key, count = g.Count() })
            .OrderByDescending(x => x.count)
            .Take(3)
            .Aggregate(1, (acc, x) => acc * x.id);
    }

    public override object Part2(List<int> input)
    {
        return input
            .GroupBy(id => id)
            .Select(g => new { id = g.Key, count = g.Count() })
            .OrderBy(x => x.count)
            .Take(3)
            .Aggregate(1, (acc, x) => acc * x.id);
    }
}