using Newtonsoft.Json;

namespace ingot.Core.Compiling;

/// <summary>
/// Thread safe log sink for one compilation session
/// </summary>
public sealed class CompileLog
{
    private readonly System.Collections.Concurrent.ConcurrentQueue<string> _logs = new();
    private int _warningCount;
    private int _infoCount;

    /// <summary>
    /// Whether info messages are written to the console
    /// </summary>
    public bool ShowInfoLogs { get; set; }

    /// <summary>
    /// Number of warnings emitted in this session
    /// </summary>
    public int WarningCount => Volatile.Read(ref _warningCount);

    /// <summary>
    /// Number of info messages emitted in this session
    /// </summary>
    public int InfoCount => Volatile.Read(ref _infoCount);

    /// <summary>
    /// Snapshot of accumulated log lines in enqueue order
    /// </summary>
    public IReadOnlyList<string> GetLogs() => _logs.ToArray();

    /// <summary>
    /// Writes a warning with an optional JSON comment
    /// </summary>
    /// <param name="trace">Current compilation trace</param>
    /// <param name="msg">Warning message</param>
    /// <param name="writer">Optional writer to annotate with a comment</param>
    public void Warn(string trace, string msg, ref JsonWriter? writer)
    {
        Interlocked.Increment(ref _warningCount);
        // backslash is emitted literally so the log stays ascii only
        string text = "/!\\ [" + trace + "] " + msg;
        _logs.Enqueue(text);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(text);
        Console.ResetColor();

        if (writer is not null)
        {
            writer.WriteWhitespace("\n");
            writer.WriteComment(msg);
        }
    }

    /// <summary>
    /// Writes a warning without a JSON writer
    /// </summary>
    /// <param name="trace">Current compilation trace</param>
    /// <param name="msg">Warning message</param>
    public void Warn(string trace, string msg)
    {
        JsonWriter? writer = null;
        Warn(trace, msg, ref writer);
    }

    /// <summary>
    /// Logs an informational message
    /// </summary>
    /// <param name="trace">Current compilation trace</param>
    /// <param name="msg">Info message</param>
    public void Info(string trace, string msg)
    {
        Interlocked.Increment(ref _infoCount);
        _logs.Enqueue("(i) [" + trace + "] " + msg);

        if (!ShowInfoLogs)
            return;

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("(i) [" + trace + "] " + msg);
        Console.ResetColor();
    }
}
