using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public class Day02: Solver<char[]>
{
    public override char[] Parse(string input)
    {
        // maybe the newlines are also included this way?
        return input.Trim().ToCharArray();
    }

    public override object Part1(char[] input)
    {
        //TODO inputdownloader doesn't save to file

        var numbers = new Dictionary<char, int>
        {
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5}
        };

        long result = 0;
        char current = 'r';

        foreach (char instr in input)
        {
            int distance = (numbers[instr] - numbers[current] + 6) % 6;

            if (distance == 0)
                distance = 6;

            result += distance;
            current = instr;
        }

        return result;
    }

    public override object Part2(char[] input)
    {
        throw new NotImplementedException();
    }
}