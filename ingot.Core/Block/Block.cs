using ingot.Core.Behaviour.Block;
using ingot.Core.Behaviour.Loot;
using ingot.Core.Block.BlockTraits;
using ingot.Core.Common;
using ingot.Core.Common.Internal;
using ingot.Core.Resource.Referencers;
using ingot.Core.TraitSystem;
using ingot.Core.TraitSystem.Traits;
using Newtonsoft.Json;
using Formatting = Newtonsoft.Json.Formatting;
using Version = ingot.Core.Common.Version;

namespace ingot.Core.Block;

internal class BlockJsonConverter : JsonConverter<Block>
{
    public override void WriteJson(JsonWriter writer, Block? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        
        Type tType = value.GetType();
        CompilerState.Push(value.Identifier.ToString());
        JsonHelper json = new(writer);

        writer.WriteStartObject();

        json.Property("format_version", value.FormatVersion.ToString());
        json.Object("minecraft:block", () =>
        {
            json.Object("description", () =>
            {
                json.Property("identifier", value.Identifier);

                if (value.Category != Enums.CatalogueCategory.None)
                {
                    json.Object("menu_category", () =>
                    {
                        if (value.Group?.Length > 256)
                            throw new ArgumentException($"block catalogue group ({value.Group}) exceeds 256 char limit");

                        json.Property("group", value.Group);
                        string categoryName = Enum.GetName(typeof(Enums.CatalogueCategory), value.Category)!.ToLower();
                        json.Property("category", categoryName);
                    });
                }

                if (value.BlockTraits.Length > 0)
                {
                    json.Object("traits", () =>
                    {
                        foreach (IVanillaBlockTrait trait in value.BlockTraits)
                        {
                            if (value.FormatVersion < trait.MinimumFormatVersion)
                            {
                                throw new ArgumentException(
                                    $"{trait.Identifier} requires minimum format version {trait.MinimumFormatVersion}, " +
                                    $"but {tType.Name} has {value.FormatVersion}");
                            }

                            serializer.Serialize(writer, trait);
                        }
                    });
                }

                if (value.States.Count > 0)
                {
                    json.Object("states", () =>
                    {
                        foreach (var kvp in value.States)
                        {
                            int length = kvp.Value.Length;
                            if (length > 16)
                                throw new ArgumentException(
                                    $"block state {kvp.Key} has more than 16 possible permutations");
                            json.Property(kvp.Key, kvp.Value);
                        }
                    });
                }
            });

            if (value.Permutations.Length > 0)
            {
                json.Array("permutations", () =>
                {
                    CompilerState.Info("compiling block permutations...");
                    int c = 0;
                    foreach (BlockPermutation p in value.Permutations)
                    {
                        c++;
                        BlockPermutation.CompileFromInstance(p, ref writer);
                        CompilerState.Info($"({c}/{value.Permutations.Length}) compiled block permutation {p.GetType().Name}");
                    }
                    CompilerState.Info("compiled block permutations");
                });
            }

            json.Object("components", () =>
            {
                json.Property("minecraft:tags", value.Tags);

                json.Property("minecraft:display_name", value.DisplayName);
                json.Property("minecraft:friction", value.Friction);
                json.Property("minecraft:light_emission", value.LightEmission);
                json.Property("minecraft:light_dampening", value.LightDampening);
                json.Property("minecraft:replaceable", value.Replaceable);
                json.Property("minecraft:geometry", value.Geometry);

                // touch lazily constructed references so they register with the pack
                if (value.Loot is not null)
                {
                    if (CompilerState.CurrentPack is not null
                        && CompilerState.CurrentPack.LootTables.All(t => t.GetType() != value.Loot!.GetType()))
                        CompilerState.CurrentPack.AddLootTable(value.Loot.GetType());
                    json.Property("minecraft:loot", value.Loot.RelativePath);
                }
                _ = value.Recipe;

                writer.WritePropertyName("minecraft:material_instances");
                serializer.Serialize(writer, value.MaterialInstances);

                JsonWriter? warnWriter = writer;
                TextureAutoRegistration.RegisterMaterialInstances(value.MaterialInstances, ref warnWriter);

                if (value.BlockEvents is { HasEvents: true } blockEvents)
                {
                    if (CompilerState.CurrentPack is null)
                        CompilerState.Warn(ref warnWriter, "block events require pack compilation to generate scripts");
                    else
                    {
                        string componentName = blockEvents.GetJsonComponentName(value.Identifier);
                        json.Object(componentName, () => { });
                        CompilerState.Info($"block event component {componentName}");
                    }
                }

                ITraitable.CompileTraits(value, writer, TraitSystem.TraitSystem.TraitType.Block);
            });
        });

        writer.WriteEndObject();

        CompilerState.Pop();
    }

