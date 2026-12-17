# Resource Packs & Textures

ingot builds **both** a behaviour pack (`bp/`) and a resource pack (`rp/`) from a single `Pack` object.

- Behaviour definitions (`Block`, `Item`, `Entity`, traits, etc.) describe *what* your content is and how it behaves.
- Resource assets describe how it *looks* (textures, client entities, render controllers, geometry, and related files).

Supported on the resource side today:

- **Blocks / items** - texture atlases, optional block geometry
- **Entities** - client entities, render controllers, entity texture PNGs, entity sound mappings (`sounds.json`)
- **Particles** - effect JSON via `AddParticle`, particle textures via `AddParticleTexture`
- **Sounds** - custom definitions via `RegisterSoundDefinition` (optional source audio copy)
- **Animations** - animation JSON via `AddAnimation`

## The Pack Class (recommended)

Use `Pack.Create` as the single entry point. Textures declared on your `Block` and `Item` classes (and optional `ClientEntity.DefaultTexturePath`) are auto-registered during compile:

```csharp
using ingot.Core;

const string packUuid = "77f1fef2-bb39-411a-b25c-ae475c21169f";

Pack pack = Pack.Create(packUuid, "My Addon", "Example with resources")
    .AddBlock<MyBlock>()              // textures declared on the block class
    .AddItem<MyItem>()                // icon registered via TextureReference<MyItem> or AddItemTexture
    .AddEntity<MyEntity>()
    .AddClientEntity<MyClientEntity>(); // materials / textures / geometry short-names

pack.Compile("./output");
```

> [!IMPORTANT]
> Use a fixed pack UUID in real projects. Regenerating UUIDs every build makes Minecraft treat each compile as a different pack.

On the behaviour / client side, provide optional source PNG paths:

```csharp
using ingot.Core.Behaviour.Block;
using ingot.Core.Resource.Referencers;

// MyBlock.cs
public override MaterialInstances MaterialInstances => new()
{
    All = new MaterialInstance("my_block", MaterialInstance.RenderMethods.Opaque, "assets/my_block.png")
};

// MyItem.cs - the TextureReference registers the PNG and converts to its atlas key
public override string Texture => new TextureReference<MyItem>("assets/my_item.png");

// MyClientEntity.cs
public override string DefaultTexture => "textures/entity/my_entity";
public override string? DefaultTexturePath => "assets/my_entity.png";
```

Manual texture registration is still available when you need overrides or assets not tied to a specific definition:

```csharp
pack.AddBlockTexture("custom_key", "assets/custom.png")
    .AddItemTexture("another_key", "assets/another.png")
    .AddEntityTexture("my_entity", "assets/my_entity.png")
    .AddGeometry("geometry.my_block", "assets/my_block.geo.json");
```

> [!NOTE]
> Manual registrations take precedence over auto-discovered paths for the same key.

Key `Pack` members:

