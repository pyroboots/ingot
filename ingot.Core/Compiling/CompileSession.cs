using System.Diagnostics;

using ingot.Core.Common;
using ingot.Core.Scripting;

namespace ingot.Core.Compiling;

/// <summary>
/// Orchestrates one pack compilation
/// </summary>
public sealed class CompileSession
{
    private readonly Pack _pack;
    private readonly CompileOptions _options;

    /// <summary>
    /// Context active while Run executes, otherwise null
    /// </summary>
    public CompileContext? Context { get; private set; }

    /// <summary>
    /// Creates a session
    /// </summary>
    /// <param name="pack">Pack to compile</param>
    /// <param name="options">Session options</param>
    public CompileSession(Pack pack, CompileOptions options)
    {
        _pack = pack ?? throw new ArgumentNullException(nameof(pack));
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Runs the full pipeline and returns a summary
    /// </summary>
    public CompileResult Run()
    {
        DeleteOutput(_options.BehaviourPackDir);
        DeleteOutput(_options.ResourcePackDir);

        if (_options.Verbose)
            Ingot.WriteHeader();

        CompileContext ctx = new(_pack, _options);
        Context = ctx;

        return CompileContext.RunWithCurrent(ctx, () =>
        {
            Stopwatch timer = Stopwatch.StartNew();
            ctx.Push(_pack.Name);
            _pack.ScriptRegistry.Clear();
            _pack.RequiresScriptModule = false;

            ctx.Log.Info(ctx.GetTrace(), "pack compilation started");
            ctx.Log.Info(ctx.GetTrace(), "compiling bp...");
            _pack.CompileBehaviour(_options.BehaviourPackDir);
            _pack.RequiresScriptModule = ScriptCompiler.Compile(_pack, _options.BehaviourPackDir);

            ctx.Log.Info(ctx.GetTrace(), "compiling rp...");
            _pack.CompileResources(_options.ResourcePackDir);

            ManifestWriter.WriteBehaviourPackManifest(_pack, Path.Combine(_options.BehaviourPackDir, "manifest.json"));
            ManifestWriter.WriteResourcePackManifest(_pack, Path.Combine(_options.ResourcePackDir, "manifest.json"));

            if (_pack.PackIcon is not null)
            {
                File.Copy(_pack.PackIcon, Path.Combine(_options.BehaviourPackDir, "pack_icon.png"), true);
                File.Copy(_pack.PackIcon, Path.Combine(_options.ResourcePackDir, "pack_icon.png"), true);
            }

            string? logPath = null;
            if (_options.Verbose)
            {
                logPath = Path.Combine(_options.LogDir, "ingot.log");
                File.WriteAllText(logPath, string.Join('\n', ctx.Log.GetLogs()));
                Console.ForegroundColor = ctx.Log.WarningCount == 0 ? ConsoleColor.Green : ConsoleColor.Red;
                Console.WriteLine($"warning count: {ctx.Log.WarningCount}");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"info count: {ctx.Log.InfoCount}");
                Console.WriteLine("ingot compilation log available at " + logPath);
                Console.WriteLine($"pack compiled in {timer.ElapsedMilliseconds}ms");
                Console.ResetColor();
            }

            ctx.Pop();
            Context = null;
            timer.Stop();
            return new CompileResult(timer.Elapsed, ctx.Log.WarningCount, ctx.Log.InfoCount, logPath);
        });
    }

    private static void DeleteOutput(string dir)
    {
        if (Directory.Exists(dir))
            Directory.Delete(dir, true);
    }
}
