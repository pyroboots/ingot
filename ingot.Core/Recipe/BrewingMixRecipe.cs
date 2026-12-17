using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using Formatting = ingot.Core.Common.Formatting;

namespace ingot.Core.Behaviour.Recipe;

/// <summary>
/// Represents a crafting recipe with a specific pattern
/// </summary>
internal class BrewingMixRecipeJsonConverter : JsonConverter<BrewingMixRecipe>
{
public override void WriteJson(JsonWriter writer, BrewingMixRecipe? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonWriter? warnHolder = writer;
        CompilerState.Push(value.Identifier.ToString());

        

        JsonHelper json = new(writer);

        writer.WriteStartObject();

        json.Property("format_version", "1.12");
        json.Object("minecraft:recipe_brewing_mix", () =>
        {
            json.Object("description", () =>
            {
                json.Property("identifier", value.Identifier.ToString());
            });
            json.Property("tags", value.Tags);

            if (value.Input.HasAuxiliary == false)
                CompilerState.Warn(ref warnHolder, "recipe input intended to be potion type, yet has no auxiliary");
            if (value.Output.HasAuxiliary == false)
                CompilerState.Warn(ref warnHolder, "recipe output intended to be potion type, yet has no auxiliary");

            json.Property("input", value.Input);
            json.Property("reagent", value.Reagent);
            json.Property("output", value.Output);
        });

        writer.WriteEndObject();

        CompilerState.Pop();
        
    }

    public override BrewingMixRecipe? ReadJson(JsonReader reader, Type objectType, BrewingMixRecipe? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// A brewing mix recipe
/// </summary>
[JsonConverter(typeof(BrewingMixRecipeJsonConverter))]
public abstract class BrewingMixRecipe : IRecipe
{
    /// <inheritdoc/>
    public abstract Identifier Identifier { get; }

    /// <summary>
    /// Array of valid crafting brewing this recipe can be used on
    /// </summary>
    public virtual string[] Tags => ["brewing_stand"];

    /// <summary>
    /// The potion or bottle item placed in the brewing stand input slot.
    /// </summary>
    public abstract Identifier Input { get; }
    /// <summary>
    /// The ingredient added to the brewing stand (e.g. nether wart, blaze powder).
    /// </summary>
    public abstract Identifier Reagent { get; }
    /// <summary>
    /// The resulting item after brewing completes.
    /// </summary>
    public abstract Identifier Output { get; }

    /// <inheritdoc/>
    public string Compile() => CompileFromInstance(this);

    /// <inheritdoc/>
    public static string Compile(Type tType)
    {
        BrewingMixRecipe inst = RecipeCompileHelper.CreateInstance<BrewingMixRecipe>(tType);
        return CompileFromInstance(inst);
    }

    /// <inheritdoc/>
    public static string Compile<TConcreteType>() where TConcreteType : BrewingMixRecipe, new() => Compile(typeof(TConcreteType));

    /// <inheritdoc/>
        public static string CompileFromInstance(BrewingMixRecipe value) => JsonHelper.CompileToString(value);

}