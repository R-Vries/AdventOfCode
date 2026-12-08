using AdventOfCode.Years.Y2026;
using AdventOfCode.Core;

namespace AdventOfCode.Tests.Y2026;

public sealed class Day06Tests : DayTestBase
{
    protected override string Year => "2026";

    protected override string Day => "06";

    [Fact]
    public void Part1()
    {
        ISolver solver = new Day06();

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
        var solver = new Day06
        {
            targets = new Dictionary<int, (int x, int y)>
            {
                { 1, (11, 20) },
                { 2, (10, 22) },
                { 3, (12, 20) }
            },
            goalID = 7
        };

        var actual = solver.Part2(solver.Parse(Part2Input)).ToString();

        Assert.Equal(ExpectedPart2, actual);
    }
}
