using AdventOfCode.Years.Y2026;

namespace AdventOfCode.Tests.Y2026;

public sealed class Day04Tests: DayTestBase
{
    protected override string Year => "2026";
    protected override string Day => "04";

    [Fact]
    public void Part1()
    {
        var solver = new Day04();

        var input = File.ReadAllText(
            Path.Combine(
                PathHelper.GetRepositoryRoot(),
                "tests",
                "AdventOfCode.Tests",
                "TestData",
                "2026",
                "Day04",
                "input.txt"));

        var expected = File.ReadAllText(
            Path.Combine(
                PathHelper.GetRepositoryRoot(),
                "tests",
                "AdventOfCode.Tests",
                "TestData",
                "2026",
                "Day04",
                "part1.txt")).Trim();

        var actual =
            solver.Part1(
                solver.Parse(input))
            .ToString();

        Assert.Equal(expected, actual);
    }
}
