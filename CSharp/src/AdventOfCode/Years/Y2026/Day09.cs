using AdventOfCode.Solvers;
using Microsoft.VisualBasic;

namespace AdventOfCode.Years.Y2026;

public sealed class Day09 : GridSolver
{
    private readonly Dictionary<char, List<(int, int)>> pieces = new ()
    {
        {'-', [(-1, 0), (1, 0)]},
        {'|', [(0,-1), (0, 1)]},
        {'L', [(0, -1), (1, 0)]},
        {'F', [(0, 1), (1, 0)]},
        {'J', [(0, -1), (-1, 0)]},
        {'7', [(-1, 0), (0, 1)]}
    };

    private readonly Dictionary<char, int> costs = new ()
    {
        {'|', 2},
        {'-', 3},
        {'F', 5},
        {'7', 7},
        {'L', 11},
        {'J', 13}
    };

    public override object Part1(char[][] input)
    {
        var edges = InitializeEdges(input);

        Propagate(input, edges);

        return Cost(input, edges);
    }

    public override object Part2(char[][] input)
    {
        var edges = InitializeEdges(input);
        return 0;
    }

    private Dictionary<Edge, bool?> InitializeEdges(char[][] input)
    {
        Dictionary<Edge, bool?> edges = [];

        foreach (var (x, y, current) in Enumerate(input))
        {
            foreach (var (dx, dy) in directions)
            {
                var nx = x + dx;
                var ny = y + dy;
                var edge = new Edge((x, y), (nx, ny));

                if (current == '#' ||
                    nx < 0 || nx >= input[0].Length ||
                    ny < 0 || ny >= input.Length ||
                    input[ny][nx] == '#')
                {
                    edges[edge] = false;
                }
                else if (pieces.TryGetValue(current, out var piece))
                {
                    edges[edge] = piece.Contains((dx, dy));
                }
                else if (!edges.ContainsKey(edge))
                {
                    edges[edge] = null;
                }
            }
        }
        return edges;
    }

    private long Cost(char[][] grid, Dictionary<Edge, bool?> edges)
    {
        long result = 0L;
        foreach (var (x, y, cell) in Enumerate(grid))
        {
            if (cell == '#') continue;
            var connections = directions
                .Where(d => edges[new Edge((x, y), (x + d.dx, y + d.dy))] == true)
                .ToHashSet();

            if (connections.Count != 2) continue;

            // find which piece to place
            var piece = pieces.First(kvp =>
                kvp.Value.ToHashSet().SetEquals(connections)).Key;

            result += costs[piece] * (1 + y + 1000L * x);
        }
        return result;
    }

    private void Propagate(char[][] grid, Dictionary<Edge, bool?> edges)
    {
        var changed = true;
        while (changed)
        {
            changed = false;
            foreach (var (x, y, cell) in Enumerate(grid))
            {
                if (cell == '#') continue;
                if (ApplyConstraints(x, y, edges)) changed = true;
            }
        }
    }

    private bool ApplyConstraints(int x, int y, Dictionary<Edge, bool?> edges)
    {
        var neighbors = directions.Select(d => new Edge((x, y), (x + d.dx, y + d.dy)));
        var unknown = neighbors.Where(n => edges[n] is null).ToList();
        var active = neighbors.Count(n => edges[n] == true);
        
        if (active == 2)
        {
            foreach (Edge e in unknown) edges[e] = false;
            return unknown.Count > 0;
        } else if (active + unknown.Count == 2)
        {
            foreach (Edge e in unknown) edges[e] = true;
            return unknown.Count > 0;
        }
        return false;
    }

    

    private record Edge
    {
        public (int x, int y) A { get; }
        public (int x, int y) B { get; }

        // make sure that Edge(A, B) and Edge(B, A) are stored the same so that they are equal
        public Edge((int x, int y) a, (int x, int y) b)
        {
            if (a.y < b.y || (a.y == b.y && a.x < b.x))
            {
                A = a;
                B = b;
            } else
            {
                A = b;
                B = a;
            }
        }
    }
    
}
