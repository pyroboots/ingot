using System.Reflection;

namespace ingot.Core.TraitSystem;

/// <summary>
/// Sets hooks to fire before and after compilation of a content type
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class CompileHooksAttribute : Attribute
{
    /// <summary>
    /// Type containing the hook methods, derived from <see cref="ICompileHooks"/>
    /// </summary>
    public readonly Type HookType;

    /// <summary>
    /// Creates the attribute
    /// </summary>
    /// <param name="hook">Type containing the hook methods</param>
    public CompileHooksAttribute(Type hook) => HookType = hook;
}

/// <summary>
/// Pre and post compilation hooks for content types
/// </summary>
public interface ICompileHooks
{
    /// <summary>
    /// Fired before compilation
    /// </summary>
    /// <param name="inst">Instance about to be compiled</param>
    void PreCompile(object inst);

    /// <summary>
    /// Fired after compilation, can replace the emitted json
    /// </summary>
    /// <param name="json">Compiled json</param>
    /// <returns>Replacement json, or null to keep the compiled json</returns>
    string? PostCompile(string json);
}

internal static class CompileHooks
{
    internal static string Apply(object instance, Func<string> compile)
    {
        CompileHooksAttribute? attribute = instance.GetType().GetCustomAttribute<CompileHooksAttribute>();
        if (attribute is null)
            return compile();

        ICompileHooks hooks = (ICompileHooks)Activator.CreateInstance(attribute.HookType)!;
        hooks.PreCompile(instance);
        string json = compile();
        return hooks.PostCompile(json) ?? json;
    }
}
