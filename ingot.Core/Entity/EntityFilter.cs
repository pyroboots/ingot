using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using Formatting = ingot.Core.Common.Formatting;

namespace ingot.Core.Behaviour.Entity;

/// <summary>
/// C# representation of an entity filter
/// </summary>
internal class EntityFilterJsonConverter : JsonConverter<EntityFilter>
{
    public override void WriteJson(JsonWriter writer, EntityFilter? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityFilter.AllOf)), value.AllOf);
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityFilter.AnyOf)), value.AnyOf);
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityFilter.NoneOf)), value.NoneOf);
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityFilter.Subject)), Enums.Target_AsString(value.Subject));
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityFilter.Operator)), value.Operator);
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityFilter.Test)), value.Test);
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityFilter.Value)), value.Value);
        });
    }

    public override EntityFilter? ReadJson(JsonReader reader, Type objectType, EntityFilter? existingValue, bool hasExistingValue,
        JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// Filter used by entity events to select targets
/// </summary>
[JsonConverter(typeof(EntityFilterJsonConverter))]
public class EntityFilter
{
    /// <summary>
    /// Array of <see cref="EntityFilter"/> where all have to be <c>true</c> to pass
    /// </summary>
    public EntityFilter[] AllOf = [];
    /// <summary>
    /// Array of <see cref="EntityFilter"/> where any can be <c>true</c> to pass
    /// </summary>
    public EntityFilter[] AnyOf = [];
    /// <summary>
    /// Array of <see cref="EntityFilter"/> where none have to be <c>true</c> to pass
    /// </summary>
    public EntityFilter[] NoneOf = [];

    /// <summary>
    /// Instigator to run the test on
    /// </summary>
    public required Enums.Target Subject;
    /// <summary>
    /// Which mathematical operator to use
    /// </summary>
    public required string Operator;
    /// <summary>
    /// Test to run
    /// </summary>
    public required string Test;
    /// <summary>
    /// Value to test against. <c>Test (operator) Value</c>
    /// </summary>
    public required dynamic Value;
}