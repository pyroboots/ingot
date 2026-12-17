using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using static ingot.Core.Common.Internal.JsonHelper;

using Formatting = Newtonsoft.Json.Formatting;

namespace ingot.Core.Behaviour.Recipe;

/// <summary>
/// Represents a crafting recipe with no pattern
/// </summary>
internal class ShapelessRecipeJsonConverter : JsonConverter<ShapelessRecipe>
{
public override void WriteJson(JsonWriter writer, ShapelessRecipe? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonWriter? warnHolder = writer;
        CompilerState.Push(value.Identifier.ToString());

        

        JsonHelper json = new(writer);

        writer.WriteStartObject();

        json.Property("format_version", "1.12");
        json.Object("minecraft:recipe_shapeless", () =>
        {
            json.Object("description", () =>
            {
                json.Property("identifier", value.Identifier.ToString());
            });
            json.Property("tags", value.Tags);

            CompilerState.Info("compiling ingredients...");
            json.Array("ingredients", () =>
            {
                int c = 0;
                foreach (RecipeItem i in value.Ingredients)
                {
                    c++;
                    json.Serialize(i);
                    CompilerState.Info($"({c}/{value.Ingredients.Length}) compiled ingredient {i.Item}");
                }
            });
            CompilerState.Info("compiled ingredients");

            json.Property("result", value.Result);
        });

        writer.WriteEndObject();

        CompilerState.Pop();
        
    }

    public override ShapelessRecipe? ReadJson(JsonReader reader, Type objectType, ShapelessRecipe? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// A shapeless crafting recipe
/// </summary>
[JsonConverter(typeof(ShapelessRecipeJsonConverter))]
public abstract class ShapelessRecipe : IRecipe
{
    /// <inheritdoc/>
    public abstract Identifier Identifier { get; }

    /// <summary>
    /// Array of valid crafting interfaces this recipe can be used on
    /// </summary>
    public virtual string[] Tags => ["crafting_table"];
    /// <summary>
    /// Array of ingredients used to create the <see cref="Result"/>
    /// </summary>
    public abstract RecipeItem[] Ingredients { get; }
    /// <summary>
    /// Resulting item from the <see cref="Ingredients"/>
    /// </summary>
    public abstract RecipeItem Result { get; }

    /// <inheritdoc/>
    public string Compile() => CompileFromInstance(this);

    /// <inheritdoc/>
    public static string Compile(Type tType)
    {
        ShapelessRecipe inst = RecipeCompileHelper.CreateInstance<ShapelessRecipe>(tType);
        return CompileFromInstance(inst);
    }
    
    /// <inheritdoc/>
    public static string Compile<TConcreteType>() where TConcreteType : ShapelessRecipe, new() => Compile(typeof(TConcreteType));

    /// <inheritdoc/>
        public static string CompileFromInstance(ShapelessRecipe value) => JsonHelper.CompileToString(value);

}

/// <summary>
/// Represents an ingredient or output item in a crafting recipe
/// </summary>
internal class RecipeItemJsonConverter : JsonConverter<RecipeItem>
{
    public override void WriteJson(JsonWriter writer, RecipeItem? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        writer.WriteStartObject();
        json.Property("item", value.Item.ToString());
        json.Property("count", value.Count);
        json.Property("tag", value.Tag);
        writer.WriteEndObject();
    }

    public override RecipeItem? ReadJson(JsonReader reader, Type objectType, RecipeItem? existingValue, bool hasExistingValue,
        JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// An item or tag entry used by recipes
/// </summary>
[JsonConverter(typeof(RecipeItemJsonConverter))]
public record RecipeItem
{
    /// <summary>
    /// Identifier of the item
    /// </summary>
    public required Identifier Item;
    /// <summary>
    /// Amount of <see cref="Item"/> required
    /// </summary>
    public int Count = 1;
    /// <summary>
    /// An item tag that matches multiple items
    /// </summary>
    public string? Tag = null;
}