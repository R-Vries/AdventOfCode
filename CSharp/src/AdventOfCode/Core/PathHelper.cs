public static class PathHelper
{
    public static string GetRepositoryRoot()
    {
        var directory = new DirectoryInfo(Environment.CurrentDirectory);

        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "AdventOfCode.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Could not find repository root.");
    }

    public static string GetInputPath(int year, int day)
    {
        return Path.Combine(
            GetRepositoryRoot(),
            "src",
            "AdventOfCode",
            "Data",
            year.ToString(),
            "Inputs",
            $"day{day:D2}.txt");
    }
}