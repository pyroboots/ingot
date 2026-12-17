using ingot.Core.Common;
using ingot.Core.Common.Internal;

using Newtonsoft.Json;

using Formatting = Newtonsoft.Json.Formatting;
using Version = ingot.Core.Common.Version;

namespace ingot.Core;

internal static class ManifestWriter
{
    internal static void WriteBehaviourPackManifest(Pack pack, string outputPath)
    {
        using StringWriter sw = new();
        using JsonWriter writer = new JsonTextWriter(sw)
        {
            Formatting = Formatting.Indented,
            Indentation = 4,
        };
        JsonHelper json = new(writer);

        writer.WriteStartObject();
        json.Property("format_version", 2);
        json.Object("header", () =>
        {
            json.Property("name", pack.Name);
            json.Property("description", pack.Description);
            json.Property("uuid", pack.Uuid);
            json.Property("version", pack.PackVersion.ToArray());
            json.Property("min_engine_version", pack.MinEngineVersion.ToArray());
        });

        json.Array("modules", () =>
        {
            json.Object("", () =>
            {
                json.Property("description", $"{pack.Name} Behaviour");
                json.Property("type", "data");
                json.Property("uuid", Guid.NewGuid().ToString());
                json.Property("version", new Version(1, 0, 0).ToArray());
            });
            if (pack.RequiresScriptModule)
            {
                json.Object("", () =>
                {
                    json.Property("type", "script");
                    json.Property("language", "javascript");
                    json.Property("uuid", Guid.NewGuid().ToString());
                    json.Property("entry", pack.ScriptEntry);
                    json.Property("version", new Version(1, 0, 0).ToArray());
                });
            }
        });

        json.Array("dependencies", () =>
        {
            if (pack.LinkPacks)
            {
                json.Object("", () =>
                {
                    json.Property("uuid", pack.ResourceUuid);
                    json.Property("version", pack.PackVersion.ToArray());
                });
            }
            if (pack.RequiresScriptModule)
            {
                foreach (KeyValuePair<string, Version> module in pack.ScriptApiModules)
                {
                    json.Object("", () =>
                    {
                        json.Property("module_name", module.Key);
                        json.Property("version", module.Value.ToArray());
                    });
                }
            }
        });

        WriteMetadata(json, pack.Authors);
        writer.WriteEndObject();
        File.WriteAllText(outputPath, sw.ToString());
    }

    internal static void WriteResourcePackManifest(Pack pack, string outputPath)
    {
        using StringWriter sw = new();
        using JsonWriter writer = new JsonTextWriter(sw)
        {
            Formatting = Formatting.Indented,
            Indentation = 4,
        };
        JsonHelper json = new(writer);

        writer.WriteStartObject();
        json.Property("format_version", 2);
        json.Object("header", () =>
        {
            json.Property("name", pack.Name);
            json.Property("description", pack.Description);
            json.Property("uuid", pack.ResourceUuid);
            json.Property("version", pack.PackVersion.ToArray());
            json.Property("min_engine_version", pack.MinEngineVersion.ToArray());
        });

        json.Array("modules", () =>
        {
            json.Object("", () =>
            {
                json.Property("description", $"{pack.Name} Resources");
                json.Property("type", "resources");
                json.Property("uuid", Guid.NewGuid().ToString());
                json.Property("version", new Version(1, 0, 0).ToArray());
            });
        });

        json.Array("dependencies", () =>
        {
            if (!pack.LinkPacks)
                return;

            json.Object("", () =>
            {
                json.Property("uuid", pack.Uuid);
                json.Property("version", pack.PackVersion.ToArray());
            });
        });

        WriteMetadata(json, pack.Authors);
        writer.WriteEndObject();
        File.WriteAllText(outputPath, sw.ToString());
    }

    private static void WriteMetadata(JsonHelper json, string[] authors)
    {
        json.Object("metadata", () =>
        {
            json.Property("authors", authors);
            json.Object("generated_with", () =>
            {
                json.Property("ingot", new[] { Ingot.IngotVersion });
            });
        });
    }
}
