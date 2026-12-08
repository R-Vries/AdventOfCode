using AdventOfCode.Years.Y2026;
using AdventOfCode.Core;
using Microsoft.Z3;

namespace AdventOfCode.Tests.Y2026;

public sealed class Day07Tests : DayTestBase
{
    protected override string Year => "2026";

    protected override string Day => "07";

    [Fact]
    public void Part1()
    {
        ISolver solver = new Day07();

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
        ISolver solver = new Day07();

        var actual = solver.Part2(Part2Input).ToString();

        Assert.Equal(ExpectedPart2, actual);
    }

    [Fact]
    public void TestParse()
    {
        using var ctx = new Context();
        var solver = ctx.MkSolver();

        Console.WriteLine(ctx.MkInt("-1").ToString());
    }
}
