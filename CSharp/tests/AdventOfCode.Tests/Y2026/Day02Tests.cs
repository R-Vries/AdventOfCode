using AdventOfCode.Years.Y2026;
using AdventOfCode.Core;

namespace AdventOfCode.Tests.Y2026;

public sealed class Day02Tests : DayTestBase
{
    protected override string Year => "2026";

    protected override string Day => "02";

    [Fact]
    public void Part1()
    {
        ISolver solver = new Day02();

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
        ISolver solver = new Day02();

        var actual = solver.Part2(Part2Input).ToString();

        Assert.Equal(ExpectedPart2, actual);
    }
}
