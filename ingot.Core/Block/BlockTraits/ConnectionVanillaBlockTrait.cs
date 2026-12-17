using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using Version = ingot.Core.Common.Version;

namespace ingot.Core.Block.BlockTraits;

internal class ConnectionVanillaBlockTraitJsonConverter : JsonConverter<ConnectionVanillaBlockTrait>
{
    public override void WriteJson(JsonWriter writer, ConnectionVanillaBlockTrait? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        
        JsonHelper json = new(writer);
        json.Object(value.Identifier, () => json.Property("enabled_states", value.EnabledStates));
    }

    public override ConnectionVanillaBlockTrait? ReadJson(JsonReader reader, Type objectType, ConnectionVanillaBlockTrait? existingValue,
        bool hasExistingValue, JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Allows for fence-like connection permutations by updating cardinal connection states based on adjacent blocks.
/// Requires format version <c>1.26.0</c> or later
/// </summary>
[JsonConverter(typeof(ConnectionVanillaBlockTraitJsonConverter))]
public class ConnectionVanillaBlockTrait : IVanillaBlockTrait
{
    /// <inheritdoc/>
    public Identifier Identifier => "minecraft:connection";

    /// <inheritdoc/>
    public Version MinimumFormatVersion => new("1.26.0");

    /// <inheritdoc/>
    public Identifier[] EnabledStates => [new("minecraft:cardinal_connections")];

    /// <inheritdoc/>
    public ProvidedState[] ProvidedStates =>
    [
        new("minecraft:connection_north", ProvidedState.BooleanValues),
        new("minecraft:connection_south", ProvidedState.BooleanValues),
        new("minecraft:connection_west", ProvidedState.BooleanValues),
        new("minecraft:connection_east", ProvidedState.BooleanValues),
    ];
}
