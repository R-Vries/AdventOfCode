using AdventOfCode.Years.Y2026;

namespace AdventOfCode.Tests.Y2026;

public sealed class Day05Tests
{
    [Fact]
    public void Part1()
    {
        var solver = new Day05();

        var input = File.ReadAllText(
            Path.Combine(
                "TestData",
                "2026",
                "Day05",
                "input.txt"));

        var expected = File.ReadAllText(
            Path.Combine(
                "TestData",
                "2026",
                "Day05",
                "part1.txt")).Trim();

        var actual =
            solver.Part1(
                solver.Parse(input))
            .ToString();

        Assert.Equal(expected, actual);
    }
}
