using ingot.Core;
using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using static ingot.Core.Common.Internal.JsonHelper;

using Formatting = Newtonsoft.Json.Formatting;

namespace ingot.Core.Behaviour.Loot;

/// <summary>
/// Represents a Minecraft loot table
/// </summary>
internal class LootTableJsonConverter : JsonConverter<LootTable>
{
public override void WriteJson(JsonWriter writer, LootTable? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonWriter? warnHolder = writer;
        CompilerState.Push(value.Identifier.ToString());

        if (value.Pools.Length == 0)
        {
            CompilerState.Warn(ref warnHolder, "loot table has no pools");
            CompilerState.Pop();
            writer.WriteStartObject();
            writer.WriteEndObject();
            return;
        }

        JsonHelper json = new(writer);

        writer.WriteStartObject();
        json.Array("pools", () =>
        {
            int c = 0;
            foreach (LootPool pool in value.Pools)
            {
                c++;
                json.Serialize(pool);
                CompilerState.Info($"({c}/{value.Pools.Length}) compiled loot pool");
            }
        });
        writer.WriteEndObject();

        CompilerState.Pop();
        
    }

    public override LootTable? ReadJson(JsonReader reader, Type objectType, LootTable? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// Implements a Minecraft loot table
/// </summary>
[JsonConverter(typeof(LootTableJsonConverter))]
public abstract class LootTable : IIdentifiable
{
    /// <inheritdoc/>
    public abstract Identifier Identifier { get; }

    /// <summary>
    /// Subfolder category for <see cref="LootTable"/>s
    /// </summary>
    public enum LootTableCategory
    {
        /// <summary>
        /// Place the compiled <see cref="LootTable"/> in <c>loot_tables/items</c>
        /// </summary>
        Items,
        /// <summary>
        /// Place the compiled <see cref="LootTable"/> in <c>loot_tables/blocks</c>
        /// </summary>
        Blocks,
        /// <summary>
        /// Place the compiled <see cref="LootTable"/> in <c>loot_tables/entities</c>
        /// </summary>
        Entities,
        /// <summary>
        /// Place the compiled <see cref="LootTable"/> in <c>loot_tables/</c>
        /// </summary>
        General,
    }
    /// <summary>
    /// Optional
    /// </summary>
    public virtual LootTableCategory Category => LootTableCategory.General;
    /// <summary>
    /// Pools rolled when this loot table is called
    /// </summary>
    public abstract LootPool[] Pools { get; }

    /// <inheritdoc/>
    public static string Compile(Type tType)
    {
        LootTable inst = (Activator.CreateInstance(tType) as LootTable)!;
        return CompileFromInstance(inst);
    }

    /// <inheritdoc/>
    public static string Compile<TConcreteType>() where TConcreteType : LootTable, new() => Compile(typeof(TConcreteType));

    /// <inheritdoc/>
        public static string CompileFromInstance(LootTable value) => JsonHelper.CompileToString(value);


    private readonly Dictionary<LootTableCategory, string> _subdir = new()
    {
        [LootTableCategory.Items] = "items",
        [LootTableCategory.Blocks] = "blocks",
        [LootTableCategory.Entities] = "entities",
        [LootTableCategory.General] = "",
    };
    /// <summary>
    /// Relative directory of the <see cref="LootTable"/> to the root of the <see cref="Pack"/>
    /// </summary>
    public string Reference => Path.Combine("loot_tables", _subdir[Category]);
    /// <summary>
    /// Relative file path used by <c>minecraft:loot</c> components (e.g. <c>loot_tables/blocks/my_block.json</c>)
    /// </summary>
    public string RelativePath => Path.Combine(Reference, $"{Identifier.Name}.json");

    private static JsonWriter? _dummyWriter;
}