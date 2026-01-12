using System.Globalization;

namespace LogConsolidator;

public sealed class LogReader(string filePath) : IDisposable
{
    private const string Format = "yyyy-MM-dd HH:mm:ss.fff";
    private static long _sequence;

    private StreamReader Reader { get; } = new StreamReader(new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));

    public LogRecord? ReadNext()
    {
        string? entry = Reader.ReadLine();
        if (entry == null) return null;
        
        DateTime timestamp = DateTime.ParseExact(entry.Substring(0, 23), Format, CultureInfo.InvariantCulture);
        
        //sequence could be used by multiple threads, so I'll use Interlocked to make sure this action will
        //complete before another thread can use or change this sequence value
        return new LogRecord(timestamp, entry, Interlocked.Increment(ref _sequence));
    }

    public void Dispose()
    {
        Reader.Dispose();
    }
}

