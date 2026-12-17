namespace ingot.Core.Compiling;

/// <summary>
/// Per compilation state: pack, options, log and deferred registrations
/// </summary>
public sealed class CompileContext
{
    private static readonly AsyncLocal<CompileContext?> Ambient = new();
    private static readonly AsyncLocal<Stack<string>?> WorkerTrace = new();

    /// <summary>
    /// Active context for the current async flow, if any
    /// </summary>
    public static CompileContext? Current => Ambient.Value;

    /// <summary>
    /// Pack being compiled
    /// </summary>
    public Pack Pack { get; }

    /// <summary>
    /// Session options
    /// </summary>
    public CompileOptions Options { get; }

    /// <summary>
    /// Thread safe log for this session
    /// </summary>
    public CompileLog Log { get; }

    /// <summary>
    /// Registrations deferred until after content emit
    /// </summary>
    public SideEffectBag SideEffects { get; } = new();

    internal Stack<string> TraceStack { get; } = new(["pack"]);

    private Stack<string> ActiveTraceStack => WorkerTrace.Value ?? TraceStack;

    internal static void SetCurrent(CompileContext? context) => Ambient.Value = context;

    /// <summary>
    /// Runs an action with this context installed as current
    /// </summary>
    /// <param name="context">Context to install</param>
    /// <param name="action">Action to run</param>
    public static void RunWithCurrent(CompileContext context, Action action)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(action);

        CompileContext? previous = Ambient.Value;
        Ambient.Value = context;
        try
        {
            action();
        }
        finally
        {
            Ambient.Value = previous;
        }
    }

    /// <summary>
    /// Runs a function with this context installed as current
    /// </summary>
    /// <typeparam name="T">Result type</typeparam>
    /// <param name="context">Context to install</param>
    /// <param name="func">Function to run</param>
    public static T RunWithCurrent<T>(CompileContext context, Func<T> func)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(func);

        CompileContext? previous = Ambient.Value;
        Ambient.Value = context;
        try
        {
            return func();
        }
        finally
        {
            Ambient.Value = previous;
        }
    }

    /// <summary>
    /// Creates a context for a pack
    /// </summary>
    /// <param name="pack">Pack being compiled</param>
    /// <param name="options">Session options</param>
    public CompileContext(Pack pack, CompileOptions options)
    {
        Pack = pack ?? throw new ArgumentNullException(nameof(pack));
        Options = options ?? throw new ArgumentNullException(nameof(options));
        Log = new CompileLog { ShowInfoLogs = options.Verbose };
    }

    // parallel workers get their own trace stack so Push/Pop cannot race
    internal static void RunWithWorkerTrace(CompileContext ctx, IEnumerable<string> seedSegments, Action action)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(seedSegments);
        ArgumentNullException.ThrowIfNull(action);

        Stack<string> stack = new();
        foreach (string segment in ctx.TraceStack.Reverse().Concat(seedSegments))
            stack.Push(segment);

        Stack<string>? previous = WorkerTrace.Value;
        WorkerTrace.Value = stack;
        try
        {
            action();
        }
        finally
        {
            WorkerTrace.Value = previous;
        }
    }

    /// <summary>
    /// Current trace path for log lines
    /// </summary>
    public string GetTrace() => string.Join('/', ActiveTraceStack.ToArray().Reverse());

    /// <summary>
    /// Pushes a trace segment
    /// </summary>
    /// <param name="segment">Segment to push</param>
    public void Push(string segment) => ActiveTraceStack.Push(segment);

    /// <summary>
    /// Pops the current trace segment
    /// </summary>
    public void Pop() => ActiveTraceStack.Pop();
}
