using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public class Day02: Solver<char[]>
{
    public override char[] Parse(string input)
    {
        // maybe the newlines are also included this way?
        return input.ToCharArray();
    }

    public override object Part1(char[] input)
    {
        //TODO inputdownloader doesn't save to file
        Console.WriteLine(input);
        throw new NotImplementedException();
    }

    public override object Part2(char[] input)
    {
        throw new NotImplementedException();
    }
}