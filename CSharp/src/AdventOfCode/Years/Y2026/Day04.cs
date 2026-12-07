using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public class Day04: Solver<List<String>>
{
    public override List<String> Parse(string input)
    {
        return input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .ToList();
    }

    public override object Part1(List<String> input)
    {
        return input.Sum(barcode => Price(barcode));
    }

    private static int Price(string barcode)
    {
        for (int i = 1; i <= barcode.Length; i++)
        {
            var groups = new List<HashSet<char>>();
            for (int n = 0; n < i; n++)
            {
                var group = new HashSet<char>();
                //create i groups of characters
                for (int j = n; j < barcode.Length; j += i)
                {
                    // remove wildcards since they can be any character
                    if (barcode[j] != '?')
                    {
                        group.Add(barcode[j]);
                    }
                }
                groups.Add(group);
            }
            // all characters in the group are the same, so this is a valid price
            if (groups.All(g => g.Count <= 1))
            {
                return i;
            }
        }
        throw new Exception("No valid price found");
    }

    public override object Part2(List<String> input)
    {
        string barcode = String.Join("", input);
        return Price(barcode);
    }
}