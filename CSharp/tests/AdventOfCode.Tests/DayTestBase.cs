namespace AdventOfCode.Tests;

public abstract class DayTestBase
{
    protected abstract string Year { get; }
    protected abstract string Day { get; }

    protected string GetInput()
    {
        return Read("input.txt");           
    }

    protected string GetExpectedPart1()
    {
        return Read("part1.txt");
    }

    // protected string GetExpectedPart2(int year, int day)
    // {
    //     return File.ReadAllText(
    //         PathHelper.GetPart2AnswerPath(year, day))
    //         .Trim();
    // }

    private string GetTestPath()
    {
        return Path.Combine(
            PathHelper.GetRepositoryRoot(),
                "tests",
                "AdventOfCode.Tests",
                "TestData",
                Year,
                $"Day{Day}"
        );
    }

    private string Read(string file)
    {
        return File.ReadAllText(Path.Combine(GetTestPath(), file)).Trim();
    }
}