using System.Text;

using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using static ingot.Core.Common.Internal.JsonHelper;

using Formatting = ingot.Core.Common.Formatting;

namespace ingot.Core.TraitSystem;

internal class TraitPropertyJsonConverter : JsonConverter<TraitProperty>
{
    public override void WriteJson(JsonWriter writer, TraitProperty? value, JsonSerializer serializer)
    {
        if (value is null) throw new ArgumentNullException(nameof(value));
        JsonHelper json = new(writer);
        
        json.Property(Formatting.PascalToSnakeCase(value.Name), value.Value);
    }

    public override TraitProperty? ReadJson(JsonReader reader, Type objectType, TraitProperty? existingValue, bool hasExistingValue,
        JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Contains reflected data of a member in a trait interface
/// </summary>
[JsonConverter(typeof(TraitPropertyJsonConverter))]
public record TraitProperty
{
    /// <summary>
    /// Creates a reflected trait property ready for JSON compilation.
    /// </summary>
    /// <param name="name">Property name on the trait interface.</param>
    /// <param name="value">Runtime value of the property.</param>
    public TraitProperty(string name, object? value)
    {
        Name = name;
        Value = value;
    }
    
    /// <summary>
    /// Property name on the trait interface.
    /// </summary>
    public string Name;
    /// <summary>
    /// Runtime value of the property.
    /// </summary>
    public object? Value;
}

internal class TraitJsonConverter : JsonConverter<Trait>
{
    public override void WriteJson(JsonWriter writer, Trait? value, JsonSerializer serializer)
    {
        if (value is null) throw new ArgumentNullException(nameof(value));
        JsonHelper json = new(writer);

        json.Object(value.Identifier.ToString(), () =>
        {
            foreach (TraitProperty property in value.Properties)
                serializer.Serialize(writer, property);
        });
    }

    public override Trait? ReadJson(JsonReader reader, Type objectType, Trait? existingValue, bool hasExistingValue,
        JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Contains reflected data of a trait interface
/// </summary>
[JsonConverter(typeof(TraitJsonConverter))]
public class Trait : IIdentifiable
{
    /// <inheritdoc/>
    public Identifier Identifier { get; }

    /// <summary>
    /// Creates a <see cref="Trait"/> from a component identifier and the concrete trait interface type.
    /// </summary>
    /// <param name="identifier">Bedrock component identifier (e.g. <c>minecraft:food</c>).</param>
    /// <param name="root">Concrete trait interface type implemented by the content class.</param>
    public Trait(Identifier identifier, Type? root = null)
    {
        Identifier = identifier;
        RootTrait = root;
    }

    /// <summary>
    /// List of properties in a trait at runtime
    /// </summary>
    public List<TraitProperty> Properties = new();
    /// <summary>
    /// The concrete type this trait is derived from
    /// </summary>
    public Type? RootTrait;
}