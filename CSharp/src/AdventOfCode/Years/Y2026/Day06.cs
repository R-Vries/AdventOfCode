using AdventOfCode.Core;

namespace AdventOfCode.Years.Y2026;

public sealed class Day06 : Solver<Dictionary<int, List<int>>>
{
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
        throw new NotImplementedException();
    }
}
