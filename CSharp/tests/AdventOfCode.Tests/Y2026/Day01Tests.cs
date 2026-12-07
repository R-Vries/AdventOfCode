using AdventOfCode.Years.Y2026;
using AdventOfCode.Core;

namespace AdventOfCode.Tests.Y2026;

public sealed class Day01Tests : DayTestBase
{
    protected override string Year => "2026";

    protected override string Day => "01";

    [Fact]
    public void Part1()
    {
        ISolver solver = new Day01();

        if (Input is null)
        {
            throw new FileNotFoundException(
                $"Test file for Part 1 does not exist. " +
                $"Run new-day.ps1 first."
            );
        }

        var actual =
            solver.Part1(Input).ToString();

        Assert.Equal(ExpectedPart1, actual);
    }

    [Fact]
    public void Part2()
    {
        if (ExpectedPart2 is null) 
        {
            return;
        }
        ISolver solver = new Day01();

        var actual = solver.Part2(Part2Input).ToString();

        Assert.Equal(ExpectedPart2, actual);
    }
}
