using ingot.Core.Common;
using ingot.Core.Common.Internal;
using ingot.Core.TraitSystem.Traits.Entity;

using Newtonsoft.Json;

using Formatting = ingot.Core.Common.Formatting;

namespace ingot.Core.Behaviour.Entity;

internal class EntityRiderJsonConverter : JsonConverter<EntityRider>
{
    public override void WriteJson(JsonWriter writer, EntityRider? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityRider.EntityType)), value.EntityType.ToString());
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityRider.SpawnEvent)), value.SpawnEvent.ToString());
        });
    }

    public override EntityRider? ReadJson(JsonReader reader, Type objectType, EntityRider? existingValue, bool hasExistingValue,
        JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class EntityFeedItemJsonConverter : JsonConverter<EntityFeedItem>
{
    public override void WriteJson(JsonWriter writer, EntityFeedItem? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityFeedItem.Item)), value.Item.ToString());
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityFeedItem.Growth)), value.Growth);
        });
    }

    public override EntityFeedItem? ReadJson(JsonReader reader, Type objectType, EntityFeedItem? existingValue, bool hasExistingValue,
        JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class EntitySoundEventNameJsonConverter : JsonConverter<EntitySoundEventName>
{
    public override void WriteJson(JsonWriter writer, EntitySoundEventName? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(EntitySoundEventName.Condition)), value.Condition);
            json.Property(Formatting.PascalToSnakeCase(nameof(EntitySoundEventName.EventName)), value.EventName);
        });
    }

    public override EntitySoundEventName? ReadJson(JsonReader reader, Type objectType, EntitySoundEventName? existingValue,
        bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class EntityEventTriggerJsonConverter : JsonConverter<EntityEventTrigger>
{
    public override void WriteJson(JsonWriter writer, EntityEventTrigger? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityEventTrigger.Filters)), value.Filters);
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityEventTrigger.Event)), value.Event);
        });
    }

    public override EntityEventTrigger? ReadJson(JsonReader reader, Type objectType, EntityEventTrigger? existingValue,
        bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class EntityBlockBreakEntryJsonConverter : JsonConverter<EntityBlockBreakEntry>
{
    public override void WriteJson(JsonWriter writer, EntityBlockBreakEntry? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Array(Formatting.PascalToSnakeCase(nameof(EntityBlockBreakEntry.BlockList)), () =>
            {
                foreach (Identifier id in value.BlockList)
                    json.Writer.WriteValue(id.ToString());
            });
            json.Property(Formatting.PascalToSnakeCase(nameof(EntityBlockBreakEntry.OnBlockBroken)), value.OnBlockBroken);
        });
    }

    public override EntityBlockBreakEntry? ReadJson(JsonReader reader, Type objectType, EntityBlockBreakEntry? existingValue,
        bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class EntitySpellEffectJsonConverter : JsonConverter<EntitySpellEffect>
{
    public override void WriteJson(JsonWriter writer, EntitySpellEffect? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property(Formatting.PascalToSnakeCase(nameof(EntitySpellEffect.DisplayOnScreenAnimation)), value.DisplayOnScreenAnimation);
            json.Property(Formatting.PascalToSnakeCase(nameof(EntitySpellEffect.Duration)), value.InfiniteDuration ? "infinite" : value.Duration);
            json.Property(Formatting.PascalToSnakeCase(nameof(EntitySpellEffect.Effect)), value.Effect);
        });
    }

    public override EntitySpellEffect? ReadJson(JsonReader reader, Type objectType, EntitySpellEffect? existingValue,
        bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// Definition of an entity that can ride another entity with the <see cref="IAddrider"/> trait
/// </summary>
[JsonConverter(typeof(EntityRiderJsonConverter))]
public class EntityRider
{
    /// <summary>
    /// The entity type that will be riding
    /// </summary>
    public required Identifier EntityType;
    /// <summary>
    /// The spawn event that will be used when the riding entity is created
    /// </summary>
    public required Identifier SpawnEvent;
}

/// <summary>
/// Definition of an item that can be fed to an entity with the <see cref="IAgeable"/> trait
/// </summary>
[JsonConverter(typeof(EntityFeedItemJsonConverter))]
public class EntityFeedItem
{
    /// <summary>
    /// The item identifier
    /// </summary>
    public required Identifier Item;
    /// <summary>
    /// How much the entity ages when fed this item
    /// </summary>
    public required float Growth;
}

/// <summary>
/// Sound event definition for the <see cref="IAmbientSoundInterval"/> trait
/// </summary>
[JsonConverter(typeof(EntitySoundEventNameJsonConverter))]
public class EntitySoundEventName
{
    /// <summary>
    /// The condition that must be satisfied to select the given ambient sound
    /// </summary>
    public required string Condition;
    /// <summary>
    /// Level sound event to be played as the ambient sound
    /// </summary>
    public required string EventName;
}

/// <summary>
/// Conditionally triggers an entity event
/// </summary>
[JsonConverter(typeof(EntityEventTriggerJsonConverter))]
public class EntityEventTrigger
{
    /// <summary>
    /// The condition that must be satisfied to select the given ambient sound
    /// </summary>
    public required EntityFilter? Filters;
    /// <summary>
    /// Level sound event to be played as the ambient sound
    /// </summary>
    public required string Event;
}

/// <summary>
/// Represents an entry for blocks being broken for the <see cref="IBlockSensor"/> trait
/// </summary>
[JsonConverter(typeof(EntityBlockBreakEntryJsonConverter))]
public class EntityBlockBreakEntry
{
    /// <summary>
    /// List of blocks that trigger the on_block_broken event
    /// </summary>
    public required Identifier[] BlockList;
    /// <summary>
    /// Event to call when a block in block_list is broken
    /// </summary>
    public required Identifier OnBlockBroken;
}

/// <summary>
/// Represents a spell effect for the <see cref="ISpellEffects"/> trait
/// </summary>
[JsonConverter(typeof(EntitySpellEffectJsonConverter))]
public class EntitySpellEffect
{
    /// <summary>
    /// Whether to show a screen animation when this effect is applied
    /// </summary>
    public bool DisplayOnScreenAnimation = false;
    /// <summary>
    /// How long - in seconds - the effect lasts for when applied
    /// </summary>
    public required float Duration;
    /// <summary>
    /// Effect to add to this entity
    /// </summary>
    public required string Effect;
    /// <summary>
    /// Whether to override the effect duration to be infinite
    /// </summary>
    public bool InfiniteDuration = false;
}
