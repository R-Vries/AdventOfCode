using System.Runtime.InteropServices;
using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public sealed class Day05 : Solver<List<Day05.IOperation>>
{
    public override List<IOperation> Parse(string input)
    {
        var operations  = input.Split(" ");
        List<IOperation> result = [];
        foreach (string operation in operations)
        {
            if (operation.Contains('*'))
            {
                result.Add(new Multiply(Extract(operation, 2)));
            } else if (operation.Contains('/'))
            {
                result.Add(new Divide(Extract(operation, 2)));
            } else if (operation.Contains('-'))
            {
                result.Add(new Replace(Extract(operation, 1), Extract(operation, 4)));
            } else if (operation.Contains('o'))
            {
                result.Add(new Oct());
            } else if (operation.Contains('b'))
            {
                result.Add(new Backspace());
            } else
            {
                result.Add(new Append(Extract(operation, 1)));
            }
        }
        return result;
    }

    private static int Extract(string operation, int index)
    {
        return (int) char.GetNumericValue(operation[index]);
    }

    public override object Part1(List<IOperation> input)
    {
        var numbers = new HashSet<int>();

        for (int i = 0; i < input.Count; i++)
        {
            var current = input[i].Apply(0);
            numbers.Add(current);

            for (int j = 0; j < input.Count; j++)
            {
                var second = input[j].Apply(current);
                numbers.Add(second);
                for (int k = 0; k < input.Count; k++)
                {
                    var third = input[k].Apply(second);
                    numbers.Add(third);
                }
            }
        }
        return numbers.Sum();
    }

    public override object Part2(List<IOperation> input)
    {
        throw new NotImplementedException();
    }

    // ---------------------------- Operations -------------------------------------

    public interface IOperation
    {
        int Apply(int input);
    }

    // [A]
    private class Append(int number) : IOperation
    {
        public int Apply(int input)
        {
            return input == 0
                ? number
                : int.Parse(input.ToString() + number.ToString());
        }
    }

    //[*A]
    private class Multiply(int number) : IOperation
    {
        public int Apply(int input)
        {
            return input * number;
        }
    }

    // [/A]
    private class Divide(int number) : IOperation
    {
        public int Apply(int input)
        {
            return input / number;
        }
    }

    // [A->B]
    private class Replace(int n1, int n2) : IOperation
    {
        public int Apply(int input)
        {
            return int.Parse(
                input.ToString()
                .Replace(
                    n1.ToString(), 
                    n2.ToString()));
        }
    }

    // [oct]
    private class Oct() : IOperation
    {
        public int Apply(int input)
        {
            return int.Parse(Convert.ToString(input, 8));
        }
    }

    // [bksp]
    private class Backspace() : IOperation
    {
        public int Apply(int input)
        {
            return input <= 9
            ? 0 
            : int.Parse(input.ToString()[..^1]);
        }
    }
}
