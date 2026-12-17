namespace ingot.Core.Compiling;

/// <summary>
/// Immutable compile path prefix used in log lines
/// </summary>
/// <param name="Path">Trace path</param>
public readonly record struct CompileTrace(string Path)
{
    /// <summary>
    /// Creates the root trace for a pack
    /// </summary>
    /// <param name="packName">Pack name</param>
    public static CompileTrace Root(string packName) => new(packName);

    /// <summary>
    /// Appends a path segment
    /// </summary>
    /// <param name="segment">Segment to append</param>
    public CompileTrace Child(string segment) =>
        string.IsNullOrEmpty(Path) ? new CompileTrace(segment) : new CompileTrace(Path + "/" + segment);

    /// <inheritdoc/>
    public override string ToString() => Path;
}
