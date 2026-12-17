using ingot.Core.Common.Internal;
using System.Reflection;

using ingot.Core.Behaviour.Entity;
using ingot.Core.Behaviour.Item;
using ingot.Core.Behaviour.Loot;
using ingot.Core.Behaviour.Recipe;
using ingot.Core.Common;
using ingot.Core.Compiling;
using ingot.Core.Resource;
using ingot.Core.Scripting;
using ingot.Core.TraitSystem;

using BlockEntity = ingot.Core.Block.Block;

using Newtonsoft.Json;

using Version = ingot.Core.Common.Version;

namespace ingot.Core;

/// <summary>
/// One pack containing every behaviour and resource asset
/// </summary>
/// <remarks>
/// There are no separate behaviour or resource pack objects. Content is registered here and
/// the compiler routes each file to the correct side of the output.
/// </remarks>
public sealed class Pack : IPack
{
    /// <inheritdoc/>
    public string Name { get; set; } = "";
    /// <inheritdoc/>
    public string Description { get; set; } = "";
    /// <inheritdoc/>
    public string Uuid { get; set; } = "";
    /// <inheritdoc/>
    public string ResourceUuid { get; set; } = "";
    /// <inheritdoc/>
    public string[] Authors { get; set; } = [];
    /// <inheritdoc/>
    public string? PackIcon { get; set; }
    /// <inheritdoc/>
    public Version PackVersion { get; set; } = new(1, 0, 0);
    /// <inheritdoc/>
    public Version MinEngineVersion { get; set; } = new(1, 21, 90);
    /// <inheritdoc/>
    public bool LinkPacks { get; set; } = true;

    /// <summary>
    /// Whether scripts are initialised in the manifest
    /// </summary>
    public bool ScriptsEnabled { get; set; }
    /// <summary>
    /// Path of the generated script entry point
    /// </summary>
    public string ScriptEntry { get; set; } = "scripts/main.js";
    /// <summary>
    /// Script API modules written to the manifest
    /// </summary>
    public Dictionary<string, Version> ScriptApiModules { get; set; } = new()
    {
        ["@minecraft/server"] = new(2, 8, 0),
    };
    /// <summary>
    /// Optional body of the generated script entry point
    /// </summary>
    public ScriptHandler? ScriptEntryBody { get; set; }

    internal ScriptRegistry ScriptRegistry { get; } = new();
    internal bool RequiresScriptModule { get; set; }
    internal IReadOnlyList<ScriptServiceRegistration> Services => _services;
    internal IReadOnlyList<ScriptEventRegistration> ScriptEvents => _scriptEvents;
    private readonly List<ScriptServiceRegistration> _services = new();
    private readonly List<ScriptEventRegistration> _scriptEvents = new();

    /// <summary>
    /// Blocks registered on the pack
    /// </summary>
    public List<BlockEntity> Blocks { get; } = new();
    /// <summary>
    /// Items registered on the pack
    /// </summary>
    public List<Item> Items { get; } = new();
    /// <summary>
    /// Entities registered on the pack
    /// </summary>
    public List<Entity> Entities { get; } = new();
    /// <summary>
    /// Recipes registered on the pack
    /// </summary>
    public List<IRecipe> Recipes { get; } = new();
    /// <summary>
    /// Loot tables registered on the pack
    /// </summary>
    public List<LootTable> LootTables { get; } = new();

