using System.Text;
using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public class Day02: Solver<char[]>
{
    public override char[] Parse(string input)
    {
        return input.Trim().ToCharArray();
    }

    public override object Part1(char[] input)
    {
        long result = 0;
        char current = 'r';

        foreach (char instr in input)
        {
            result += Distance(current, instr);
            current = instr;
        }

        return result;
    }

    public override object Part2(char[] input)
    {
        // split input into a dictionary with counts
        var instructions = new Dictionary<char, int>();
        foreach (char instr in input)
        {
            instructions[instr] = instructions.GetValueOrDefault(instr) + 1;
        }

        // create list of instructions based on trying furthest instr first
        var sb = new StringBuilder();
        char current = 'r';
        while (instructions.Count != 0)
        {
            char maxInstr = instructions.MaxBy(kvp => Distance(current, kvp.Key)).Key;
            sb.Append(maxInstr, instructions[maxInstr]);
            current = maxInstr;
            instructions.Remove(maxInstr);
        }

        // apply part 1
        var result = Part1(sb.ToString().ToCharArray());
        return result;
    }

    private static int Distance(char current, char instr)
    {
            var numbers = new Dictionary<char, int> ()
        {
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5}
        };
        int distance = (numbers[instr] - numbers[current] + 6) % 6;

        if (distance == 0)
            distance = 6;
        
        return distance;
    }
}