using ingot.Core.Common.Internal;
using BlockEntity = ingot.Core.Block.Block;

using Newtonsoft.Json;

namespace ingot.Core.Common.SharedConstructs;

/// <summary>
/// References a block type
/// </summary>
internal class BlockTypeDescriptorJsonConverter : JsonConverter<BlockTypeDescriptor>
{
    public override void WriteJson(JsonWriter writer, BlockTypeDescriptor? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);

        if (value.States is not null)
        {
            json.Object("", () =>
            {
                json.Property("name", value.Name);
                json.Object("states", () =>
                {
                    foreach (var state in value.States)
                        json.Property(state.Key, state.Value.Value);
                });
            });
        }
        else writer.WriteValue(value.Name);
    }

    public override BlockTypeDescriptor? ReadJson(JsonReader reader, Type objectType, BlockTypeDescriptor? existingValue,
        bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// Describes a block type, optionally with states
/// </summary>
[JsonConverter(typeof(BlockTypeDescriptorJsonConverter))]
public class BlockTypeDescriptor
{
    /// <summary>
    /// Identifier of the block
    /// </summary>
    public required Identifier Name;
    
    /// <summary>
    /// Required states to qualify this permutation
    /// </summary>
    public Dictionary<Identifier, Either<int, float, string, bool>>? States;

    /// <summary>
    /// <see cref="BlockTypeDescriptor"/> -> <see cref="string"/>
    /// </summary>
    public static implicit operator string(BlockTypeDescriptor descriptor) => descriptor.Name.ToString();
    /// <summary>
    /// <see cref="string"/> -> <see cref="BlockTypeDescriptor"/>
    /// </summary>
    public static implicit operator BlockTypeDescriptor(string str) => new() { Name = str };
    /// <summary>
    /// <see cref="BlockEntity"/> -> <see cref="BlockTypeDescriptor"/>
    /// </summary>
    public static implicit operator BlockTypeDescriptor(BlockEntity block) => new() { Name = block.Identifier };
}