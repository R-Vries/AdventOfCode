using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public sealed class Day06 : Solver<Dictionary<int, List<int>>>
{
    public Dictionary<int, (int row, int col)> targets = new()
    {
        { 1, (47, 30) },
        { 2, (29, 59) },
        { 3, (56, 35) }
    };

    public int goalID = 2026;

    public override Dictionary<int, List<int>> Parse(string input)
    {
        var result = new Dictionary<int, List<int>>();
        foreach (var line in input.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = line.Split('-');
            var id = int.Parse(parts[0]);
            var connections = parts[1].Split(',').Select(int.Parse).ToList();
            foreach (var connection in connections)
            {
                // add the connection to the dictionary for both the id and the connection
                result.TryAdd(id, []);
                result[id].Add(connection);

                result.TryAdd(connection, []);
                result[connection].Add(id);
            }
        }
        return result;
    }

    public override object Part1(Dictionary<int, List<int>> input)
    {
        // keep removing corners and edges until only the center remains
        // corners and edges have less than 4 connections
        while (input.Count > 1)
        {
            // remove keys that have less than 4 connections (corners and edges)
            var to_remove = input
                .Where(kvp => kvp.Value.Count < 4)
                .Select(kvp => kvp.Key)
                .ToList();
            
            foreach (var key in to_remove)
            {
                input.Remove(key);
            }

            // also remove the connections to the removed keys
            foreach (var key in input.Keys.ToList())
            {
                input[key] = [.. input[key].Where(x => !to_remove.Contains(x))];
            }
        }
        return input.Keys.First();
    }

    public override object Part2(Dictionary<int, List<int>> input)
    {
        var gridSize = Math.Sqrt(input.Count);
        var corners = input.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key).ToList();

        var corner1 = corners[0];
        var fromCorner1 = BFS(corner1, input);

        var corner2 = corners.First(c => fromCorner1[c] == gridSize - 1);
        var fromCorner2 = BFS(corner2, input);

        var coordinates = new Dictionary<int, (int row, int col)>();
        foreach (var id in input.Keys)
        {
            var row = (int)((fromCorner1[id] + fromCorner2[id] - gridSize + 1) / 2);
            var col = (int)((fromCorner1[id] - fromCorner2[id] + gridSize - 1) / 2);
            coordinates[id] = (row, col);
        }

        // try all possible rotations and flips
        var transformations = new List<Func<int, int, (int row, int col)>>
            {
                (a, b) => (a, b),
                (a, b) => (a, -b),
                (a, b) => (-a, b),
                (a, b) => (-a, -b),
                (a, b) => (b, a),
                (a, b) => (b, -a),
                (a, b) => (-b, a),
                (a, b) => (-b, -a)
            };

        // find the transformation that results in the right offsets for the given coordinates
        Func<int, int, (int row, int col)>? foundTransform = null;
        foreach (var transform in transformations)
        {
            if (Offset(transform(coordinates[1].row, coordinates[1].col),
                    transform(coordinates[2].row, coordinates[2].col)) == Offset(targets[1], targets[2])
                &&
                Offset(transform(coordinates[1].row, coordinates[1].col),
                    transform(coordinates[3].row, coordinates[3].col)) == Offset(targets[1], targets[3]))
            {
                foundTransform = transform;
                break;
            }
        }
        if (foundTransform == null)
            throw new Exception("No suitable transformation found :(");

        // apply the found transformation to the goal ID coordinates   
        var ansCoord = foundTransform(coordinates[goalID].row, coordinates[goalID].col);

        var dr = foundTransform(coordinates[1].row, coordinates[1].col).row - targets[1].row;
        var dc = foundTransform(coordinates[1].row, coordinates[1].col).col - targets[1].col;

        var ansR = ansCoord.row - dr;
        var ansC = ansCoord.col - dc;

        return $"{ansR},{ansC}";
    }

    private static (int, int) Offset((int, int) a, (int, int) b)
    {
        return (a.Item1 - b.Item1, a.Item2 - b.Item2);
    }

    // find all distances to the start ID
    private static Dictionary<int, int> BFS(int startId, Dictionary<int, List<int>> input)
    {
        var result = new Dictionary<int, int> {
            {startId, 0}
        };
        var queue = new Queue<(int, int)>(); // (id, distance from origin)
        queue.Enqueue((startId, 0));
        while (queue.Count > 0)
        {
            var (current, distance) = queue.Dequeue();
            foreach (var connection in input[current])
            {
                if (!result.ContainsKey(connection))
                {
                    result[connection] = distance + 1;
                    queue.Enqueue((connection, distance + 1));
                }
            }
        }
        return result;
    }
}