- `Create(string behaviourUuid, string name, string description, string? resourceUuid = null)` - creates a single `Pack` with linked behaviour/resource metadata (`LinkPacks = true`).
- `AddBlock<T>()`, `AddItem<T>()`, `AddEntity<T>()`, `AddRecipe<T>()`, `AddLootTable<T>()` - register content (fluent, returns `Pack`).
- `AddBlockTexture(string key, string path, string? rpName = null)` - manual block texture override.
- `AddItemTexture(string key, string path, string? rpName = null)` - manual item texture override.
- `AddEntityTexture(string key, string path, string? rpName = null)` - entity texture under `textures/entity/`.
- `AddGeometry(string identifier, string path, string? rpName = null)` - register a geometry file (`.geo.json`) under `models/blocks/`.
- `AddEntityGeometry(string identifier, string path, string? rpName = null)` - entity geometry under `models/entity/`.
- `AddAnimation(string identifier, string sourceJsonPath)` - animation JSON under `animations/{identifier}.json`.
- `AddParticle(string identifier, string sourceJsonPath, string? rpName = null)` - register a particle effect JSON under `particles/`.
- `AddParticleTexture(string key, string sourcePngPath)` - particle texture PNG under `textures/particle/`.
- `AddUi(string sourceJsonPath, string? rpName = null, bool? includeInUiDefs = null)` - JSON UI under `ui/` (`.json` / `.jsonc`).
- `AddUiTexture(string key, string sourcePngPath)` - UI texture PNG under `textures/ui/`.
- `AddResourceFile(string sourcePath, string relativePath)` - copy any file into the resource pack at a caller-specified path.
- `AddResourceTree(string root, string relativeRoot = "")` - copy a directory tree into the resource pack.
- `AddScriptFile(string sourcePath, string? relativePath = null)` - copy a Script API helper module into `bp/scripts/`.
- `AddClientEntity<T>()` - resource-pack client entity (materials, textures, geometry, spawn egg, and related fields).
- `AddRenderController<T>()` - custom render controller; simple per-entity controllers are auto-emitted when a client entity lists them.
- `RegisterSoundDefinition(soundId, sounds, category?, maxDistance?, minDistance?)` - sound definitions written to `sounds/sound_definitions.json`. Pass `Sound.Path` for a disk audio file (copied into the RP; `Name` is auto-resolved and serialized as `name`), or `Sound.Reference(name)` for a pack-path-only entry.
- `AddFunction(identifier, sourceFile, service = false)` - copies a `.mcfunction` into `bp/functions/`; when `service` is true, also lists it in `functions/tick.json`.
- `ScriptsEnabled` - enables Script API script generation during compile.
- `AddService(sourceFile, name?, intervalTicks?)` - registers a [service](script-services.md) whose tick body is wrapped in `system.runInterval` (default every tick) and written to `bp/scripts/services/`.
- `AddScriptEvent(eventId, handler, name?)` - registers a [script event](script-services.md#script-events) handler for `/scriptevent` ids; written to `bp/scripts/events/` and subscribed via `system.afterEvents.scriptEventReceive`.
- `ScriptEntry` - script module entry path (defaults to `scripts/main.js`).
- `ScriptApiModules` - Script API module dependencies (defaults to `@minecraft/server` 2.8.0).
- `ScriptEntryBody` - optional `ScriptHandler` whose body is appended to generated `scripts/main.js` after block/item event, service, and script-event imports (only when at least one script registry entry exists).
- `MinEngineVersion` - minimum game version in pack manifests (defaults to `1.21.90`, matching default block/item format versions for Custom Components V2).
- `PackVersion`, `Authors`, `Uuid`, `ResourceUuid`, `LinkPacks` - pack metadata and cross-dependencies.

The behaviour pack manifest includes a script module only when block/item events, services, or script events produce at least one script registry entry.

- `PackIcon` - optional path to a source PNG. On compile, ingot always copies it to `bp/pack_icon.png` and `rp/pack_icon.png` (Bedrock requires that exact filename; the source path name does not matter).
- `Compile(string outputDir)` - deletes any existing `bp/` and `rp/` subfolders, then compiles fresh ones under the output directory.
- `CompileMcaddon(string outputPath)` - deletes any existing `.mcaddon` file, compiles to a temporary directory, zips a `.mcaddon` with `{Name} BP/` and `{Name} RP/` at the archive root, then deletes the temp files.
- `CompileComMojang(string comMojangPath)` - deletes any existing development pack folders, then compiles directly into `development_behavior_packs/{Name} BP/` and `development_resource_packs/{Name} RP/` under a `com.mojang` folder.

> [!WARNING]
> All three compile methods **delete prior pack output** before writing so stale files are not left behind. Hand-edited files inside those output folders are wiped. `ingot.log` in the output directory is preserved. `CompileMcaddon` writes that log next to the `.mcaddon` when `verbose` is `true`.

> [!TIP]
> With `verbose: true` (the default), info lines print to the console and a short summary is written at the end. Full detail lands in `ingot.log`. Pass `verbose: false` in tests or automation for quieter compiles.

Set a pack icon before compiling:

```csharp
string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
// Source can be any PNG path; output is always pack_icon.png
pack.PackIcon = Path.Combine(dataDir, "icon.png");
pack.Compile("./output");
```

This copies the file to `{outputDir}/bp/pack_icon.png` and `{outputDir}/rp/pack_icon.png`.

When `ScriptsEnabled` is `true`, **ingot** writes:

- per-content event scripts under `bp/scripts/blocks/` and `bp/scripts/items/` ([Block Events](block/block-events.md), [Item Events](item/item-events.md))
- [service](script-services.md) scripts under `bp/scripts/services/` (via `AddService`, wrapped in `system.runInterval`)
- [script event](script-services.md#script-events) handlers under `bp/scripts/events/` (via `AddScriptEvent`, subscribed on `scriptEventReceive`)
- a generated `bp/scripts/main.js` entry that imports all of the above (plus optional `ScriptEntryBody`)

## Deploying to Minecraft

| Method | When to use |
|--------|-------------|
| `Compile("./output")` | Inspect generated JSON, commit `bp/`/`rp/` to version control, or copy folders manually |
| `CompileMcaddon("./output/my-pack.mcaddon")` | Share or import a single addon file with the correct zip structure |
| `CompileComMojang("/path/to/games/com.mojang")` | Fast iteration - writes straight into development pack folders |

```csharp
pack.CompileMcaddon("./artifacts/example/ingot example.mcaddon");

pack.CompileComMojang(
    "/home/user/.var/app/io.mrarm.mcpelauncher/data/mcpelauncher/games/com.mojang");
```

> [!NOTE]
> There are no separate behaviour and resource pack objects (the old `BehaviourPack` and `ResourcePack` types were removed). `Pack` owns both sides: its `Textures`, `Models`, `Animations`, `Particles`, `Ui`, `SoundDefinitions`, `GameEventSounds`, `Texts`, `Splashes`, `ClientBlockDefinitions`, `ClientBiomeDefinitions`, `BehaviourFiles` and `ResourceFiles` properties are the resource managers, while the fluent `Pack.Add*` methods are the recommended entry points.

## Texture Keys - the Bridge Between Behaviour and Resources

### Blocks and items (atlas keys)

The strings you write for blocks and items are **atlas keys**, not file paths:

- `new MaterialInstance("block_of_dense_lasagna", ...)` in a `Block` or `BlockPermutation`
- `public override string Texture => "lasagna";` on an `Item`
- `string IDestructionParticles.Texture => "my_particles";` (via trait)

These keys become real images when you either:

1. Provide a `SourcePath` on the `MaterialInstance` or use a `TextureReference<Item>` as the `Item.Texture` value (auto-registered during compile), or
2. Register them manually with `Pack.AddBlockTexture` / `Pack.AddItemTexture`.

> [!WARNING]
> If a key has no source PNG (auto or manual), ingot still emits an atlas entry but warns at compile time. Missing assets show as purple/black textures in Minecraft.

### Entity textures and client entities

Entity textures work differently. Client entity short-names point at **paths** under the resource pack (for example `textures/entity/my_mob`), not entries in `terrain_texture.json` / `item_texture.json`.

| Mechanism | What it does |
|-----------|----------------|
| `DefaultTexture` on `ClientEntity` | Path written into `rp/entity/*.json` under the `default` texture short-name |
| `DefaultTexturePath` | Source PNG auto-copied to `rp/textures/entity/<relative>.png` during pack compile |
| `Pack.AddEntityTexture(key, pngPath)` | Manual copy to `rp/textures/entity/{key}.png` (nested keys like `spider/cave` are allowed) |
| `AddClientEntity<T>()` | Writes `rp/entity/{name}.json` and can auto-emit a simple render controller |
| `AddRenderController<T>()` | Writes `rp/render_controllers/{file}.json` |
| `ClientEntity.EntitySounds` | Writes `rp/sounds.json` under `entity_sounds.entities` (ambient/hurt/death/step/...) |

> [!WARNING]
> Without `EntitySounds`, custom entity ids only get generic damage audio. Full API: [Client Entities & Render Controllers](entity/client-entity.md) (including [entity sounds](entity/client-entity.md#entity-sounds)).

## Particles

Particle effects are resource-pack JSON files under `rp/particles/`. ingot does not author the effect graph for you: export or write a particle `.json` (for example with [Snowstorm](https://snowstorm.app/)), then register it on the pack so it is copied at compile time.

### Methods

| Method | Output | Description |
|--------|--------|-------------|
| `Pack.AddParticle(identifier, sourceJsonPath, rpName?)` | `rp/particles/{rpName}.json` | Registers a particle effect file. |
| `Pack.AddParticleTexture(key, sourcePngPath)` | `rp/textures/particle/{key}.png` | Registers a PNG used by particle `basic_render_parameters.texture`. |

Both methods are fluent (return `Pack`) and forward to `Pack.Particles` (`ParticleManager`) and `Pack.Textures` (`TextureManager`).

**`AddParticle` parameters**

| Parameter | Required | Description |
|-----------|----------|-------------|
| `identifier` | yes | Effect id (`namespace:name`). Must match `description.identifier` inside the JSON. This is the string you pass to Script API `dimension.spawnParticle` or `/particle`. |
| `sourceJsonPath` | yes | Path to the source particle JSON on disk. Copied as-is. |
| `rpName` | no | Filename under `particles/` without extension. Defaults to the segment after `:` in `identifier`. Nested paths are allowed (`effects/sparkle` becomes `rp/particles/effects/sparkle.json`). |

**`AddParticleTexture` parameters**

| Parameter | Required | Description |
|-----------|----------|-------------|
| `key` | yes | Logical key / relative path under `textures/particle/` (for example `sparkle` or `effects/sparkle`). |
| `sourcePngPath` | yes | Path to the source PNG on disk. |

Empty `identifier` / `key` or empty source paths throw `ArgumentException` at registration. Missing source files throw `FileNotFoundException` at compile time.

Registered ids are visible on `Pack.ParticleIds` and `Pack.ParticleTextureKeys`.

### Example

```csharp
string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");

Pack pack = Pack.Create(packUuid, "My Addon", "Particles example");

pack.AddParticle(
        "mynamespace:sparkle",
        Path.Combine(dataDir, "particles/sparkle.json"))
    .AddParticleTexture(
        "sparkle",
        Path.Combine(dataDir, "textures/sparkle.png"));

// Custom output names / folders
pack.AddParticle(
    "mynamespace:heavy_smoke",
    Path.Combine(dataDir, "particles/smoke.json"),
    rpName: "effects/heavy_smoke");

pack.Compile("./output");
```

Compile output:

- `rp/particles/sparkle.json`
- `rp/textures/particle/sparkle.png`
- `rp/particles/effects/heavy_smoke.json`

Wire the texture path inside your particle JSON (no file extension):

```json
{
  "format_version": "1.10.0",
  "particle_effect": {
    "description": {
      "identifier": "mynamespace:sparkle",
      "basic_render_parameters": {
        "material": "particles_alpha",
        "texture": "textures/particle/sparkle"
      }
    },
    "components": { }
  }
}
```

### Spawning at runtime

Use the same identifier you registered:

```javascript
// Script API
dimension.spawnParticle("mynamespace:sparkle", { x: 0, y: 64, z: 0 });
```

```
/particle mynamespace:sparkle ~~~
```

> [!IMPORTANT]
> The `identifier` argument to `AddParticle` is only used for registration bookkeeping and default filenames. Minecraft loads the id from `description.identifier` inside the JSON. Keep them identical so Script API, commands, and the pack stay in sync.

> [!NOTE]
> ingot does not generate particle component graphs (emitters, curves, Molang) as C# types. Author the JSON externally, then register the file and any textures it needs.

## Block Geometry

Custom block models are `.geo.json` files exported from tools like [Blockbench](https://blockbench.net). Register them with `Pack.AddGeometry` so they are copied into the resource pack at compile time:

```csharp
pack.AddGeometry("geometry.my_block", Path.Combine(dataDir, "my_block.geo.json"))
    .AddBlock<MyBlock>();
```

The `identifier` must match the geometry referenced from behaviour:

- `public override string? Geometry => "geometry.my_block";` on a `Block`
- `Identifier IGeometry.Identifier => new("geometry.my_block");` on a `BlockPermutation` or via the `IGeometry` trait

Both `geometry.my_block` and `minecraft:geometry.my_block` are accepted. By default, the output filename is derived from the last segment of the identifier (`my_block.geo.json`). Pass an optional `rpName` to override:

```csharp
pack.AddGeometry("geometry.my_block", sourcePath, rpName: "custom_name");
// -> rp/models/blocks/custom_name.geo.json
```

`Pack.AddGeometry` writes under `models/blocks/` by default. For client-entity models, use `AddEntityGeometry` (or `Pack.Models.Add(..., modelsSubdir: "entity")`):

```csharp
pack.AddEntityGeometry("geometry.my_mob", Path.Combine(dataDir, "my_mob.geo.json"));
// -> rp/models/entity/my_mob.geo.json
```

> [!NOTE]
> Vanilla geometry identifiers such as `minecraft:geometry.full_block` do not need to be registered - only custom models you author yourself.

> [!IMPORTANT]
> The identifier inside your `.geo.json` file must match what you reference in behaviour. For example, if your block uses `geometry.my_block`, the geometry description in the JSON should look like:

```json
{
  "format_version": "1.21.0",
  "minecraft:geometry": [
    {
      "description": {
        "identifier": "geometry.my_block",
        "texture_width": 16,
        "texture_height": 16
      }
    }
  ]
}
```

## Animations

Register authored animation (or animation controller) JSON files:

```csharp
pack.AddAnimation("my_entity", Path.Combine(dataDir, "my_entity.animation.json"));
// -> rp/animations/my_entity.json
```

Reference the animation ids from `ClientEntity.Animations` and drive them via `Scripts`. ingot copies the file as-is; it does not author animation graphs.

## Extra Resource Files (UI libraries)

`AddUi` / `AddUiTexture` cover JSON UI under `ui/` and PNGs under `textures/ui/`. Overlay libraries such as Qwo often need more than that: `.jsonc` namespace files, a handwritten `ui/_ui_defs.json`, nineslice `*.json` next to PNGs, and textures under a custom folder like `textures/qwo/`.

| Method | Output | Description |
|--------|--------|-------------|
| `Pack.AddResourceFile(sourcePath, relativePath)` | `rp/{relativePath}` | Copies one file as-is. |
| `Pack.AddResourceTree(root, relativeRoot?)` | `rp/{relativeRoot}/...` | Copies a directory tree. Junk files (`Gallery.cache`, dotfiles) are skipped. |
| `Pack.AddUi(sourceJsonPath, rpName?, includeInUiDefs?)` | `ui/{rpName}.json` or `.jsonc` | `.jsonc` sources keep that extension so `_ui_defs.json` can list them. Pass `includeInUiDefs: false` for vanilla overlays (`server_form`, `ui_common`). |
| `Pack.AddScriptFile(sourcePath, relativePath?)` | `bp/scripts/{relativePath}` | Copies a Script API helper module as-is (not imported from `main.js`). Leading `import` statements in `ScriptHandler.FromFile` bodies are hoisted to the generated script. |

A UI library already laid out as a resource-pack fragment can be registered in one call:

```csharp
pack.AddResourceTree(Path.Combine(dataDir, "qwo"));
// Assets/qwo/ui/server_form.json      -> rp/ui/server_form.json
// Assets/qwo/ui/starlib2/global.jsonc -> rp/ui/starlib2/global.jsonc
// Assets/qwo/textures/qwo/button/default.png -> rp/textures/qwo/button/default.png

pack.AddScriptFile(Path.Combine(scriptsDir, "qwo-builder.js"));
// -> bp/scripts/qwo-builder.js
```

Handler files can then import the helper with a path relative to the generated script (`scripts/blocks/*.js` → `../qwo-builder.js`):

```javascript
import { QwoFormBuilder } from "../qwo-builder.js";

new QwoFormBuilder().title("Menu").addButton("Ok").build().show(event.player);
```

## Behaviour Pack Functions

MC functions live on the behaviour side:

```csharp
pack.AddFunction("place_gallery", Path.Combine(dataDir, "place_gallery.mcfunction"));
// -> bp/functions/place_gallery.mcfunction

// Also list in functions/tick.json so it runs every tick:
pack.AddFunction("every_tick", Path.Combine(dataDir, "every_tick.mcfunction"), service: true);
```

## What Gets Generated in the Resource Pack

When `Pack.Compile` runs, the resource side produces (among other folders):

- `rp/textures/blocks/<key>.png` - block textures (auto-registered or from `AddBlockTexture`)
- `rp/textures/items/<key>.png` - item icons (auto-registered or from `AddItemTexture`)
- `rp/textures/entity/<path>.png` - entity textures (`DefaultTexturePath` or `AddEntityTexture`)
- `rp/models/blocks/<name>.geo.json` - custom block geometry (from `AddGeometry`)
- `rp/models/entity/<name>.geo.json` - entity geometry (from `AddEntityGeometry`)
- `rp/animations/<name>.json` - animations (from `AddAnimation`)
- `rp/particles/<name>.json` - particle effects (from `AddParticle`)
- `rp/textures/particle/<key>.png` - particle textures (from `AddParticleTexture`)
- `rp/entity/<name>.json` - client entities (from `AddClientEntity`)
- `rp/render_controllers/<name>.json` - render controllers (registered or auto-emitted)
- `rp/sounds.json` - `entity_sounds.entities` when any client entity defines `EntitySounds`
- `rp/sounds/sound_definitions.json` - custom sound events from `RegisterSoundDefinition`
- `rp/textures/terrain_texture.json` - maps block texture keys for `minecraft:material_instances`
- `rp/textures/item_texture.json` - maps item icon keys for `minecraft:icon`

On the behaviour pack side, `AddFunction` also writes `bp/functions/*.mcfunction` and optional `bp/functions/tick.json`.

A minimal generated `terrain_texture.json` looks like this:

```json
{
  "texture_data": {
    "block_of_dense_lasagna": {
      "textures": "textures/blocks/block_of_dense_lasagna"
    }
  }
}
```

The same shape is used for `item_texture.json`. Note that the path inside `"textures"` does **not** include the `.png` extension (Bedrock convention).

Entity textures are **not** atlas entries - they are plain PNG files referenced by path from the client entity file.

## Organizing Assets in Your Project

A common layout is to keep your source art next to your C# code:

```
MyAddon/
  MyAddon.csproj
  Program.cs
  Data/
    block_of_dense_lasagna.png
    lasagna.png
    my_entity.png
  DenseLasagnaBlock.cs
  LasagnaItem.cs
  Entities/
    MyEntity.cs
    MyClientEntity.cs
```

Copy `Data/` into the build output from your `.csproj`:

```xml
<ItemGroup>
  <None Include="Data\**\*" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

Then register textures in `Program.cs` using `AppContext.BaseDirectory`:

```csharp
string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");

pack.AddBlockTexture("block_of_dense_lasagna", Path.Combine(dataDir, "dense_lasagna.png"))
    .AddItemTexture("lasagna", Path.Combine(dataDir, "lasagna.png"))
    .AddEntityTexture("my_entity", Path.Combine(dataDir, "my_entity.png"));
```

Alternatively, register paths from definitions via `MaterialInstance.SourcePath`, a `TextureReference<Item>` used as `Item.Texture`, or `ClientEntity.DefaultTexturePath`. Paths are resolved with `Path.GetFullPath` at registration time.

You can share the same PNG file under different keys or even register the same key for both a block and an item if that makes sense for your design.

## Putting It All Together

Here is a minimal complete example (the `ingot.Example` project contains a richer version using the lasagna content):

```csharp
using ingot.Core;

const string packUuid = "77f1fef2-bb39-411a-b25c-ae475c21169f";
string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");

Pack pack = Pack.Create(packUuid, "My Addon", "Example with resources")
    .AddBlock<MyBlock>()
    .AddItem<MyItem>()
    .AddEntity<MyEntity>()
    .AddClientEntity<MyClientEntity>();

pack.PackIcon = Path.Combine(dataDir, "pack_icon.png");
pack.AddBlockTexture("my_block", Path.Combine(dataDir, "my_block.png"))
    .AddItemTexture("my_item", Path.Combine(dataDir, "my_item.png"))
    .AddEntityTexture("my_entity", Path.Combine(dataDir, "my_entity.png"))
    .AddGeometry("geometry.my_block", Path.Combine(dataDir, "my_block.geo.json"))
    .AddParticle("mynamespace:sparkle", Path.Combine(dataDir, "particles/sparkle.json"))
    .AddParticleTexture("sparkle", Path.Combine(dataDir, "textures/sparkle.png"));

pack.Compile("./output");
```

After compilation you will have a ready-to-use `bp/` folder and `rp/` folder (plus `manifest.json` files that cross-link them when `LinkPacks` is true). Use `CompileMcaddon` or `CompileComMojang` when you want to skip the manual copy step.

See the [`ingot.Example`](https://github.com/pyroboots/ingot/tree/master/ingot.Example) project for a working end-to-end sample that registers textures from `Data/`, includes blocks, items, entities, recipes, states, permutations, and scripts. This repo's example compiles to `./artifacts/example/`.

## Current Scope and Limitations

**Supported**

- Block textures via `terrain_texture.json` (auto or `AddBlockTexture`)
- Item textures via `item_texture.json` (auto or `AddItemTexture`)
- Entity textures as loose PNGs under `textures/entity/` (`DefaultTexturePath` or `AddEntityTexture`)
- Extra client-entity texture short-names via `ClientEntity.ExtraTextures` (JSON paths only; register PNGs with `AddEntityTexture` as needed)
- Particle effects via `AddParticle` (JSON under `particles/`) and particle textures via `AddParticleTexture` (`textures/particle/`)
- Client entities (`AddClientEntity`) and render controllers (`AddRenderController` / auto-emit)
- Entity sound mappings via `ClientEntity.EntitySounds` into `rp/sounds.json` (`entity_sounds.entities`)
- Sound definitions via `RegisterSoundDefinition` (`sound_definitions.json` + optional source audio copy)
- Block geometry via `AddGeometry` (`.geo.json` under `models/blocks/`) and entity geometry via `AddEntityGeometry` (`models/entity/`)
- Animations via `AddAnimation` (JSON under `animations/`)
- MC functions via `AddFunction` (`bp/functions/`, optional tick listing)

> [!NOTE]
> **Not yet first-class:** texture variations / weighted atlas textures, flipbook (animated) textures, PBR texture sets, attachable registration, music discs as C# types, generating particle effect JSON from a C# DSL (register authored `.json` files with `AddParticle` instead), and auto-registration of source PNGs for *extra* attributed client-entity textures (only `DefaultTexturePath` auto-registers; use `AddEntityTexture` for the rest, including keys listed in `ExtraTextures`).

An empty `Pack` (no textures or client entities) is still valid - it produces the standard folder skeleton without custom content.

## See Also

- [Making a Block](block/block.md) and [Block Material Instances](block/block-mat-instances.md)
- [Items](item/item.md) and [Item Events](item/item-events.md)
- [Making an Entity](entity/entity.md) and [Client Entities & Render Controllers](entity/client-entity.md)
- [Block Events](block/block-events.md) and [Script Services and Events](script-services.md)
- [Block Permutations](block/block-permutations.md)
- API reference for `Pack`, `Pack.AddParticle`, and `Pack.AddParticleTexture`

Declare keys/paths on your content types, optionally provide source PNGs, and `Pack.Compile` writes the resource pack.