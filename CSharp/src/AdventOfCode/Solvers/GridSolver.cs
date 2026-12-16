using AdventOfCode.Core;

namespace AdventOfCode.Solvers;

public abstract class GridSolver : Solver<char[][]>
{
    protected readonly List<(int dx, int dy)> directions = [(0, 1), (1, 0), (0, -1), (-1, 0)];
    public override char[][] Parse(string input)
    {
        return [.. input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim().ToCharArray())];
    }

    /// <summary>
    /// Iterates over all cells in a grid, returning their coordinates and values
    /// </summary>
    /// <param name="grid">The grid to iterate over.</param>
    /// <returns>
    /// An enumerable of tuples containing the x-coordinate, y-coordinate and value
    /// </returns>
    protected static IEnumerable<(int x, int y, char value)> Enumerate(char[][] grid)
    {
        for (int y = 0; y < grid.Length; y++)
        {
            for (int x = 0; x < grid[y].Length; x++)
            {
                yield return (x, y, grid[y][x]);
            }
        }
    }

    /// <summary>
    /// Iterates over all cells in a grid, returning their coordinates
    /// </summary>
    /// <param name="grid">The grid to iterate over.</param>
    /// <returns>
    /// An enumerable of tuples containing the x-coordinate and y-coordinate
    /// </returns>
    protected static IEnumerable<(int x, int y)> Coordinates(char[][] grid)
    {
        for (int y = 0; y < grid.Length; y++)
        {
            for (int x = 0; x < grid[y].Length; x++)
            {
                yield return (x, y);
            }
        }
    }

    /// <summary>
    /// Iterates over all cells in a grid, returning their values
    /// </summary>
    /// <param name="grid">The grid to iterate over.</param>
    /// <returns>
    /// An enumerable of the values of this grid
    /// </returns>
    protected static IEnumerable<char> Items(char[][] grid)
    {
        foreach (var item in grid.SelectMany(row => row))
        {
            yield return item;
        }
    }
}