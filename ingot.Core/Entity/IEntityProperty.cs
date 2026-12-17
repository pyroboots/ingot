using System.ComponentModel;

using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using Formatting = ingot.Core.Common.Formatting;

namespace ingot.Core.Behaviour.Entity;

internal class BooleanEntityPropertyJsonConverter : JsonConverter<BooleanEntityProperty>
{
    public override void WriteJson(JsonWriter writer, BooleanEntityProperty? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(BooleanEntityProperty.Type)), value.Type);
            json.Property(Formatting.PascalToSnakeCase(nameof(BooleanEntityProperty.Default)), value.Default);
            json.Property(Formatting.PascalToSnakeCase(nameof(BooleanEntityProperty.ClientSync)), value.ClientSync);
        });
    }
    public override BooleanEntityProperty? ReadJson(JsonReader reader, Type objectType, BooleanEntityProperty? existingValue, bool hasExistingValue, JsonSerializer serializer) => throw new NotImplementedException();
}

internal class EnumEntityPropertyJsonConverter : JsonConverter<EnumEntityProperty>
{
    public override void WriteJson(JsonWriter writer, EnumEntityProperty? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Values.Contains(value.Default) == false)
            throw new InvalidEnumArgumentException($"value {value.Default} is not present in enum ({string.Join(',', value.Values)})");
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(EnumEntityProperty.Type)), value.Type);
            json.Property(Formatting.PascalToSnakeCase(nameof(EnumEntityProperty.Values)), value.Values);
            json.Property(Formatting.PascalToSnakeCase(nameof(EnumEntityProperty.Default)), value.Default);
            json.Property(Formatting.PascalToSnakeCase(nameof(EnumEntityProperty.ClientSync)), value.ClientSync);
        });
    }
    public override EnumEntityProperty? ReadJson(JsonReader reader, Type objectType, EnumEntityProperty? existingValue, bool hasExistingValue, JsonSerializer serializer) => throw new NotImplementedException();
}

internal class FloatEntityPropertyJsonConverter : JsonConverter<FloatEntityProperty>
{
    public override void WriteJson(JsonWriter writer, FloatEntityProperty? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Default > value.Max || value.Default < value.Min)
            throw new ArgumentOutOfRangeException($"value {value.Default} must between the range {value.Max} and {value.Min}");
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(FloatEntityProperty.Type)), value.Type);
            json.Property("range", new[] { value.Min, value.Max });
            json.Property(Formatting.PascalToSnakeCase(nameof(FloatEntityProperty.Default)), value.Default);
            json.Property(Formatting.PascalToSnakeCase(nameof(FloatEntityProperty.ClientSync)), value.ClientSync);
        });
    }
    public override FloatEntityProperty? ReadJson(JsonReader reader, Type objectType, FloatEntityProperty? existingValue, bool hasExistingValue, JsonSerializer serializer) => throw new NotImplementedException();
}

internal class IntEntityPropertyJsonConverter : JsonConverter<IntEntityProperty>
{
    public override void WriteJson(JsonWriter writer, IntEntityProperty? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Default > value.Max || value.Default < value.Min)
            throw new ArgumentOutOfRangeException($"value {value.Default} must between the range {value.Max} and {value.Min}");
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(IntEntityProperty.Type)), value.Type);
            json.Property("range", new[] { value.Min, value.Max });
            json.Property(Formatting.PascalToSnakeCase(nameof(IntEntityProperty.Default)), value.Default);
            json.Property(Formatting.PascalToSnakeCase(nameof(IntEntityProperty.ClientSync)), value.ClientSync);
        });
    }
    public override IntEntityProperty? ReadJson(JsonReader reader, Type objectType, IntEntityProperty? existingValue, bool hasExistingValue, JsonSerializer serializer) => throw new NotImplementedException();
}


/// <summary>
/// Allow data to be stored on entities without needing the use of components in the server side of the entity, similar to block states
/// </summary>
public interface IEntityProperty
{
    /// <summary>
    /// Type of entity property
    /// </summary>
    public string Type { get; }
    
    /// <summary>
    /// Whether this property is accessbile from the client
    /// </summary>
    public bool ClientSync { get; set; }
}

/// <summary>
/// Entity property that can store a boolean state: true or false
/// </summary>
[JsonConverter(typeof(BooleanEntityPropertyJsonConverter))]
public class BooleanEntityProperty : IEntityProperty
{
    /// <inheritdoc/>
    public string Type => "bool";

    /// <summary>
    /// Default value of the property
    /// </summary>
    public required bool Default;

    /// <inheritdoc/>
    public bool ClientSync { get; set; } = true;

}

/// <summary>
/// Entity property that can store an enumeration of possible string values
/// </summary>
[JsonConverter(typeof(EnumEntityPropertyJsonConverter))]
public class EnumEntityProperty : IEntityProperty
{
    /// <inheritdoc/>
    public string Type => "enum";

    /// <summary>
    /// Possible enumeration values
    /// </summary>
    public required string[] Values;

    /// <summary>
    /// Default value of the property
    /// </summary>
    public required string Default;
    
    /// <inheritdoc/>
    public bool ClientSync { get; set; } = true;

}

/// <summary>
/// Entity property that can store a float in a range
/// </summary>
[JsonConverter(typeof(FloatEntityPropertyJsonConverter))]
public class FloatEntityProperty : IEntityProperty
{
    /// <inheritdoc/>
    public string Type => "float";

    /// <summary>
    /// Minimum value of the property
    /// </summary>
    public required float Min;

    /// <summary>
    /// Maximum value of the property
    /// </summary>
    public required float Max;
    
    /// <summary>
    /// Default value of the property
    /// </summary>
    public required float Default;
    
    /// <inheritdoc/>
    public bool ClientSync { get; set; } = true;

}

/// <summary>
/// Entity property that can store an integer in a range
/// </summary>
[JsonConverter(typeof(IntEntityPropertyJsonConverter))]
public class IntEntityProperty : IEntityProperty
{
    /// <inheritdoc/>
    public string Type => "int";

    /// <summary>
    /// Minimum value of the property
    /// </summary>
    public required int Min;

    /// <summary>
    /// Maximum value of the property
    /// </summary>
    public required int Max;
    
    /// <summary>
    /// Default value of the property
    /// </summary>
    public required int Default;
    
    /// <inheritdoc/>
    public bool ClientSync { get; set; } = true;

}