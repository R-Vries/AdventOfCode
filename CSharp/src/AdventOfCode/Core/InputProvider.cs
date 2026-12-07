using System.IO;

namespace AdventOfCode.Core;

public sealed class InputProvider
{
    public static string Load(int year, int day)
    {
        string path = PathHelper.GetInputPath(year, day);

        if (!File.Exists(path))
        {
            Console.WriteLine("Input file not found. Downloading from AoC...");

            var downloader = new InputDownloader();
            downloader.Download(year, day).GetAwaiter().GetResult();
        }

        return File.ReadAllText(path);
    }
}