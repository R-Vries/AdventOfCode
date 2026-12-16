using AdventOfCode.Solvers;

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
    private readonly List<(int, int)> directions = [(0, 1), (1, 0), (0, -1), (-1, 0)];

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
        var changed = true;
        while (changed)
        {
            changed = false;
            for (int y = 0; y < input.Length; y++)
            {
                for (int x = 0; x < input[y].Length; x++)
                {
                    if (input[y][x] != '.') continue;
                    var options = pieces.Keys.Where(piece => Fits(x, y, piece, input)).ToList();
                    if (options.Count == 1)
                    {
                        input[y][x] = options[0];
                        changed = true;
                    }
                }
            }
        }
        // calculate score depending on the different pieces
        return input.SelectMany((row, i) => row.Select((c, j) =>
            costs.TryGetValue(c, out var cost) ? cost * (1 + i + 1000L * j) : 0L))
            .Sum();
    }

    private Boolean Fits(int x, int y, char piece, char[][] input)
    {
        // check the connections of this piece 
        foreach (var (dx, dy) in pieces[piece])
        {
            var newX = x + dx;
            var newY = y + dy;

            if (newX < 0 || newX >= input[0].Length || newY < 0 || newY >= input.Length) return false;

            var nextPiece = input[newY][newX];

            if (nextPiece == '#') return false;
            if (nextPiece == '.') continue;

            // check whether the next piece actually has a connecting direction to the new piece
            if (!pieces[nextPiece].Contains((-dx, -dy))) return false;
        }
        // check that there are no other pieces surrounding this piece that DONT connect to this piece
        foreach (var (dx, dy) in directions)
        {
            var newX = x + dx;
            var newY = y + dy;
            
            if (newX < 0 || newX >= input[0].Length || newY < 0 || newY >= input.Length) continue;
            if (pieces.TryGetValue(input[newY][newX], out var nextPiece))
            {
                if (nextPiece.Contains((-dx, -dy)) && !pieces[piece].Contains((dx, dy))) return false;
            } 
        }
        return true;
    }

    public override object Part2(char[][] input)
    {
        throw new NotImplementedException();
    }
}
