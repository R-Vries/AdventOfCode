using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public sealed class Day08 : Solver<(string seed, int start, int length)>
{
    public override (string seed, int start, int length) Parse(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var seed = lines[0].Split(':')[1].Trim();
        var start = int.Parse(lines[1].Split(':')[1].Trim());
        var length = int.Parse(lines[2].Split(':')[1].Trim());
        return (seed, start, length);
    }

    public override object Part1((string seed, int start, int length) input)
    {
        // first use algorithm to extend seed to contain password
        var extended = Algorithm(input.seed, input.start + input.length);
        return extended.Substring(input.start-1, input.length);
    }

    private static string Algorithm(string seed, long length)
    {
        // seed is 1-indexed in the problem definition
        int n = 1;
        string result = seed;
        while (result.Length < length)
        {
            var toAdd = result.Substring(n-1, n);
            result += new string([.. toAdd.Reverse()]);
            n++;
        }
        return result;
    }

    public override object Part2((string seed, int start, int length) input)
    {
        var extended = Algorithm(input.seed, input.start + input.length + 100000000000000);
        return extended.Substring(input.start-1, input.length);
    }
}
