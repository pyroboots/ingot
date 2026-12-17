using System.Text;

using Newtonsoft.Json;

using Formatting = ingot.Core.Common.Formatting;

namespace ingot.Generators;

public class MolangBuilderGenerator
{
    private struct MolangSchema
    {
        public record MolangMathFunction(
            [JsonProperty("description")] string Description,
            [JsonProperty("name")] string Name,
            [JsonProperty("min_args")] int? MinArgs = null,
            [JsonProperty("max_args")] int? MaxArgs = null
        );
        
        public record MolangQuery(
            [JsonProperty("description")] string Description,
            [JsonProperty("name")] string Name,
            [JsonProperty("return_type")] string ReturnType,
            [JsonProperty("min_args")] int? MinArgs = null,
            [JsonProperty("max_args")] int? MaxArgs = null
        );

        [JsonProperty("math_functions")] public MolangMathFunction[] MathFunctions;
        [JsonProperty("module_type")] public string ModuleType;
        [JsonProperty("name")] public string Name;
        [JsonProperty("queries")] public MolangQuery[] Queries;
    }

    private static void Function(ref StringBuilder builder, string returnType, string funcName, string[] args, int? minArgs, int? maxArgs, string funcId)
    {
        const string tab = "    ";
        
        builder.AppendLine($"{tab}public {returnType} {funcName}({string.Join(", ", args)})");
        builder.AppendLine($"{tab}{{");
            
        if (maxArgs is not null)
            builder.AppendLine($"{tab}{tab}if (args.Length > {maxArgs}) throw new ArgumentException(\"max argument count of {maxArgs}\");");
        if (minArgs is not null && minArgs > 0)
            builder.AppendLine($"{tab}{tab}if (args.Length < {minArgs}) throw new ArgumentException(\"min argument count of {minArgs}\");");
        builder.AppendLine($"{tab}{tab}_tokens.Add($\"{funcId}({{FormatParams(args)}})\");");
        builder.AppendLine($"{tab}{tab}return this;");
        builder.AppendLine($"{tab}}}");
    }
    
    public static string GenerateMolangBuilderClass(string json)
    {
        const string tab = "    ";
        const string className = "Molang";
        
        StringBuilder builder = new();
        MolangSchema molang = JsonConvert.DeserializeObject<MolangSchema>(json);

        builder.AppendLine($"// queries: {molang.Queries.Length}");
        builder.AppendLine($"// math funcs: {molang.MathFunctions.Length}");
        builder.AppendLine($"public partial class {className}");
        builder.AppendLine("{");
        
        builder.AppendLine($"{tab}#region queries");
        foreach (MolangSchema.MolangQuery query in molang.Queries)
        {
            builder.AppendLine($"{tab}/// <summary>{query.Description}</summary>");
            builder.AppendLine($"{tab}/// <returns><c>{query.ReturnType}</c></returns>");
            
            string funcName = Formatting.SnakeToPascalCase(query.Name.Split('.')[1]);
            Function(ref builder, className, funcName, ["params object[] args"], query.MinArgs, query.MaxArgs, query.Name);
        }
        builder.AppendLine($"{tab}#endregion");
        
        builder.AppendLine($"{tab}#region math");
        foreach (MolangSchema.MolangMathFunction math in molang.MathFunctions)
        {
            builder.AppendLine($"{tab}/// <summary>{math.Description}</summary>");
            
            string funcName = Formatting.SnakeToPascalCase(math.Name.Split('.')[1]);
            Function(ref builder, className, funcName, ["params object[] args"], math.MinArgs, math.MaxArgs, math.Name);
        }
        builder.AppendLine($"{tab}#endregion");
        
        builder.AppendLine("}");
        
        return builder.ToString();
    }
}