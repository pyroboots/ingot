using ingot.Core.Behaviour.Entity;
using ingot.Core.Behaviour.Item;
using ingot.Core.Behaviour.Loot;
using BlockEntity = ingot.Core.Block.Block;
using ingot.Core.Behaviour.Recipe;
using ingot.Core.Resource;

using Version = ingot.Core.Common.Version;

namespace ingot.Core;

/// <summary>
/// Declarative description of a pack
/// </summary>
/// <remarks>
/// Implement this interface to describe content declaratively, then use <see cref="GetPack{T}"/>
/// to materialise a <see cref="Pack"/> for compilation.
/// </remarks>
public interface IPack
{
    /// <summary>
    /// Behaviour side UUID
    /// </summary>
    string Uuid { get; }

    /// <summary>
    /// Resource side UUID
    /// </summary>
    string ResourceUuid { get; }

    /// <summary>
    /// Whether the two sides reference each other in their manifests
    /// </summary>
    bool LinkPacks => true;

    /// <summary>
    /// Name shown in Minecraft
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Short pack description
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Pack authors
    /// </summary>
    string[] Authors => [];

    /// <summary>
    /// Pack icon path
    /// </summary>
    string? PackIcon => null;

    /// <summary>
    /// Pack version
    /// </summary>
    Version PackVersion => new(1, 0, 0);

    /// <summary>
    /// Minimum game version required to run the pack
    /// </summary>
    Version MinEngineVersion => new(1, 21, 90);

    /// <summary>
    /// Items declared by this pack
    /// </summary>
    Item[] Items => [];

    /// <summary>
    /// Blocks declared by this pack
    /// </summary>
    BlockEntity[] Blocks => [];

    /// <summary>
    /// Entities declared by this pack
    /// </summary>
    Entity[] Entities => [];

    /// <summary>
    /// Recipes declared by this pack
    /// </summary>
    IRecipe[] Recipes => [];

    /// <summary>
    /// Loot tables declared by this pack
    /// </summary>
    LootTable[] LootTables => [];

    /// <summary>
    /// Client block definitions declared by this pack
    /// </summary>
    ClientBiomeDefinitions ClientBiomeDefinitions => new();

    /// <summary>
    /// Client biome definitions declared by this pack
    /// </summary>
    ClientBlockDefinitions ClientBlockDefinitions => new();

    /// <summary>
    /// Splash texts declared by this pack
    /// </summary>
    SplashTexts SplashTexts => new();

    /// <summary>
    /// Materialises a <see cref="Pack"/> from a declarative implementation
    /// </summary>
    /// <typeparam name="TPack">Declarative pack type</typeparam>
    static Pack GetPack<TPack>() where TPack : IPack, new()
    {
        TPack declaration = new();
        Pack pack = Pack.Create(declaration.Uuid, declaration.Name, declaration.Description, declaration.ResourceUuid);
        pack.Authors = declaration.Authors;
        pack.PackIcon = declaration.PackIcon;
        pack.PackVersion = declaration.PackVersion;
        pack.MinEngineVersion = declaration.MinEngineVersion;
        pack.LinkPacks = declaration.LinkPacks;

        foreach (Item item in declaration.Items)
            pack.AddItem(item);
        foreach (BlockEntity block in declaration.Blocks)
            pack.AddBlock(block);
        foreach (Entity entity in declaration.Entities)
            pack.AddEntity(entity);
        foreach (IRecipe recipe in declaration.Recipes)
            pack.AddRecipe(recipe);
        foreach (LootTable table in declaration.LootTables)
            pack.AddLootTable(table);

        Merge(pack.ClientBiomeDefinitions, declaration.ClientBiomeDefinitions);
        Merge(pack.ClientBlockDefinitions, declaration.ClientBlockDefinitions);
        pack.Splashes.Splashes.AddRange(declaration.SplashTexts.Splashes);

        return pack;
    }

    private static void Merge(ClientBlockDefinitions target, ClientBlockDefinitions source)
    {
        foreach (ClientBlockDefinitions.ClientBlockDefinition definition in source.Blocks)
            target.Add(definition);
    }

    private static void Merge(ClientBiomeDefinitions target, ClientBiomeDefinitions source)
    {
        foreach (ClientBiomeDefinitions.ClientBiomeDefinition definition in source.Biomes)
            target.Add(definition);
    }

    /// <summary>
    /// Compiles a declarative pack into an mcaddon
    /// </summary>
    /// <typeparam name="TPack">Declarative pack type</typeparam>
    /// <param name="outputPath">Output path</param>
    /// <param name="verbose">Whether to print info logs</param>
    static void CompileMcaddon<TPack>(string outputPath, bool verbose = true) where TPack : IPack, new() =>
        GetPack<TPack>().CompileMcaddon(outputPath, verbose);

    /// <summary>
    /// Compiles a declarative pack into com.mojang
    /// </summary>
    /// <typeparam name="TPack">Declarative pack type</typeparam>
    /// <param name="mojangPath">com.mojang path</param>
    /// <param name="verbose">Whether to print info logs</param>
    static void CompileComMojang<TPack>(string mojangPath, bool verbose = true) where TPack : IPack, new() =>
        GetPack<TPack>().CompileComMojang(mojangPath, verbose);
}
