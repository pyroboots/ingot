using System.Collections.Concurrent;

namespace ingot.Core.Compiling;

/// <summary>
/// Registrations deferred until after json emit so parallel workers can mutate safely later
/// </summary>
public sealed class SideEffectBag
{
    private readonly ConcurrentQueue<Action<Pack>> _actions = new();

    /// <summary>
    /// Number of queued registrations
    /// </summary>
    public int Count => _actions.Count;

    /// <summary>
    /// Queues a pack mutation
    /// </summary>
    /// <param name="action">Mutation to apply later</param>
    public void Enqueue(Action<Pack> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        _actions.Enqueue(action);
    }

    /// <summary>
    /// Queues registration of a recipe type
    /// </summary>
    /// <param name="recipeType">Recipe type to register</param>
    public void RegisterRecipe(Type recipeType) => Enqueue(pack => pack.AddRecipe(recipeType));

    /// <summary>
    /// Queues registration of a loot table type
    /// </summary>
    /// <param name="lootType">Loot table type to register</param>
    public void RegisterLootTable(Type lootType) => Enqueue(pack => pack.AddLootTable(lootType));

    /// <summary>
    /// Queues registration of a render controller type
    /// </summary>
    /// <param name="controllerType">Render controller type to register</param>
    public void RegisterRenderController(Type controllerType) => Enqueue(pack => pack.AddRenderController(controllerType));

    /// <summary>
    /// Queues registration of an asset texture
    /// </summary>
    /// <param name="parentType">Owning content type</param>
    /// <param name="key">Texture key</param>
    /// <param name="path">Texture source path</param>
    public void RegisterTexture(Type parentType, string key, string path) => Enqueue(pack =>
    {
        if (parentType.IsAssignableTo(typeof(Behaviour.Entity.Entity)))
            pack.Textures.TryAddEntityTexture(key, path);
        else if (parentType.IsAssignableTo(typeof(Behaviour.Item.Item)))
            pack.Textures.TryAddItemTexture(key, path);
        else if (parentType.IsAssignableTo(typeof(Block.Block)))
            pack.Textures.TryAddBlockTexture(key, path);
        else
            throw new ArgumentException("texture parent must be an entity, item or block");
    });

    /// <summary>
    /// Queues registration of a geometry file
    /// </summary>
    /// <param name="parentType">Owning content type</param>
    /// <param name="id">Geometry identifier</param>
    /// <param name="path">Geometry source path</param>
    public void RegisterGeometry(Type parentType, string id, string path) => Enqueue(pack =>
    {
        if (pack.Models.Contains(id))
            return;

        if (parentType.IsAssignableTo(typeof(Behaviour.Entity.Entity)))
            pack.Models.AddEntity(id, path);
        else if (parentType.IsAssignableTo(typeof(Block.Block)))
            pack.Models.Add(id, path);
        else
            throw new ArgumentException("geometry parent must be an entity or block");
    });

    /// <summary>
    /// Applies all queued registrations in order, then clears the bag
    /// </summary>
    /// <param name="pack">Pack to mutate</param>
    public void Apply(Pack pack)
    {
        ArgumentNullException.ThrowIfNull(pack);
        while (_actions.TryDequeue(out Action<Pack>? action))
            action(pack);
    }

    /// <summary>
    /// Discards all queued registrations
    /// </summary>
    public void Clear()
    {
        while (_actions.TryDequeue(out _)) { }
    }
}
