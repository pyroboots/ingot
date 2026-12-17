using ingot.Core.Compiling;

using Newtonsoft.Json;

namespace ingot.Core;

/// <summary>
/// Ambient facade over the active compilation context
/// </summary>
/// <remarks>
/// Prefer CompileContext in new code. This type exists so existing content and resource
/// handlers can reach the session without threading a context parameter through every call.
/// </remarks>
public static class CompilerState
{
    /// <summary>
    /// Pack currently being compiled, or null when detached
    /// </summary>
    public static Pack? CurrentPack => CompileAmbient.PackOrNull;

    /// <summary>
    /// Whether info messages are printed to the console
    /// </summary>
    public static bool ShowInfoLogs
    {
        get => CompileAmbient.ContextOrNull?.Log.ShowInfoLogs ?? false;
        set
        {
            CompileContext? ctx = CompileAmbient.ContextOrNull;
            if (ctx is not null)
                ctx.Log.ShowInfoLogs = value;
        }
    }

    /// <summary>
    /// Number of warnings in the active session
    /// </summary>
    public static int WarningCount => CompileAmbient.ContextOrNull?.Log.WarningCount ?? 0;

    /// <summary>
    /// Number of info messages in the active session
    /// </summary>
    public static int InfoCount => CompileAmbient.ContextOrNull?.Log.InfoCount ?? 0;

    /// <summary>
    /// Log lines from the active session
    /// </summary>
    public static IReadOnlyList<string> Logs => CompileAmbient.ContextOrNull?.Log.GetLogs() ?? [];

    /// <summary>
    /// Snapshot of log lines from the active session
    /// </summary>
    public static IReadOnlyList<string> GetLogs() => Logs;

    /// <summary>
    /// Resets compile state by clearing the ambient context
    /// </summary>
    public static void Reset() => CompileContext.SetCurrent(null);

    /// <summary>
    /// Pushes a trace segment
    /// </summary>
    /// <param name="trace">Segment to push</param>
    public static void Push(string trace) => CompileAmbient.Push(trace);

    /// <summary>
    /// Pops the current trace segment
    /// </summary>
    public static void Pop() => CompileAmbient.Pop();

    /// <summary>
    /// Writes a warning to the log and optionally into JSON output
    /// </summary>
    /// <param name="w">Writer to annotate with a comment</param>
    /// <param name="msg">Warning message</param>
    public static void Warn(ref JsonWriter? w, string msg) => CompileAmbient.Warn(ref w, msg);

    /// <summary>
    /// Writes a warning to the log
    /// </summary>
    /// <param name="msg">Warning message</param>
    public static void Warn(string msg) => CompileAmbient.Warn(msg);

    /// <summary>
    /// Logs an info message
    /// </summary>
    /// <param name="msg">Info message</param>
    public static void Info(string msg) => CompileAmbient.Info(msg);
}
