using ingot.Core;
using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using static ingot.Core.Common.Internal.JsonHelper;

namespace ingot.Core.Behaviour.Loot;

internal class LootEntryJsonConverter<TEntry> : JsonConverter<TEntry> where TEntry : LootEntry
{
    public override void WriteJson(JsonWriter writer, TEntry? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value.Weight <= 0)
        {
            JsonWriter? warnWriter = writer;
            CompilerState.Warn(ref warnWriter, "loot entry has non-positive weight");
        }

        JsonHelper json = new(writer);
        writer.WriteStartObject();
        json.Property("type", value.EntryType);
        value.WriteEntry(json);
        if (value.Weight != 1)
            json.Property("weight", value.Weight);
        if (value.Functions.Length > 0)
        {
            json.Array("functions", () =>
            {
                foreach (LootFunction function in value.Functions)
                    json.Serialize(function);
            });
        }
        writer.WriteEndObject();
    }

    public override TEntry? ReadJson(JsonReader reader, Type objectType, TEntry? existingValue, bool hasExistingValue,
        JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// A single entry within a loot pool
/// </summary>
public abstract class LootEntry
{
    /// <summary>
    /// Relative chance for this entry to be selected. Defaults to 1.
    /// </summary>
    public int Weight = 1;
    /// <summary>
    /// Functions applied to the result when this entry is selected
    /// </summary>
    public LootFunction[] Functions = [];

    /// <summary>
    /// Bedrock entry type (e.g. <c>item</c>, <c>empty</c>)
    /// </summary>
    public abstract string EntryType { get; }

    /// <summary>
    /// Writes entry-type-specific properties
    /// </summary>
    internal abstract void WriteEntry(JsonHelper json);
}

/// <summary>
/// Drops a specific item
/// </summary>
[JsonConverter(typeof(LootEntryJsonConverter<ItemLootEntry>))]
public class ItemLootEntry : LootEntry
{
    /// <summary>
    /// Item to drop
    /// </summary>
    public Identifier Item;

    /// <summary>
    /// Creates an item loot entry
    /// </summary>
    public ItemLootEntry(Identifier item) => Item = item;

    /// <inheritdoc/>
    public override string EntryType => "item";

    /// <inheritdoc/>
    internal override void WriteEntry(JsonHelper json)
    {
        json.Property("name", Item.ToString());
    }
}

/// <summary>
/// Represents no loot on a roll
/// </summary>
[JsonConverter(typeof(LootEntryJsonConverter<EmptyLootEntry>))]
public class EmptyLootEntry : LootEntry
{
    /// <inheritdoc/>
    public override string EntryType => "empty";

    /// <inheritdoc/>
    internal override void WriteEntry(JsonHelper json) { }
}