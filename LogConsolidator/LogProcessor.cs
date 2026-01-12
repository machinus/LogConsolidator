namespace LogConsolidator;

public class LogProcessor(Settings? settings)
{
    private readonly object _lock = new();
    private readonly int _secondsToDelay = -settings?.SecondsToDelay ?? 2;
    
    //note to self: Represents a collection of items that have a value and a priority.
    //On dequeue, the item with the lowest priority value is removed.
    private readonly PriorityQueue<LogRecord, (DateTime Timestamp, long Sequence)> _priorityQueue = new();
    

    public async Task ProcessFiles()
    {
        if (settings?.Folders == null)
        {
            Console.Write("No log source folder selected");
            return;
        }
        
        List<string>? logFiles = GetLogFiles(settings.Folders);
        if(logFiles == null || logFiles.Count == 0)
        {
            Console.Write("No log files found in " + settings.Folders);
            return;
        } 
        
        foreach (string logFile in logFiles)
        {
            AddLogFile(logFile);
        }
        
        string outputFile = settings.OutputFolder + "\\ConsolidatedResults" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".log";
        await using var writer = new StreamWriter(outputFile, append: true);

        while (true)
        {
            WriteBufferedData(writer);
            
            //note to self: Task.Delay method is similar to the Thread.Sleep() method,
            //but it works with async tasks and doesn't block the main thread.
            // await Task.Delay(_secondsToDelay);
            await Task.Delay(-1);
        }
    }

    /// <summary>
    /// Gets *.log files in outer directory and in each child folder (one level only)
    /// </summary>
    /// <returns>List of file paths</returns>
    public static List<string>? GetLogFiles(List<string> folders)
    {
        var foldersToCheck = new List<string>();
        foreach (string folder in folders)
        {
            foldersToCheck.Add(folder);
            string[] childFolders = Directory.GetDirectories(folder);
            for (int i = 0; i < childFolders.Length; i++)
            {
                foldersToCheck.Add(childFolders[i]);
            }
        }
        
        var logFiles = new List<string>();
        foreach (string folder in foldersToCheck)
        {
            List<string> childFiles = GetLogFiles(folder);
            logFiles.AddRange(childFiles);
            //string[] childFolders = Directory.GetDirectories(folder);
            // for (int i = 0; i < childFolders.Length; i++)
            // {
            //     logFiles.AddRange(childFolders);
            // }
            // logFiles.AddRange(childFiles);
        }

        return logFiles;
    }

    private static List<string> GetLogFiles(string folder)
    {
        return Directory.GetFiles(folder, "*.log").ToList();
    }
    
    private void AddLogFile(string file)
    {
        var logReader = new LogReader(file);
        // _logFiles.Add(logReader);

        LogRecord? logRecord = logReader.ReadNext();
        if (logRecord == null) return;
        lock (_lock)
            _priorityQueue.Enqueue(logRecord, (logRecord.Timestamp, logRecord.Sequence));
    }

    private void WriteBufferedData(StreamWriter writer)
    {
        DateTime stop = DateTime.UtcNow.AddSeconds(_secondsToDelay);

        lock (_lock)
        {
            while (_priorityQueue.TryPeek(out LogRecord? entry, out _) && entry.Timestamp <= stop)
            {
                _priorityQueue.Dequeue();
                writer.WriteLine(entry.Row);
            }
        }

        writer.Flush();
    }
}

