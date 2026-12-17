using Newtonsoft.Json;

namespace ingot.Core.Compiling;

/// <summary>
/// Ambient access to the active compilation for call sites that cannot take an explicit context
/// </summary>
public static class CompileAmbient
{
    /// <summary>
    /// Active context, or null when detached
    /// </summary>
    public static CompileContext? ContextOrNull => CompileContext.Current;

    /// <summary>
    /// Active pack, or null when detached
    /// </summary>
    public static Pack? PackOrNull
    {
        get
        {
            Pack? pack = CompileContext.Current?.Pack;
            return pack is null || pack.Name == "detached" ? null : pack;
        }
    }

    internal static CompileContext Require()
    {
        CompileContext? current = CompileContext.Current;
        if (current is not null)
            return current;

        // a detached context lets content compile standalone outside a full session
        Pack pack = Pack.Create(Guid.NewGuid().ToString(), "detached", "detached compilation");
        CompileContext detached = new(pack,
            new CompileOptions(Path.GetTempPath(), Path.GetTempPath(), Path.GetTempPath(), false));
        CompileContext.SetCurrent(detached);
        return detached;
    }

    /// <summary>
    /// Active pack, throwing when detached
    /// </summary>
    public static Pack RequirePack() =>
        PackOrNull ?? throw new InvalidOperationException("pack registration is only valid during compilation");

    /// <summary>
    /// Pushes a trace segment
    /// </summary>
    /// <param name="segment">Segment to push</param>
    public static void Push(string segment) => Require().Push(segment);

    /// <summary>
    /// Pops the current trace segment
    /// </summary>
    public static void Pop() => Require().Pop();

    /// <summary>
    /// Logs an info message
    /// </summary>
    /// <param name="msg">Message to log</param>
    public static void Info(string msg)
    {
        CompileContext ctx = Require();
        ctx.Log.Info(ctx.GetTrace(), msg);
    }

    /// <summary>
    /// Logs a warning
    /// </summary>
    /// <param name="msg">Message to log</param>
    public static void Warn(string msg)
    {
        JsonWriter? writer = null;
        Warn(ref writer, msg);
    }

    /// <summary>
    /// Logs a warning and optionally annotates JSON output
    /// </summary>
    /// <param name="writer">Writer to annotate, if any</param>
    /// <param name="msg">Message to log</param>
    public static void Warn(ref JsonWriter? writer, string msg)
    {
        CompileContext ctx = Require();
        ctx.Log.Warn(ctx.GetTrace(), msg, ref writer);
    }
}
