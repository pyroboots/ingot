using ingot.Core.Behaviour.Item;

using Newtonsoft.Json;

namespace ingot.Core.Common.SharedConstructs;

/// <summary>
/// References an item type
/// </summary>
internal class ItemTypeDescriptorJsonConverter : JsonConverter<ItemTypeDescriptor>
{
    public override void WriteJson(JsonWriter writer, ItemTypeDescriptor? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        writer.WriteValue(value.Name.ToString());
    }

    public override ItemTypeDescriptor? ReadJson(JsonReader reader, Type objectType, ItemTypeDescriptor? existingValue,
        bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// Describes an item type by identifier
/// </summary>
[JsonConverter(typeof(ItemTypeDescriptorJsonConverter))]
public class ItemTypeDescriptor
{
    /// <summary>
    /// Identifier of the item
    /// </summary>
    public required Identifier Name;

    /// <summary>
    /// <see cref="ItemTypeDescriptor"/> -> <see cref="string"/>
    /// </summary>
    public static implicit operator string(ItemTypeDescriptor descriptor) => descriptor.Name.ToString();
    /// <summary>
    /// <see cref="string"/> -> <see cref="ItemTypeDescriptor"/>
    /// </summary>
    public static implicit operator ItemTypeDescriptor(string str) => new() { Name = str };
    /// <summary>
    /// <see cref="Item"/> -> <see cref="ItemTypeDescriptor"/>
    /// </summary>
    public static implicit operator ItemTypeDescriptor(Item item) => new() { Name = item.Identifier };
}