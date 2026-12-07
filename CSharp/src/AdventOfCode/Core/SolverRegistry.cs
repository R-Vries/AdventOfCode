namespace AdventOfCode.Core;

public static class SolverRegistry
{
    public static ISolver Get(int year, int day)
    {
        return (year, day) switch
        {
            (2025, 1) => new Years.Y2025.Day01(),
            (2026, 1) => new Years.Y2026.Day01(),
            (2026, 2) => new Years.Y2026.Day02(),
            (2026, 3) => new Years.Y2026.Day03(),
            (2026, 4) => new Years.Y2026.Day04(),
            _ => throw new NotImplementedException()
        };
    }
}