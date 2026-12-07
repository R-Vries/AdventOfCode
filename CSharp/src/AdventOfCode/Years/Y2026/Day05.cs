using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public sealed class Day05 : Solver<HashSet<Day05.IOperation>>
{
    public override HashSet<IOperation> Parse(string input)
    {
        var operations  = input.Split(" ");
        HashSet<IOperation> result = [];

        // could have probably done this with lambda expressions
        // but now there are nicely readable classes for each operation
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

    // helper function to extract the number from a single operation in the input string
    // [*A] for example, will extract A from the string
    private static int Extract(string operation, int index)
    {
        return (int) char.GetNumericValue(operation[index]);
    }

    public override object Part1(HashSet<IOperation> input)
    {
        var numbers = new HashSet<int>();

        // apply all operations in all combinations of 1, 2, and 3 operations
        foreach (var operation in input)
        {
            var current = operation.Apply(0);
            numbers.Add(current);

            foreach (var operation2 in input)
            {
                var second = operation2.Apply(current);
                numbers.Add(second);
                foreach (var operation3 in input)
                {
                    var third = operation3.Apply(second);
                    numbers.Add(third);
                }
            }
        }
        return numbers.Sum();
    }

    public override object Part2(HashSet<IOperation> input)
    {
        // explore all possible combinations of operations recursively
        var results = new HashSet<int>();
        Explore(input, 0, results);

        return results.Sum();
    }

    private static void Explore(HashSet<IOperation> operations, int current, HashSet<int> results)
    {
        // try each operation on the current number and explore further
        foreach (var operation in operations)
        {
            var next = operation.Apply(current);
            // only explore 4-digit numbers
            if (next > 9999)
            {
                continue;
            }
            // only explore numbers that haven't been seen yet
            if (results.Add(next))
            {
                Explore(operations, next, results);
            }
        }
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
