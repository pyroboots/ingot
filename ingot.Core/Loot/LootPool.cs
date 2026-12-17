using ingot.Core;
using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using static ingot.Core.Common.Internal.JsonHelper;

namespace ingot.Core.Behaviour.Loot;

/// <summary>
/// A pool of weighted loot entries rolled one or more times
/// </summary>
internal class LootPoolJsonConverter : JsonConverter<LootPool>
{
    public override void WriteJson(JsonWriter writer, LootPool? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value.Entries.Length == 0)
        {
            JsonWriter? warnWriter = writer;
            CompilerState.Warn(ref warnWriter, "loot pool has no entries");
        }

        JsonHelper json = new(writer);
        writer.WriteStartObject();
        json.Property("rolls", value.Rolls);
        json.Array("entries", () =>
        {
            foreach (LootEntry entry in value.Entries)
                json.Serialize(entry);
        });
        writer.WriteEndObject();
    }

    public override LootPool? ReadJson(JsonReader reader, Type objectType, LootPool? existingValue, bool hasExistingValue,
        JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// A single roll pool inside a loot table
/// </summary>
[JsonConverter(typeof(LootPoolJsonConverter))]
public class LootPool
{
    /// <summary>
    /// How many times to roll this pool
    /// </summary>
    public IntRange Rolls { get; set; } = 1;
    /// <summary>
    /// Weighted entries to select from on each roll
    /// </summary>
    public required LootEntry[] Entries { get; init; }
}