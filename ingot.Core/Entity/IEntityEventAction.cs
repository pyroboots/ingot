using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

namespace ingot.Core.Behaviour.Entity;

internal class ComponentGroupRemoveEntityEventActionJsonConverter : JsonConverter<ComponentGroupRemoveEntityEventAction>
{
    public override void WriteJson(JsonWriter writer, ComponentGroupRemoveEntityEventAction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        value.Write(writer);
    }

    public override ComponentGroupRemoveEntityEventAction? ReadJson(JsonReader reader, Type objectType, ComponentGroupRemoveEntityEventAction? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class ComponentGroupAddEntityEventActionJsonConverter : JsonConverter<ComponentGroupAddEntityEventAction>
{
    public override void WriteJson(JsonWriter writer, ComponentGroupAddEntityEventAction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        value.Write(writer);
    }

    public override ComponentGroupAddEntityEventAction? ReadJson(JsonReader reader, Type objectType, ComponentGroupAddEntityEventAction? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class DropItemEntityEventActionJsonConverter : JsonConverter<DropItemEntityEventAction>
{
    public override void WriteJson(JsonWriter writer, DropItemEntityEventAction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        value.Write(writer);
    }

    public override DropItemEntityEventAction? ReadJson(JsonReader reader, Type objectType, DropItemEntityEventAction? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class EmitParticleEntityEventActionJsonConverter : JsonConverter<EmitParticleEntityEventAction>
{
    public override void WriteJson(JsonWriter writer, EmitParticleEntityEventAction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        value.Write(writer);
    }

    public override EmitParticleEntityEventAction? ReadJson(JsonReader reader, Type objectType, EmitParticleEntityEventAction? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class EmitVibrationEntityEventActionJsonConverter : JsonConverter<EmitVibrationEntityEventAction>
{
    public override void WriteJson(JsonWriter writer, EmitVibrationEntityEventAction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        value.Write(writer);
    }

    public override EmitVibrationEntityEventAction? ReadJson(JsonReader reader, Type objectType, EmitVibrationEntityEventAction? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class RandomizeEntityEventActionJsonConverter : JsonConverter<RandomizeEntityEventAction>
{
    public override void WriteJson(JsonWriter writer, RandomizeEntityEventAction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        value.Write(writer);
    }

    public override RandomizeEntityEventAction? ReadJson(JsonReader reader, Type objectType, RandomizeEntityEventAction? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class SequenceEntityEventActionJsonConverter : JsonConverter<SequenceEntityEventAction>
{
    public override void WriteJson(JsonWriter writer, SequenceEntityEventAction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        value.Write(writer);
    }

    public override SequenceEntityEventAction? ReadJson(JsonReader reader, Type objectType, SequenceEntityEventAction? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class TriggerEntityEventActionJsonConverter : JsonConverter<TriggerEntityEventAction>
{
    public override void WriteJson(JsonWriter writer, TriggerEntityEventAction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        value.Write(writer);
    }

    public override TriggerEntityEventAction? ReadJson(JsonReader reader, Type objectType, TriggerEntityEventAction? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

internal class QueueCommandEntityEventActionJsonConverter : JsonConverter<QueueCommandEntityEventAction>
{
    public override void WriteJson(JsonWriter writer, QueueCommandEntityEventAction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        value.Write(writer);
    }

    public override QueueCommandEntityEventAction? ReadJson(JsonReader reader, Type objectType, QueueCommandEntityEventAction? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}


/// <summary>
/// C# representation of an action in an entity event
/// </summary>
public interface IEntityEventAction
{
    /// <summary>
    /// Name of the entity event action
    /// </summary>
    public string Name { get; }
}

/// <summary>
/// Entity event action to remove an entity component group
/// </summary>
[JsonConverter(typeof(ComponentGroupRemoveEntityEventActionJsonConverter))]
public class ComponentGroupRemoveEntityEventAction : IEntityEventAction
{
    /// <inheritdoc/>
    public string Name => "remove";

    /// <summary>
    /// Array of <see cref="EntityComponentGroup"/>s to remove.
    /// When empty or null, emits an empty <c>remove</c> object.
    /// </summary>
    public Identifier[] ComponentGroups = [];
    
    /// <inheritdoc/>
    internal void Write(JsonWriter writer)
    {
        JsonHelper json = new(writer);
        
        json.Object(Name, () =>
        {
            if (ComponentGroups is { Length: > 0 })
                json.Property("component_groups", ComponentGroups.Select(i => i.ToString()).ToArray());
        });
    }
}

/// <summary>
/// Entity event action to add an entity component group
/// </summary>
[JsonConverter(typeof(ComponentGroupAddEntityEventActionJsonConverter))]
public class ComponentGroupAddEntityEventAction : IEntityEventAction
{
    /// <inheritdoc/>
    public string Name => "add";

    /// <summary>
    /// Array of <see cref="EntityComponentGroup"/>s to add
    /// </summary>
    public required Identifier[] ComponentGroups;
    
    /// <inheritdoc/>
    internal void Write(JsonWriter writer)
    {
        JsonHelper json = new(writer);
        
        json.Object(Name, () =>
        {
            json.Property("component_groups", ComponentGroups.Select(i => i.ToString()).ToArray());
        });
    }
}

/// <summary>
/// Entity event action to drop an item from an inventory slot
/// </summary>
[JsonConverter(typeof(DropItemEntityEventActionJsonConverter))]
public class DropItemEntityEventAction : IEntityEventAction
{
    /// <inheritdoc/>
    public string Name => "drop_item";
    
    /// <summary>
    /// Inventory slot to drop an item from
    /// </summary>
    public required Enums.InventorySlot Slot; 
    
    /// <inheritdoc/>
    internal void Write(JsonWriter writer)
    {
        JsonHelper json = new(writer);
        
        json.Object(Name, () =>
        {
            json.Property("slot", Enums.InventorySlot_AsString(Slot));
        });
    }
}

/// <summary>
/// Entity event action to emit a particle
/// </summary>
[JsonConverter(typeof(EmitParticleEntityEventActionJsonConverter))]
public class EmitParticleEntityEventAction : IEntityEventAction
{
    /// <inheritdoc/>
    public string Name => "emit_particle";

    /// <summary>
    /// Particle ID to emit
    /// </summary>
    public required Identifier Particle;
    
    /// <inheritdoc/>
    internal void Write(JsonWriter writer)
    {
        JsonHelper json = new(writer);
        
        json.Object(Name, () =>
        {
            json.Property("particle", Particle.ToString());
        });
    }
}

/// <summary>
/// Entity event action to emit a vibration
/// </summary>
[JsonConverter(typeof(EmitVibrationEntityEventActionJsonConverter))]
public class EmitVibrationEntityEventAction : IEntityEventAction
{
    /// <inheritdoc/>
    public string Name => "emit_vibration";

    /// <summary>
    /// Enumeration of emittable vibration types
    /// </summary>
    public enum VibrationType
    {
        /// <summary>Equates to <c>shear</c></summary>
        Shear,
        /// <summary>Equates to <c>entity_act</c></summary>
        EntityAct,
        /// <summary>Equates to <c>entity_interact</c></summary>
        EntityInteract,
    }

    /// <summary>
    /// Type of vibration to emit
    /// </summary>
    public required VibrationType Type; 
    
    /// <inheritdoc/>
    internal void Write(JsonWriter writer)
    {
        JsonHelper json = new(writer);
        
        json.Property("emit_vibration", Enums.AsString(Type));
    }
}

/// <summary>
/// Chooses a list of entity event actions to execute from a weighted pool
/// </summary>
[JsonConverter(typeof(RandomizeEntityEventActionJsonConverter))]
public class RandomizeEntityEventAction : IEntityEventAction
{
    /// <inheritdoc/>
    public string Name => "randomize";

    /// <summary>
    /// Weighted pool of entity event actions
    /// </summary>
    /// <param name="Weight">Odds of choosing this array of <see cref="IEntityEventAction"/>s</param>
    /// <param name="Actions">Array of actions to execute</param>
    public record EventActionPool(float Weight, IEntityEventAction[] Actions);
    
    /// <summary>
    /// Array of weighted eventActions
    /// </summary>
    public required EventActionPool[] EventActions;
    
    /// <inheritdoc/>
    internal void Write(JsonWriter writer)
    {
        JsonHelper json = new(writer);
        
        json.Array(Name, () =>
        {
            foreach (EventActionPool p in EventActions) json.Object("", () =>
            {
                json.Property("weight", p.Weight);
                foreach (IEntityEventAction a in p.Actions)
                    json.Serialize(a);
            });
        });
    }
}

/// <summary>
/// Ordered execution sequence of entity event actions
/// </summary>
[JsonConverter(typeof(SequenceEntityEventActionJsonConverter))]
public class SequenceEntityEventAction : IEntityEventAction
{
    /// <inheritdoc/>
    public string Name => "sequence";
    
    /// <summary>
    /// Sequence to execute
    /// </summary>
    public required IEntityEventAction[] EventActions;
    
    /// <inheritdoc/>
    internal void Write(JsonWriter writer)
    {
        JsonHelper json = new(writer);
        
        json.Array(Name, () =>
        {
            foreach (IEntityEventAction a in EventActions) 
                json.Object("", () => json.Serialize(a));
        });
    }
}

/// <summary>
/// Triggers another entity event (string form or object with event/target).
/// </summary>
[JsonConverter(typeof(TriggerEntityEventActionJsonConverter))]
public class TriggerEntityEventAction : IEntityEventAction
{
    /// <inheritdoc/>
    public string Name => "trigger";

    /// <summary>
    /// Event identifier to trigger (e.g. <c>minecraft:spawn_adult</c>).
    /// </summary>
    public required string Event;

    /// <summary>
    /// Optional target. When set, emits <c>{ "event": "...", "target": "..." }</c> instead of a bare string.
    /// </summary>
    public Enums.Target? Target;

    /// <inheritdoc/>
    internal void Write(JsonWriter writer)
    {
        JsonHelper json = new(writer);

        if (Target is null)
        {
            json.Property(Name, Event);
            return;
        }

        json.Object(Name, () =>
        {
            json.Property("event", Event);
            json.Property("target", Enums.Target_AsString(Target.Value));
        });
    }
}

/// <summary>
/// Runs a command
/// </summary>
[JsonConverter(typeof(QueueCommandEntityEventActionJsonConverter))]
public class QueueCommandEntityEventAction : IEntityEventAction
{
    /// <inheritdoc/>
    public string Name => "queue_command";
    
    /// <summary>
    /// Commands to execute - excluding the <c>/</c> prefix
    /// </summary>
    public required string[] Commands;

    /// <summary>
    /// Who the command's instigator is
    /// </summary>
    public Enums.Target Target = Enums.Target.Self;
    
    /// <inheritdoc/>
    internal void Write(JsonWriter writer)
    {
        JsonHelper json = new(writer);
        
        json.Object(Name, () =>
        {
            json.Property("target", Enums.Target_AsString(Target));
            json.Property("command", Commands);
        });
    }
}