    public override Block? ReadJson(JsonReader reader, Type objectType, Block? existingValue, bool hasExistingValue,
        JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Implements basic properties of a block
/// </summary>
[JsonConverter(typeof(BlockJsonConverter))]
public abstract class Block : IIdentifiable, ITraitable
{
    /// <summary>
    /// Block identifier used in the game
    /// </summary>
    public abstract Identifier Identifier { get; }
    /// <summary>
    /// Block JSON format version. Defaults to <c>1.21.90</c> so custom components
    /// can be declared as direct entries under <c>components</c> (Custom Components V2).
    /// </summary>
    public virtual Version FormatVersion => new("1.21.90");

    /// <summary>
    /// Dictionary of possible block states. Valid state types are: <see cref="int"/>[], <see cref="float"/>[], <see cref="bool"/>[], <see cref="string"/>[], 
    /// </summary>
    public virtual Dictionary<Identifier, object[]> States => new();
    /// <summary>
    /// List of possible block permutations
    /// </summary>
    public virtual BlockPermutation[] Permutations => [];
    /// <summary>
    /// Array of block tags that can enable / expand vanilla functionality
    /// </summary>
    public virtual string[] Tags => [];

    /// <summary>
    /// Which section of the creative inventory the block appears in
    /// </summary>
    public virtual Enums.CatalogueCategory Category => Enums.CatalogueCategory.Items;
    /// <summary>
    /// Which item group of <see cref="Category"/> the block appears in
    /// </summary>
    public virtual string? Group => null;

    /// <summary>
    /// Shortcut for the <c>minecraft:display_name</c> component
    /// </summary>
    public virtual string? DisplayName => null;
    /// <summary>
    /// Localized name written to <c>texts/en_US.lang</c>. Defaults to <see cref="DisplayName"/>.
    /// </summary>
    public virtual string? LangName => DisplayName;
    /// <summary>
    /// Shortcut for the <c>minecraft:geometry</c> component
    /// </summary>
    public virtual string? Geometry => "minecraft:geometry.full_block";
    /// <summary>
    /// Texture key written to <c>blocks.json</c> in the resource pack
    /// </summary>
    public virtual string? ResourceTexture => null;
    /// <summary>
    /// Sound identifier written to <c>blocks.json</c> in the resource pack
    /// </summary>
    public virtual string? Sound => null;
    /// <summary>
    /// Shortcut for the <c>minecraft:friction</c> component
    /// </summary>
    public virtual float? Friction => null;
    /// <summary>
    /// Shortcut for the <c>minecraft:light_dampening</c> component
    /// </summary>
    public virtual int? LightDampening => null;
    /// <summary>
    /// Shortcut for the <c>minecraft:light_emission</c> component
    /// </summary>
    public virtual int? LightEmission => null;
    /// <summary>
    /// Shortcut for the <c>minecraft:replaceable</c> component
    /// </summary>
    public virtual bool? Replaceable => null;
    /// <summary>
    /// Shortcut for the <c>minecraft:loot</c> component
    /// </summary>
    public virtual LootTable? Loot => null;
    /// <summary>
    /// Texture and materials for the <see cref="Block"/>. Shortcut for the <c>minecraft:material_instances</c> component
    /// </summary>
    public abstract MaterialInstances MaterialInstances { get; }

    /// <summary>
    /// Script API event bindings for the block
    /// </summary>
    public virtual BlockEvents? BlockEvents => null;
    
    /// <inheritdoc/>
    public virtual Trait[] DynamicTraits => [];
    
    /// <inheritdoc/>
    public virtual Dictionary<Identifier, object> Singles => new();

    /// <summary>
    /// Recipe used to craft this block
    /// </summary>
    public virtual RecipeReference? Recipe => null;

    /// <summary>
    /// Vanilla description traits under <c>minecraft:block/description/traits</c>
    /// (placement direction/position, connection, multi-block, etc.).
    /// Not to be confused with component traits (<see cref="IBlockTrait"/>).
    /// </summary>
    public virtual IVanillaBlockTrait[] BlockTraits => [];

    /// <summary>
    /// Compiles <paramref name="tType"/> to JSON.
    /// </summary>
    public static string Compile(Type tType)
    {
        Block inst = (Block)Activator.CreateInstance(tType)!;
        return CompileFromInstance(inst);
    }

    /// <summary>
    /// Compiles <typeparamref name="TConcreteType"/> to JSON.
    /// </summary>
    public static string Compile<TConcreteType>() where TConcreteType : Block, new() => Compile(typeof(TConcreteType));

    /// <summary>
    /// Compiles a pre-constructed <see cref="Block"/> to JSON.
    /// </summary>
    public static string CompileFromInstance(Block inst) => JsonHelper.CompileToString(inst);
}