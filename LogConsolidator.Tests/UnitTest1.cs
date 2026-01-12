namespace LogConsolidator.Tests;

[TestClass]
public class UnitTest1
{
    private const string SettingsFile = "appsettings.json";
    private static Settings? _settings;

    [ClassInitialize]
    public static void ClassInitialize(TestContext testContext)
    {
        _settings = Settings.Load(SettingsFile);
    }

    [TestMethod]
    public void CheckForSettings()
    {
        Assert.IsNotNull(_settings);
        Assert.IsNotNull(_settings.Folders);
    }

    [TestMethod]
    public void CheckForLogFiles()
    {
        List<string>? logFiles = LogProcessor.GetLogFiles(_settings.Folders);
        Assert.IsTrue(logFiles is { Count: > 0 });
    }

    [TestMethod]
    public async Task CheckLogFileMergeOperation()
    {
        var logProcessor = new LogProcessor(_settings);
        await logProcessor.ProcessFiles();

        string outputFile = _settings.OutputFolder + "\\ConsolidatedResults" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".log";
        Assert.IsTrue(File.Exists(outputFile));

        string fileContents = await File.ReadAllTextAsync(outputFile);
        Console.WriteLine(fileContents);
        
        Assert.IsTrue(fileContents.Length > 0);
    }
}
