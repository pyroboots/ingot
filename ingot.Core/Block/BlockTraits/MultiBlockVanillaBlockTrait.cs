using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using Version = ingot.Core.Common.Version;

namespace ingot.Core.Block.BlockTraits;

internal class MultiBlockVanillaBlockTraitJsonConverter : JsonConverter<MultiBlockVanillaBlockTrait>
{
    public override void WriteJson(JsonWriter writer, MultiBlockVanillaBlockTrait? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        
        if (value.Parts is < 2 or > 4)
            throw new ArgumentOutOfRangeException(nameof(value.Parts), value.Parts, "Parts must be between 2 and 4 inclusive");
        if (value.Direction is not ("up" or "down"))
            throw new ArgumentException("Direction can only be \"up\" or \"down\"", nameof(value.Direction));

        JsonHelper json = new(writer);
        json.Object(value.Identifier, () =>
        {
            json.Property("enabled_states", value.EnabledStates);
            json.Property("parts", value.Parts);
            json.Property("direction", value.Direction);
        });
    }

    public override MultiBlockVanillaBlockTrait? ReadJson(JsonReader reader, Type objectType, MultiBlockVanillaBlockTrait? existingValue,
        bool hasExistingValue, JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Causes the block to be treated as a multi-block made up of multiple parts.
/// Requires format version <c>1.26.0</c> or later
/// </summary>
[JsonConverter(typeof(MultiBlockVanillaBlockTraitJsonConverter))]
public class MultiBlockVanillaBlockTrait : IVanillaBlockTrait
{
    /// <inheritdoc/>
    public Identifier Identifier => "minecraft:multi_block";

    /// <inheritdoc/>
    public Version MinimumFormatVersion => new("1.26.0");

    /// <inheritdoc/>
    public Identifier[] EnabledStates => [new("minecraft:multi_block_part")];

    /// <inheritdoc/>
    public ProvidedState[] ProvidedStates =>
    [
        new("minecraft:multi_block_part", [..Enumerable.Range(0, Parts)])
    ];

    /// <summary>
    /// Determines the direction in which parts of the multi-block are placed.
    /// May only be <c>up</c> or <c>down</c>
    /// </summary>
    public required string Direction { get; init; }

    /// <summary>
    /// Determines the number of blocks that make up the multi-block (2–4).
    /// Controls placement count and the range of <c>minecraft:multi_block_part</c> (0..Parts-1)
    /// </summary>
    public required int Parts { get; init; }
}