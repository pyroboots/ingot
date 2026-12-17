using System.Collections.Concurrent;

namespace ingot.Core.Compiling;

/// <summary>
/// Emits json files in parallel with an isolated trace stack per worker
/// </summary>
internal static class ParallelJson
{
    /// <summary>
    /// One json file to emit
    /// </summary>
    /// <param name="Path">Absolute output path</param>
    /// <param name="Compile">Serializes the content, called on the worker thread</param>
    /// <param name="Trace">Trace segments used for log lines</param>
    /// <param name="Label">Human readable label for progress logs</param>
    internal readonly record struct Output(string Path, Func<string> Compile, string[] Trace, string Label);

    /// <summary>
    /// Serializes and writes all outputs, logging progress through the session
    /// </summary>
    /// <param name="outputs">Files to emit</param>
    /// <param name="ctx">Active compilation context</param>
    internal static void Write(IEnumerable<Output> outputs, CompileContext ctx)
    {
        Output[] items = outputs.ToArray();
        if (items.Length == 0)
            return;

        int cap = ctx.Options.MaxDegreeOfParallelism ?? -1;
        ParallelOptions options = new() { MaxDegreeOfParallelism = cap };
        ConcurrentQueue<string> errors = new();

        Parallel.ForEach(items, options, item =>
        {
            try
            {
                CompileContext.RunWithWorkerTrace(ctx, item.Trace, () =>
                {
                    string json = item.Compile();
                    string? dir = Path.GetDirectoryName(item.Path);
                    if (!string.IsNullOrEmpty(dir))
                        Directory.CreateDirectory(dir);
                    File.WriteAllText(item.Path, json);

                    CompileContext? current = CompileContext.Current;
                    current?.Log.Info(current.GetTrace(), $"compiled {item.Label}");
                });
            }
            catch (Exception ex)
            {
                errors.Enqueue($"{item.Path}: {ex.Message}");
            }
        });

        if (errors.TryDequeue(out string? first))
            throw new InvalidOperationException($"failed to emit json: {first}");
    }
}
