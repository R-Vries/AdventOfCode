namespace AdventOfCode.Tests;

public abstract class DayTestBase
{
    protected abstract string Year { get; }
    protected abstract string Day { get; }

    protected string Input
    {
        get { return Read("input.txt")!; } 
    }

    protected string Part2Input
    {
        get
        {
            string path = Path.Combine(
                GetTestPath(),
                "input2.txt");

            return File.Exists(path)
                ? File.ReadAllText(path)
                : Input;
        }
    }

    protected string ExpectedPart1
    {
        get { return Read("part1.txt")!; }
    }

    protected string? ExpectedPart2
    {
        get { return Read("part2.txt"); }
    }

    private string GetTestPath()
    {
        return Path.Combine(
            PathHelper.GetRepositoryRoot(),
                "CSharp",
                "tests",
                "AdventOfCode.Tests",
                "TestData",
                Year,
                $"Day{Day}"
        );
    }

    private string? Read(string file)
    {
        string path = Path.Combine(GetTestPath(), file);

        return File.Exists(path)
            ? File.ReadAllText(path).Trim()
            : null;
    }
}