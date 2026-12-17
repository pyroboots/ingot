using ingot.Core.Common.Internal;

using Newtonsoft.Json;

namespace ingot.Core.Common.SharedConstructs;

/// <summary>
/// References items with valid tags
/// </summary>
internal class ItemTagsDescriptorJsonConverter : JsonConverter<ItemTagsDescriptor>
{
    public override void WriteJson(JsonWriter writer, ItemTagsDescriptor? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value.AnyTags is null && value.AllTags is null)
            throw new ArgumentException("at least one tag selector must not be null");
        if (value.AnyTags?.Length > 0 && value.AllTags?.Length > 0)
            throw new ArgumentException("tag selector cannot be empty");

        string molang = "";
        if (value.AnyTags is not null)
        {
            string[] tags = value.AnyTags.Select(x => $"'{x}'").ToArray();
            molang += $"q.any_tags({string.Join(',', tags)})";
        }

        if (value.AnyTags is not null && value.AllTags is not null) molang += " && ";

        if (value.AllTags is not null)
        {
            string[] tags = value.AllTags.Select(x => $"'{x}'").ToArray();
            molang += $"q.all_tags({string.Join(',', tags)})";
        }

        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property("tags", molang);
        });
    }

    public override ItemTagsDescriptor? ReadJson(JsonReader reader, Type objectType, ItemTagsDescriptor? existingValue,
        bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// Molang expression built from item tags
/// </summary>
[JsonConverter(typeof(ItemTagsDescriptorJsonConverter))]
public class ItemTagsDescriptor
{
    /// <summary>
    /// Item must have any of these tags to qualify
    /// </summary>
    public Identifier[]? AnyTags = null;
    /// <summary>
    /// Item must have all of these tags to qualify
    /// </summary>
    public Identifier[]? AllTags = null;
}