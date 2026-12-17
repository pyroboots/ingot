namespace ingot.Core.Compiling;

/// <summary>
/// Outcome of a finished compilation
/// </summary>
/// <param name="Elapsed">Wall clock time spent compiling</param>
/// <param name="WarningCount">Warnings recorded during the session</param>
/// <param name="InfoCount">Info messages recorded during the session</param>
/// <param name="LogPath">Path to ingot.log when verbose logging wrote one</param>
public sealed record CompileResult(TimeSpan Elapsed, int WarningCount, int InfoCount, string? LogPath);
