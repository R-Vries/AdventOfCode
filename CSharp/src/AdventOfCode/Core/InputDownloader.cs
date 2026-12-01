using System.Net.Http;

namespace AdventOfCode.Core;

public sealed class InputDownloader
{
    public async Task Download(int year, int day)
    {
        string root = PathHelper.GetRepositoryRoot();
        string cookiePath = Path.Combine(root, "cookie.txt");

        Console.WriteLine($"Looking for cookie at: {Path.GetFullPath(cookiePath)}");

        if (!File.Exists(cookiePath))
        {
            throw new FileNotFoundException(
                "Missing cookie.txt in repository root.");
        }

        string sessionCookie = File.ReadAllText(cookiePath).Trim();

        if (string.IsNullOrWhiteSpace(sessionCookie))
        {
            throw new InvalidOperationException(
                "cookie.txt is empty.");
        }

        using var client = new HttpClient();

        client.DefaultRequestHeaders.Add(
            "Cookie",
            $"session={sessionCookie}");

        string response = await client.GetStringAsync(
            $"https://adventofcode.com/{year}/day/{day}/input");

        string filePath = PathHelper.GetInputPath(year, day);

        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        await File.WriteAllTextAsync(filePath, response);

        Console.WriteLine(
            $"Downloaded input to {filePath}");
    }
}