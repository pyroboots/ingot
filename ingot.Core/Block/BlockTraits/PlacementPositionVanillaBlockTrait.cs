using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using Version = ingot.Core.Common.Version;

namespace ingot.Core.Block.BlockTraits;

internal class PlacementPositionVanillaBlockTraitJsonConverter : JsonConverter<PlacementPositionVanillaBlockTrait>
{
    private static readonly HashSet<string> ValidEnabledStates =
    [
        "minecraft:block_face",
        "minecraft:vertical_half",
    ];
    
    public override void WriteJson(JsonWriter writer, PlacementPositionVanillaBlockTrait? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        
        if (value.EnabledStates.Length == 0)
            throw new ArgumentException("EnabledStates must contain at least one state", nameof(value.EnabledStates));

        foreach (Identifier state in value.EnabledStates)
        {
            if (!ValidEnabledStates.Contains(state.ToString()))
            {
                throw new ArgumentException(
                    $"Invalid enabled state \"{state}\" for {value.Identifier}. " +
                    $"Valid: {string.Join(", ", ValidEnabledStates)}",
                    nameof(value.EnabledStates));
            }
        }

        JsonHelper json = new(writer);
        json.Object(value.Identifier, () =>
        {
            json.Property("enabled_states", value.EnabledStates);
        });
    }

    public override PlacementPositionVanillaBlockTrait? ReadJson(JsonReader reader, Type objectType,
        PlacementPositionVanillaBlockTrait? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Contains information about where the player placed the block.
/// Requires format version <c>1.20.20</c> or later
/// </summary>
[JsonConverter(typeof(PlacementPositionVanillaBlockTraitJsonConverter))]
public class PlacementPositionVanillaBlockTrait : IVanillaBlockTrait
{
    /// <inheritdoc/>
    public Identifier Identifier => "minecraft:placement_position";

    /// <inheritdoc/>
    public Version MinimumFormatVersion => new("1.20.20");

    /// <summary>
    /// Which placement-position states to enable.
    /// Valid values: <c>minecraft:block_face</c>, <c>minecraft:vertical_half</c>
    /// </summary>
    public Identifier[] EnabledStates { get; init; } =
    [
        new("minecraft:block_face"),
        new("minecraft:vertical_half"),
    ];

    /// <inheritdoc/>
    public ProvidedState[] ProvidedStates =>
    [
        new("minecraft:block_face", [..ProvidedState.CardinalDirectionValues, "up", "down"]),
        new("minecraft:vertical_half", ["bottom", "top"]),
    ];
}
