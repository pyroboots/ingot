using ingot.Core.TraitSystem;

using Newtonsoft.Json;

namespace ingot.Core.Common.Internal;

/// <summary>
/// Internal use interface to handle JSON serialization of traits, singles and dynamic traits
/// </summary>
internal interface ITraitable
{
    /// <summary>
    /// Array of constructed traits to facilitate traits that ingot may not implement
    /// </summary>
    public Trait[] DynamicTraits { get; }

    /// <summary>
    /// Array of components that do not have object bodies: <c>"namespace:component": "string value"</c>
    /// Majority are handled via class properties but this exists for support
    /// </summary>
    public Dictionary<Identifier, object> Singles { get; }

    /// <summary>
    /// Write trait JSON to <see cref="JsonTextWriter"/> <paramref name="w"/>
    /// </summary>
    /// <param name="inst">Instance to read from</param>
    /// <param name="w"><see cref="JsonTextWriter"/> to write JSON to</param>
    /// <param name="type">Expected trait type</param>
    public static void CompileTraits(ITraitable inst, JsonWriter w, TraitSystem.TraitSystem.TraitType type)
    {
        CompilerState.Info("compiling traits...");
        JsonSerializer serializer = JsonSerializer.CreateDefault();
        JsonHelper json = new(w);
        List<Trait> traits = TraitSystem.TraitSystem.GetTraits(inst, type);
        int c = 0;
        foreach (Trait t in traits)
        {
            c++;
            serializer.Serialize(w, t);
            CompilerState.Info($"({c}/{traits.Count}) compiled trait {t.RootTrait!.Name}");
        }

        c = 0;
        foreach (Trait t in inst.DynamicTraits)
        {
            c++;
            serializer.Serialize(w, t);
            CompilerState.Info($"({c}/{inst.DynamicTraits.Length}) compiled dynamic trait {t.Identifier}");
        }
                
        c = 0;
        foreach (var kvp in inst.Singles)
        {
            c++;
            json.Property(kvp.Key.ToString(), kvp.Value);
            CompilerState.Info($"({c}/{inst.DynamicTraits.Length}) compiled single {kvp.Key}");
        }
    }
}