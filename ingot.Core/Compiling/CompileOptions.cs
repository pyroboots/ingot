namespace ingot.Core.Compiling;

/// <summary>
/// Options for a single pack compilation session
/// </summary>
/// <param name="BehaviourPackDir">Output directory for the behaviour pack</param>
/// <param name="ResourcePackDir">Output directory for the resource pack</param>
/// <param name="LogDir">Directory holding ingot.log</param>
/// <param name="Verbose">Whether info logs are written to the console</param>
/// <param name="MaxDegreeOfParallelism">Cap for parallel json emission, null uses the runtime default</param>
public sealed record CompileOptions(
    string BehaviourPackDir,
    string ResourcePackDir,
    string LogDir,
    bool Verbose = true,
    int? MaxDegreeOfParallelism = null);
