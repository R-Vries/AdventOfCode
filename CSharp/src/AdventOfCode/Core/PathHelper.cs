public static class PathHelper
{
    public static string GetRepositoryRoot()
    {
        var directory = new DirectoryInfo(Environment.CurrentDirectory);

        while (directory != null)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, ".git")))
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
            "CSharp",
            "src",
            "AdventOfCode",
            "Data",
            year.ToString(),
            "Inputs",
            $"day{day:D2}.txt");
    }
}