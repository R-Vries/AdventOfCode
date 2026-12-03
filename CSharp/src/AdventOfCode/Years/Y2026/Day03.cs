using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public class Day03: Solver<char[][]>
{
    public override char[][] Parse(string input)
    {
        return input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.ToCharArray())
            .ToArray();
    }

    public override object Part1(char[][] input)
    {
        int count = 0;
        // for each #, find the first # to the right in the same row
        for (int y = 0; y < input.Length; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] != '#') 
                    continue;

                // find the first # to the right
                for (int x2 = x + 1; x2 < input[y].Length; x2++)
                {
                    if (input[y][x2] == '#')
                    {
                        // keep track of the distance between them
                        int distance = x2 - x;
                        // check down and diagonally in that same distance for a #
                        // if both are there, we found a square
                        if ((y + distance < input.Length && input[y + distance][x] == '#')
                            && (y + distance < input.Length && x + distance < input[y].Length && input[y + distance][x + distance] == '#'))
                        {
                            count++;
                        }
                    }
                }
                
            }
        }
        return count;
    }

    public override object Part2(char[][] input)
    {
        int count = 0;
        for (int y = 0; y < input.Length; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] != '#')
                    continue;

                // Find candidate upper right corners
                for (int y2 = y; y2 < input.Length; y2++)
                {
                    for (int x2 = x + 1; x2 < input[y2].Length; x2++)
                    {
                        if (input[y2][x2] != '#')
                            continue;

                        // Upper left: (y, x)
                        // Upper right: (y2, x2)

                        int dy = y2 - y;
                        int dx = x2 - x;

                        // Rotate distance vector 90 degrees to find possible lower left and lower right corners
                        int lowerLeftY = y + dx;
                        int lowerLeftX = x - dy;

                        int lowerRightY = y2 + dx;
                        int lowerRightX = x2 - dy;

                        // Check bounds and trees
                        if (lowerLeftY < input.Length &&
                            lowerLeftX >= 0 &&
                            lowerLeftX < input[lowerLeftY].Length &&
                            input[lowerLeftY][lowerLeftX] == '#' &&
                            lowerRightY < input.Length &&
                            lowerRightX < input[lowerRightY].Length &&
                            input[lowerRightY][lowerRightX] == '#')
                        {
                            count++;
                        }
                    }
                }
            }
        }
    return count;
    }
}