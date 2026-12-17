using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using Formatting = ingot.Core.Common.Formatting;

namespace ingot.Core.Behaviour.Recipe;

/// <summary>
/// Represents a smelting recipe
/// </summary>
internal class FurnaceRecipeJsonConverter : JsonConverter<FurnaceRecipe>
{
public override void WriteJson(JsonWriter writer, FurnaceRecipe? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonWriter? warnHolder = writer;
        CompilerState.Push(value.Identifier.ToString());

        

        JsonHelper json = new(writer);

        writer.WriteStartObject();

        json.Property("format_version", "1.12");
        json.Object("minecraft:recipe_furnace", () =>
        {
            json.Object("description", () =>
            {
                json.Property("identifier", value.Identifier.ToString());
            });
            json.Property("tags", value.Tags);

            json.Property("input", value.Input);
            json.Property("output", value.Output);
        });

        writer.WriteEndObject();

        CompilerState.Pop();
        
    }

    public override FurnaceRecipe? ReadJson(JsonReader reader, Type objectType, FurnaceRecipe? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// A furnace recipe
/// </summary>
[JsonConverter(typeof(FurnaceRecipeJsonConverter))]
public abstract class FurnaceRecipe : IRecipe
{
    /// <inheritdoc/>
    public abstract Identifier Identifier { get; }

    /// <summary>
    /// Array of valid smelting interfaces this recipe can be used on
    /// </summary>
    public virtual string[] Tags => ["furnace"];

    /// <summary>
    /// The item to be smelted
    /// </summary>
    public abstract Identifier Input { get; }
    /// <summary>
    /// The result item after smelting <see cref="Input"/>
    /// </summary>
    public abstract Identifier Output { get; }

    /// <inheritdoc/>
    public string Compile() => CompileFromInstance(this);

    /// <inheritdoc/>
    public static string Compile(Type tType)
    {
        FurnaceRecipe inst = RecipeCompileHelper.CreateInstance<FurnaceRecipe>(tType);
        return CompileFromInstance(inst);
    }
    
    /// <inheritdoc/>
    public static string Compile<TConcreteType>() where TConcreteType : FurnaceRecipe, new() => Compile(typeof(TConcreteType));

    /// <inheritdoc/>
        public static string CompileFromInstance(FurnaceRecipe value) => JsonHelper.CompileToString(value);

}