using AdventOfCode.Years.Y2026;

namespace AdventOfCode.Tests.Y2026;

public sealed class Day01Tests : DayTestBase
{
    protected override string Year => "2026";

    protected override string Day => "01";

    [Fact]
    public void Part1()
    {
        var solver = new Day01();

        var actual =
            solver.Part1(
                solver.Parse(GetInput()))
            .ToString();

        Assert.Equal(
            GetExpectedPart1(),
            actual);
    }
}
