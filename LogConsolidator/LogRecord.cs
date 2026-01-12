namespace LogConsolidator;

public sealed class LogRecord(DateTime timestamp, string row, long sequence)
{
    public DateTime Timestamp { get; } = timestamp;
    public string Row { get; } = row;
    public long Sequence { get; } = sequence;
}