    /// <summary>
    /// Client entities registered on the pack
    /// </summary>
    public List<ClientEntity> ClientEntities { get; } = new();
    /// <summary>
    /// Render controllers registered on the pack
    /// </summary>
    public List<RenderController> RenderControllers { get; } = new();
    internal HashSet<string> RegisteredRenderControllerIds { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Texture atlas and texture registrations
    /// </summary>
    public TextureManager Textures { get; }
    /// <summary>
    /// Geometry registrations
    /// </summary>
    public GeometryManager Models { get; } = new();
    /// <summary>
    /// Animation registrations
    /// </summary>
    public AnimationManager Animations { get; } = new();
    /// <summary>
    /// Particle registrations
    /// </summary>
    public ParticleManager Particles { get; } = new();
    /// <summary>
    /// UI registrations
    /// </summary>
    public UiManager Ui { get; } = new();
    /// <summary>
    /// Sound definition registrations
    /// </summary>
    public SoundDefinitions SoundDefinitions { get; } = new();
    /// <summary>
    /// Game event sound bindings
    /// </summary>
    public GameEventSoundBindings GameEventSounds { get; } = new();
    /// <summary>
    /// Language file registrations
    /// </summary>
    public LanguageDefinitions Texts { get; } = new();
    /// <summary>
    /// Splash text definitions
    /// </summary>
    public SplashTexts Splashes { get; } = new();
    /// <summary>
    /// Client block definitions written to blocks.json
    /// </summary>
    public ClientBlockDefinitions ClientBlockDefinitions { get; } = new();
    /// <summary>
    /// Client biome definitions written to biomes_client.json
    /// </summary>
    public ClientBiomeDefinitions ClientBiomeDefinitions { get; } = new();

    /// <summary>
    /// Extra files copied into the behaviour side
    /// </summary>
    public ExtraFileManager BehaviourFiles { get; } = new();
    /// <summary>
    /// Extra files copied into the resource side
    /// </summary>
    public ExtraFileManager ResourceFiles { get; } = new();

    /// <summary>
    /// Registered sound definition identifiers
    /// </summary>
    public IEnumerable<string> SoundDefinitionIds => SoundDefinitions.Definitions.Select(d => d.Identifier);
    /// <summary>
    /// Registered particle identifiers
    /// </summary>
    public IEnumerable<string> ParticleIds => Particles.Identifiers;
    /// <summary>
    /// Registered particle texture keys
    /// </summary>
    public IEnumerable<string> ParticleTextureKeys => Textures.ParticleTextureKeys;
    /// <summary>
    /// Registered ui identifiers
    /// </summary>
    public IEnumerable<string> UiIds => Ui.Names;
    /// <summary>
    /// Registered ui texture keys
    /// </summary>
    public IEnumerable<string> UiTextureKeys => Textures.UiTextureKeys;

    /// <summary>
    /// Functions by identifier
    /// </summary>
    public Dictionary<string, string> Functions { get; } = new();
    /// <summary>
    /// Functions run every tick
    /// </summary>
    public List<string> TickFunctions { get; } = new();

    /// <summary>
    /// Creates an empty pack
    /// </summary>
    public Pack()
    {
        Textures = new TextureManager(this);
    }

    /// <summary>
    /// Creates a pack with linked behaviour and resource metadata
    /// </summary>
    /// <param name="behaviourUuid">Behaviour side UUID</param>
    /// <param name="name">Pack name shown in Minecraft</param>
    /// <param name="description">Short pack description</param>
    /// <param name="resourceUuid">Resource side UUID, generated when omitted</param>
    public static Pack Create(string behaviourUuid, string name, string description, string? resourceUuid = null) => new()
    {
        Uuid = behaviourUuid,
        ResourceUuid = resourceUuid ?? Guid.NewGuid().ToString(),
        Name = name,
        Description = description,
        LinkPacks = true,
    };

    /// <summary>
    /// Adds a block type
    /// </summary>
    /// <typeparam name="TBlock">Block type to add</typeparam>
    public Pack AddBlock<TBlock>() where TBlock : BlockEntity, new() => AddBlock(typeof(TBlock));

    /// <summary>
    /// Adds a block type
    /// </summary>
    /// <param name="type">Block type to add</param>
    public Pack AddBlock(Type type)
    {
        Blocks.Add((BlockEntity)Activator.CreateInstance(type)!);
        return this;
    }

    /// <summary>
    /// Adds a preconstructed block
    /// </summary>
    /// <param name="block">Block instance to add</param>
    public Pack AddBlock(BlockEntity block)
    {
        Blocks.Add(block);
        return this;
    }

    /// <summary>
    /// Adds an item type
    /// </summary>
    /// <typeparam name="TItem">Item type to add</typeparam>
    public Pack AddItem<TItem>() where TItem : Item, new() => AddItem(typeof(TItem));

    /// <summary>
    /// Adds an item type
    /// </summary>
    /// <param name="type">Item type to add</param>
    public Pack AddItem(Type type)
    {
        Items.Add((Item)Activator.CreateInstance(type)!);
        return this;
    }

    /// <summary>
    /// Adds a preconstructed item
    /// </summary>
    /// <param name="item">Item instance to add</param>
    public Pack AddItem(Item item)
    {
        Items.Add(item);
        return this;
    }

    /// <summary>
    /// Adds an entity type and optionally discovers its client side
    /// </summary>
    /// <typeparam name="TEntity">Entity type to add</typeparam>
    /// <param name="discoverClient">Whether to discover client entity and render controllers</param>
    public Pack AddEntity<TEntity>(bool discoverClient = true) where TEntity : Entity, new() =>
        AddEntity(typeof(TEntity), discoverClient);

    /// <summary>
    /// Adds an entity type and optionally discovers its client side
    /// </summary>
    /// <param name="type">Entity type to add</param>
    /// <param name="discoverClient">Whether to discover client entity and render controllers</param>
    public Pack AddEntity(Type type, bool discoverClient = true)
    {
        Entity inst = (Entity)Activator.CreateInstance(type)!;
        Entities.Add(inst);
        if (discoverClient)
            DiscoverClientSide(type, inst);
        return this;
    }

    /// <summary>
    /// Adds a preconstructed entity
    /// </summary>
    /// <param name="entity">Entity instance to add</param>
    public Pack AddEntity(Entity entity)
    {
        Entities.Add(entity);
        return this;
    }

    private void DiscoverClientSide(Type type, Entity instance)
    {
        Type? clientType = instance.ClientEntityType;
        if (clientType is null)
        {
            Type? nested = type.GetNestedType("Client", BindingFlags.Public | BindingFlags.NonPublic);
            if (nested is not null && typeof(ClientEntity).IsAssignableFrom(nested))
                clientType = nested;
        }

        if (clientType is not null && !clientType.IsAbstract && typeof(ClientEntity).IsAssignableFrom(clientType))
            AddClientEntity(clientType);

        foreach (Type nested in type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (typeof(RenderController).IsAssignableFrom(nested) && !nested.IsAbstract)
                AddRenderController(nested);
        }
    }

    /// <summary>
    /// Adds a recipe type
    /// </summary>
    /// <typeparam name="TRecipe">Recipe type to add</typeparam>
    public Pack AddRecipe<TRecipe>() where TRecipe : IRecipe, new() => AddRecipe(typeof(TRecipe));

    /// <summary>
    /// Adds a recipe type
    /// </summary>
    /// <param name="type">Recipe type to add</param>
    public Pack AddRecipe(Type type)
    {
        Recipes.Add((IRecipe)Activator.CreateInstance(type)!);
        return this;
    }

    /// <summary>
    /// Adds a preconstructed recipe
    /// </summary>
    /// <param name="recipe">Recipe instance to add</param>
    public Pack AddRecipe(IRecipe recipe)
    {
        Recipes.Add(recipe);
        return this;
    }

    /// <summary>
    /// Adds a loot table type, skipping duplicates of the same type
    /// </summary>
    /// <typeparam name="TLootTable">Loot table type to add</typeparam>
    public Pack AddLootTable<TLootTable>() where TLootTable : LootTable, new() => AddLootTable(typeof(TLootTable));

    /// <summary>
    /// Adds a loot table type, skipping duplicates of the same type
    /// </summary>
    /// <param name="type">Loot table type to add</param>
    public Pack AddLootTable(Type type)
    {
        if (LootTables.Any(t => t.GetType() == type))
            return this;

        LootTables.Add((LootTable)Activator.CreateInstance(type)!);
        return this;
    }

    /// <summary>
    /// Adds a preconstructed loot table
    /// </summary>
    /// <param name="table">Loot table instance to add</param>
    public Pack AddLootTable(LootTable table)
    {
        LootTables.Add(table);
        return this;
    }

    /// <summary>
    /// Adds a client entity type
    /// </summary>
    /// <typeparam name="TClientEntity">Client entity type to add</typeparam>
    public Pack AddClientEntity<TClientEntity>() where TClientEntity : ClientEntity, new() => AddClientEntity(typeof(TClientEntity));

    /// <summary>
    /// Adds a client entity type
    /// </summary>
    /// <param name="type">Client entity type to add</param>
    public Pack AddClientEntity(Type type)
    {
        ClientEntities.Add((ClientEntity)Activator.CreateInstance(type)!);
        return this;
    }

    /// <summary>
    /// Adds a render controller type
    /// </summary>
    /// <typeparam name="TController">Render controller type to add</typeparam>
    public Pack AddRenderController<TController>() where TController : RenderController, new() => AddRenderController(typeof(TController));

    /// <summary>
    /// Adds a render controller type
    /// </summary>
    /// <param name="type">Render controller type to add</param>
    public Pack AddRenderController(Type type)
    {
        RenderController inst = (RenderController)Activator.CreateInstance(type)!;
        RenderControllers.Add(inst);
        RegisteredRenderControllerIds.Add(inst.ControllerId);
        return this;
    }

    /// <summary>
    /// Adds a preconstructed render controller
    /// </summary>
    /// <param name="controller">Render controller instance to add</param>
    public Pack AddRenderController(RenderController controller)
    {
        RenderControllers.Add(controller);
        RegisteredRenderControllerIds.Add(controller.ControllerId);
        return this;
    }

    /// <summary>
    /// Registers a block texture
    /// </summary>
    /// <param name="key">Texture key</param>
    /// <param name="path">Source png path</param>
    /// <param name="rpName">Optional atlas name override</param>
    public Pack AddBlockTexture(string key, string path, string? rpName = null)
    {
        Textures.AddBlockTexture(key, path, rpName);
        return this;
    }

    /// <summary>
    /// Registers an item texture
    /// </summary>
    /// <param name="key">Texture key</param>
    /// <param name="path">Source png path</param>
    /// <param name="rpName">Optional atlas name override</param>
    public Pack AddItemTexture(string key, string path, string? rpName = null)
    {
        Textures.AddItemTexture(key, path, rpName);
        return this;
    }

    /// <summary>
    /// Registers an entity texture
    /// </summary>
    /// <param name="key">Texture key</param>
    /// <param name="path">Source png path</param>
    /// <param name="rpName">Optional atlas name override</param>
    public Pack AddEntityTexture(string key, string path, string? rpName = null)
    {
        Textures.AddEntityTexture(key, path, rpName);
        return this;
    }

    /// <summary>
    /// Registers a block geometry
    /// </summary>
    /// <param name="identifier">Geometry identifier</param>
    /// <param name="path">Source geo json path</param>
    /// <param name="rpName">Optional output name override</param>
    public Pack AddGeometry(string identifier, string path, string? rpName = null)
    {
        Models.Add(identifier, path, rpName);
        return this;
    }

    /// <summary>
    /// Registers an entity geometry
    /// </summary>
    /// <param name="identifier">Geometry identifier</param>
    /// <param name="path">Source geo json path</param>
    /// <param name="rpName">Optional output name override</param>
    public Pack AddEntityGeometry(string identifier, string path, string? rpName = null)
    {
        Models.AddEntity(identifier, path, rpName);
        return this;
    }

    /// <summary>
    /// Registers an animation file
    /// </summary>
    /// <param name="identifier">Animation identifier</param>
    /// <param name="path">Source json path</param>
    public Pack AddAnimation(string identifier, string path)
    {
        Animations.Add(path, identifier);
        return this;
    }

    /// <summary>
    /// Registers a particle
    /// </summary>
    /// <param name="identifier">Particle identifier</param>
    /// <param name="path">Source json path</param>
    public Pack AddParticle(string identifier, string path, string? rpName = null)
    {
        Particles.Add(identifier, path, rpName);
        return this;
    }

    /// <summary>
    /// Registers a particle texture
    /// </summary>
    /// <param name="key">Texture key</param>
    /// <param name="path">Source png path</param>
    public Pack AddParticleTexture(string key, string path)
    {
        Textures.AddParticleTexture(key, path);
        return this;
    }

    /// <summary>
    /// Registers a ui definition
    /// </summary>
    /// <param name="identifier">Ui identifier</param>
    /// <param name="path">Source json path</param>
    public Pack AddUi(string sourceJsonPath, string? rpName = null, bool? includeInUiDefs = null)
    {
        Ui.Add(sourceJsonPath, rpName, includeInUiDefs);
        return this;
    }

    /// <summary>
    /// Registers a ui texture
    /// </summary>
    /// <param name="key">Texture key</param>
    /// <param name="path">Source png path</param>
    public Pack AddUiTexture(string key, string path)
    {
        Textures.AddUiTexture(key, path);
        return this;
    }

    /// <summary>
    /// Registers a sound definition
    /// </summary>
    /// <param name="definition">Sound definition to add</param>
    public Pack RegisterSoundDefinition(SoundDefinitions.SoundDefinition definition)
    {
        SoundDefinitions.Add(definition);
        return this;
    }

    /// <summary>
    /// Registers a sound definition from its sound files
    /// </summary>
    /// <param name="soundId">Sound event id</param>
    /// <param name="sounds">Sound file entries</param>
    /// <param name="category">Volume slider category</param>
    /// <param name="maxDistance">Distance beyond which the sound cannot be heard</param>
    /// <param name="minDistance">Distance at which attenuation begins</param>
    public Pack RegisterSoundDefinition(
        string soundId,
        SoundDefinitions.SoundDefinition.Sound[] sounds,
        SoundDefinitions.SoundDefinition.SoundDefinitionCategory category =
            SoundDefinitions.SoundDefinition.SoundDefinitionCategory.Neutral,
        float? maxDistance = null,
        float? minDistance = null)
    {
        SoundDefinitions.Add(soundId, sounds, category, maxDistance, minDistance);
        return this;
    }

    /// <summary>
    /// Adds a resource side file
    /// </summary>
    /// <param name="sourcePath">Source file path</param>
    /// <param name="relativePath">Destination path relative to the pack</param>
    public Pack AddResourceFile(string sourcePath, string relativePath)
    {
        ResourceFiles.Add(sourcePath, relativePath);
        return this;
    }

    /// <summary>
    /// Adds every file under a directory to the resource side
    /// </summary>
    /// <param name="root">Source directory</param>
    /// <param name="relativeRoot">Destination prefix</param>
    public Pack AddResourceTree(string root, string relativeRoot = "")
    {
        ResourceFiles.AddTree(root, relativeRoot);
        return this;
    }

    /// <summary>
    /// Adds a behaviour side file
    /// </summary>
    /// <param name="sourcePath">Source file path</param>
    /// <param name="relativePath">Destination path relative to the pack</param>
    public Pack AddBehaviourFile(string sourcePath, string relativePath)
    {
        BehaviourFiles.Add(sourcePath, relativePath);
        return this;
    }

    /// <summary>
    /// Adds a script helper file
    /// </summary>
    /// <param name="sourcePath">Source script path</param>
    /// <param name="relativePath">Optional destination path</param>
    public Pack AddScriptFile(string sourcePath, string? relativePath = null)
    {
        string dest = relativePath ?? Path.GetFileName(sourcePath);
        dest = dest.Replace('\\', '/').Trim().TrimStart('/');
        if (dest.StartsWith("scripts/", StringComparison.OrdinalIgnoreCase))
            dest = dest["scripts/".Length..];
        if (string.IsNullOrWhiteSpace(dest))
            throw new ArgumentException("script relative path cannot be empty", nameof(relativePath));

        return AddBehaviourFile(sourcePath, $"scripts/{dest}");
    }

    /// <summary>
    /// Adds a function
    /// </summary>
    /// <param name="identifier">Function name in game</param>
    /// <param name="sourceFile">Source mcfunction path</param>
    /// <param name="service">Whether to run the function every tick</param>
    public Pack AddFunction(string identifier, string sourceFile, bool service = false)
    {
        Functions[identifier] = sourceFile;
        if (service)
            TickFunctions.Add(identifier);
        return this;
    }

    /// <summary>
    /// Adds a script service
    /// </summary>
    /// <param name="sourceFile">Source javascript path</param>
    /// <param name="name">Optional output name</param>
    /// <param name="intervalTicks">Ticks between runs</param>
    public Pack AddService(string sourceFile, string? name = null, int intervalTicks = 1)
    {
        if (intervalTicks < 1)
            throw new ArgumentOutOfRangeException(nameof(intervalTicks), "service interval must be at least one tick");

        string fileName = name ?? Path.GetFileName(sourceFile);
        _services.Add(new ScriptServiceRegistration(sourceFile, $"scripts/services/{fileName}", intervalTicks));
        return this;
    }

    /// <summary>
    /// Adds a script event handler
    /// </summary>
    /// <param name="eventId">Script event id</param>
    /// <param name="handler">Handler body</param>
    /// <param name="name">Optional output name</param>
    public Pack AddScriptEvent(string eventId, ScriptHandler handler, string? name = null)
    {
        if (!handler.IsConfigured)
            throw new ArgumentException("script event handler has no content configured", nameof(handler));

        Identifier id = Identifier.Parse(eventId);
        string fileName = name
            ?? (handler.FilePath is not null ? Path.GetFileName(handler.FilePath) : $"{id.Namespace}_{id.Name}.js");
        if (!fileName.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
            fileName += ".js";

        _scriptEvents.Add(new ScriptEventRegistration(id.ToString(), $"scripts/events/{fileName}", handler));
        return this;
    }

    /// <summary>
    /// Emits all behaviour side json and files
    /// </summary>
    /// <param name="dir">Behaviour output directory</param>
    internal void CompileBehaviour(string dir)
    {
        CompilerState.Push("bp");
        Directory.CreateDirectory(dir);
        foreach (string sub in new[] { "entities", "blocks", "items", "scripts", "recipes", "loot_tables", "functions" })
            Directory.CreateDirectory(Path.Combine(dir, sub));

        CompileIdentifiable(Entities, dir, "entities", "entity", Entity.CompileFromInstance);
        CompileIdentifiable(Blocks, dir, "blocks", "block", BlockEntity.CompileFromInstance);
        CompileIdentifiable(Items, dir, "items", "item", Item.CompileFromInstance);
        CompileIdentifiable(Recipes, dir, "recipes", "recipe", r => r.Compile());

        // content emit can register recipes and loot tables, so apply those before writing them
        RequireContext().SideEffects.Apply(this);

        ParallelJson.Write(LootTables.Select(table => new ParallelJson.Output(
            Path.Combine(dir, table.Reference, $"{table.Identifier.Name}.json"),
            () => LootTable.CompileFromInstance(table),
            ["bp", "loot_tables", table.Identifier.ToString()],
            $"loot table {table.Identifier}")), RequireContext());

        int c = 0;
        foreach (KeyValuePair<string, string> function in Functions)
        {
            c++;
            File.Copy(function.Value, Path.Combine(dir, "functions", $"{function.Key}.mcfunction"), true);
            CompilerState.Info($"({c}/{Functions.Count}) compiled function {function.Key}");
        }

        File.WriteAllText(Path.Combine(dir, "functions", "tick.json"),
            JsonConvert.SerializeObject(new { values = TickFunctions }, Newtonsoft.Json.Formatting.Indented)
            + Environment.NewLine);

        ResourcePackIo.CopyFiles(dir, BehaviourFiles.EnumerateCopies(), "extra behaviour files");
        CompilerState.Pop();
    }

    private static void CompileIdentifiable<T>(IReadOnlyList<T> items, string dir, string subfolder, string label, Func<T, string> compile)
        where T : class, IIdentifiable
    {
        ParallelJson.Write(items.Select(item => new ParallelJson.Output(
            Path.Combine(dir, subfolder, $"{item.Identifier.Name}.json"),
            () => CompileHooks.Apply(item, () => compile(item)),
            ["bp", subfolder, item.Identifier.ToString()],
            $"{label} {item.Identifier}")), RequireContext());
    }

    /// <summary>
    /// Emits all resource side json and files
    /// </summary>
    /// <param name="dir">Resource output directory</param>
    internal void CompileResources(string dir)
    {
        CompilerState.Push("rp");
        CreateResourceFolders(dir);

        if (Textures.BlockTextureAtlas.Sources.Count > 0)
            ResourcePackIo.CopyFiles(dir, Textures.BlockTextureAtlas.EnumerateCopies(), "block textures");

        ResourcePackIo.CopyFiles(dir, Textures.ItemTextureAtlas.EnumerateCopies(), "item textures");
        ResourcePackIo.CopyFiles(dir, Models.EnumerateCopies(), "geometries");
        ResourcePackIo.CopyFiles(dir, Animations.EnumerateCopies(), "animations");
        ResourcePackIo.CopyFiles(dir, Particles.EnumerateCopies(), "particles");
        ResourcePackIo.CopyFiles(dir, Textures.EnumerateParticleCopies(), "particle textures");
        ResourcePackIo.CopyFiles(dir, Ui.EnumerateCopies(), "ui");
        Ui.WriteUiDefs(dir);
        ResourcePackIo.CopyFiles(dir, Textures.EnumerateUiCopies(), "ui textures");

        ParallelJson.Write(ClientEntities.Select(client => new ParallelJson.Output(
            Path.Combine(dir, "entity", $"{client.Identifier.Name}.json"),
            () => ClientEntity.Compile(client.GetType()),
            ["rp", "entity", client.Identifier.ToString()],
            $"client entity {client.Identifier}")), RequireContext());

        ResourcePackIo.CopyFiles(dir, Textures.EnumerateEntityCopies(), "entity textures");

        ParallelJson.Write(RenderControllers.Select(controller => new ParallelJson.Output(
            Path.Combine(dir, "render_controllers", $"{controller.FileName}.json"),
            () => RenderController.CompileFromInstance(controller),
            ["rp", "render_controllers", controller.ControllerId],
            $"render controller {controller.ControllerId}")), RequireContext());

        EmitDefaultRenderControllers(dir);

        WriteResourceJson(dir);
        ResourcePackIo.CopyFiles(dir, SoundDefinitions.EnumerateCopies(), "sound files");
        ResourcePackIo.CopyFiles(dir, ResourceFiles.EnumerateCopies(), "extra resource files");
        CompilerState.Pop();
    }

    private void EmitDefaultRenderControllers(string dir)
    {
        HashSet<string> emitted = new(RegisteredRenderControllerIds, StringComparer.Ordinal);
        foreach (ClientEntity client in ClientEntities)
        {
            if (!client.EmitDefaultRenderController)
                continue;
            foreach (string id in client.RenderControllers)
            {
                if (string.IsNullOrWhiteSpace(id) || emitted.Contains(id) || !id.StartsWith("controller.render.", StringComparison.Ordinal))
                    continue;

                RenderController simple = RenderController.CreateSimple(id);
                string json = RenderController.CompileFromInstance(simple);
                File.WriteAllText(Path.Combine(dir, "render_controllers", $"{simple.FileName}.json"), json);
                emitted.Add(id);
                CompilerState.Info($"auto-emitted default render controller {id}");
            }
        }
    }

    private void WriteResourceJson(string dir)
    {
        ClientBlockDefinitions.SeedFromPack(this);
        Texts.SeedFromPack(this);
        foreach (ClientEntity client in ClientEntities)
            GameEventSounds.BindClientEntitySounds(client);

        (string path, object value, string trace)[] files =
        [
            (Path.Combine(dir, "blocks.json"), ClientBlockDefinitions, "blocks.json"),
            (Path.Combine(dir, "biomes_client.json"), ClientBiomeDefinitions, "biomes_client.json"),
            (Path.Combine(dir, "splashes.json"), Splashes, "splashes.json"),
            (Path.Combine(dir, "textures", "flipbook_textures.json"), Textures.Flipbook, "flipbook_textures.json"),
            (Path.Combine(dir, "sounds", "sound_definitions.json"), SoundDefinitions, "sound_definitions.json"),
            (Path.Combine(dir, "sounds.json"), GameEventSounds, "sounds.json"),
        ];

        if (Textures.BlockTextureAtlas.Sources.Count > 0)
            ResourcePackIo.WriteJson(Path.Combine(dir, "textures", "terrain_texture.json"),
                Textures.BlockTextureAtlas, "terrain_texture.json");
        ResourcePackIo.WriteJson(Path.Combine(dir, "textures", "item_texture.json"),
            Textures.ItemTextureAtlas, "item_texture.json");

        ParallelJson.Write(files.Select(file => new ParallelJson.Output(
            file.path,
            () => JsonHelper.CompileToString(file.value),
            ["rp", file.trace],
            file.trace)), RequireContext());

        Texts.Write(dir);
    }

    private static void CreateResourceFolders(string dir)
    {
        string[] folders =
        [
            "entity", "render_controllers", "models", Path.Combine("models", "blocks"),
            Path.Combine("models", "entity"), "textures", Path.Combine("textures", "blocks"),
            Path.Combine("textures", "entity"), Path.Combine("textures", "items"),
            Path.Combine("textures", "particle"), Path.Combine("textures", "particles"),
            "particles", "ui", Path.Combine("textures", "ui"), "sounds", "texts",
        ];
        Directory.CreateDirectory(dir);
        foreach (string folder in folders)
            Directory.CreateDirectory(Path.Combine(dir, folder));
    }

    private static CompileContext RequireContext() =>
        CompileContext.Current ?? throw new InvalidOperationException("pack compilation requires a compile context");

    /// <summary>
    /// Compiles with explicit options
    /// </summary>
    /// <param name="options">Session options</param>
    public CompileResult Compile(CompileOptions options) => new CompileSession(this, options).Run();

    /// <summary>
    /// Compiles into an output directory
    /// </summary>
    /// <param name="outputDir">Output directory</param>
    /// <param name="verbose">Whether to print info logs</param>
    public CompileResult Compile(string outputDir, bool verbose = true)
    {
        string root = Path.GetFullPath(outputDir);
        return Compile(new CompileOptions(
            Path.Combine(root, "bp"), Path.Combine(root, "rp"), root, verbose));
    }

    /// <summary>
    /// Compiles into a com.mojang development directory
    /// </summary>
    /// <param name="comMojangPath">com.mojang folder</param>
    /// <param name="verbose">Whether to print info logs</param>
    public CompileResult CompileComMojang(string comMojangPath, bool verbose = true)
    {
        string root = Path.GetFullPath(comMojangPath);
        return Compile(new CompileOptions(
            Path.Combine(root, "development_behavior_packs", $"{Name} BP"),
            Path.Combine(root, "development_resource_packs", $"{Name} RP"),
            root,
            verbose));
    }

    /// <summary>
    /// Compiles into a mcaddon archive
    /// </summary>
    /// <param name="outputPath">Output mcaddon path</param>
    /// <param name="verbose">Whether to print info logs</param>
    public void CompileMcaddon(string outputPath, bool verbose = true)
    {
        string resolved = Path.GetFullPath(outputPath);
        string outputDir = Path.GetDirectoryName(resolved)!;
        string temp = Path.Combine(Path.GetTempPath(), "ingot", Guid.NewGuid().ToString());
        Directory.CreateDirectory(temp);
        
        try
        {
            Compile(temp, verbose);

            string logPath = Path.Combine(temp, "ingot.log");
            if (verbose && File.Exists(logPath))
                File.Copy(logPath, Path.Combine(outputDir, "ingot.log"), true);

            McaddonWriter.Write(resolved, temp, Name);
        }
        finally
        {
            if (Directory.Exists(temp))
                Directory.Delete(temp, true);
        }
    }
}
