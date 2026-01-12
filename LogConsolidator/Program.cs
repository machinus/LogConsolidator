// See https://aka.ms/new-console-template for more information


namespace LogConsolidator
{
    class Program
    {
        private const string SettingsFile = "appsettings.json";
        
        static async Task Main(string[] args)
        {
            Settings? settings = Settings.Load(SettingsFile);
            var logProcessor = new LogProcessor(settings);
            await logProcessor.ProcessFiles();
        }
    }
}

