using System.Text.Json;

namespace LogConsolidator;

public class Settings(List<string> folders, string outputFolder, int secondsToDelay)
{
    public List<string> Folders { get; init; } = folders;
    public string OutputFolder { get; init; } = outputFolder;
    public int SecondsToDelay { get; init; } = secondsToDelay;

    public static Settings? Load(string path)
    {
        if (File.Exists(path))
        {
            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(path));
        }
        
        Console.WriteLine("The path could not be found.");
        return null;
    }
}
