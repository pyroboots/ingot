using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ingot.Generators;

/// <summary>
/// Resolves JSON schema <c>$ref</c> objects
/// </summary>
public class JsonResolver
{
    private readonly JToken _document;
    private readonly string? _documentPath;
    private readonly IReadOnlyDictionary<string, string>? _files;
    private readonly HashSet<string> _resolving;

    private JsonResolver(
        JToken document,
        string? documentPath,
        IReadOnlyDictionary<string, string>? files,
        HashSet<string>? resolving)
    {
        _document = document;
        _documentPath = documentPath;
        _files = files;
        _resolving = resolving ?? new HashSet<string>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Parses <paramref name="json"/>, resolves all local <c>$ref</c> values, and returns the
    /// expanded document as indented JSON
    /// </summary>
    public static string Resolve(string json) => Resolve(json, null, null);

    /// <summary>
    /// Resolves local and relative <c>$ref</c> values. <paramref name="documentPath"/> is the
    /// key of <paramref name="json"/> inside <paramref name="files"/>, whose keys are paths
    /// relative to the schema root.
    /// </summary>
    public static string Resolve(string json, string? documentPath, IReadOnlyDictionary<string, string>? files)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);

        JToken root = JToken.Parse(json);
        JToken resolved = Resolve(root, documentPath, files);
        return resolved.ToString(Formatting.Indented);
    }

    /// <summary>
    /// Deep-clones <paramref name="token"/> with all local <c>$ref</c> values expanded.
    /// The root <c>definitions</c> property is omitted from the result when present.
    /// </summary>
    public static JToken Resolve(JToken token) => Resolve(token, null, null);

    /// <summary>
    /// Deep-clones <paramref name="token"/> and expands local and relative <c>$ref</c> values.
    /// </summary>
    public static JToken Resolve(JToken token, string? documentPath, IReadOnlyDictionary<string, string>? files)
    {
        ArgumentNullException.ThrowIfNull(token);

        JsonResolver resolver = new(token, documentPath, files, null);
        JToken resolved = resolver.ResolveToken(token.DeepClone());

        if (resolved is JObject resolvedObj)
            resolvedObj.Remove("definitions");

        return resolved;
    }

    private JToken ResolveToken(JToken token)
    {
        return token.Type switch
        {
            JTokenType.Object => ResolveObject((JObject)token),
            JTokenType.Array => ResolveArray((JArray)token),
            _ => token,
        };
    }

    private JToken ResolveObject(JObject obj)
    {
        JToken? refToken = obj["$ref"];
        if (refToken is { Type: JTokenType.String } && refToken.Value<string>() is { } reference)
            return ResolveRefObject(obj, reference);

        JObject result = new();
        foreach (JProperty property in obj.Properties())
        {
            // definitions are kept only as a lookup table while resolving
            if (property.Name == "definitions")
                continue;

            result[property.Name] = ResolveToken(property.Value.DeepClone());
        }

        return result;
    }

    private JToken ResolveRefObject(JObject refObject, string reference)
    {
        if (!_resolving.Add(reference))
            throw new InvalidOperationException($"Circular $ref detected: '{reference}'.");

        try
        {
            JToken target = ResolvePointer(reference).DeepClone();
            JToken resolvedTarget = ResolveToken(target);

            // just a ref = return expanded as-is
            if (refObject.Count == 1)
                return resolvedTarget;

            if (resolvedTarget is not JObject targetObject)
            {
                // non object targets cannot merge sibling keywords only pure refs can
                throw new InvalidOperationException(
                    $"cannot merge sibling properties onto non-object $ref target '{reference}'.");
            }

            // definition first, then siblings
            JObject merged = (JObject)targetObject.DeepClone();
            foreach (JProperty property in refObject.Properties())
            {
                if (property.Name == "$ref")
                    continue;

                merged[property.Name] = ResolveToken(property.Value.DeepClone());
            }

            return merged;
        }
        finally
        {
            _resolving.Remove(reference);
        }
    }

    private JArray ResolveArray(JArray array)
    {
        JArray result = new();
        foreach (JToken item in array)
            result.Add(ResolveToken(item.DeepClone()));
        return result;
    }

    private JToken ResolvePointer(string reference)
    {
        int hash = reference.IndexOf('#');
        if (hash != 0)
            return ResolveFile(reference);

        // "#" "#/" "#/definitions/123"
        string pointer = reference.Length > 1 && reference[1] == '/'
            ? reference[1..]
            : reference == "#"
                ? ""
                : throw new InvalidOperationException($"Invalid JSON Pointer $ref: '{reference}'.");

        if (pointer.Length == 0)
            throw new InvalidOperationException("Root document $ref is not supported after definitions are isolated.");

        JToken? current = Walk(_document, pointer);
        if (current is null)
            throw new InvalidOperationException($"Unresolved $ref: '{reference}'.");

        return current;
    }

    private JToken ResolveFile(string reference)
    {
        if (_files is null || _documentPath is null)
            throw new NotSupportedException(
                $"Only local JSON Pointer $ref values are supported (got '{reference}').");

        int hash = reference.IndexOf('#');
        string relative = hash < 0 ? reference : reference[..hash];
        string fragment = hash < 0 ? "" : reference[hash..];
        string path = NormalizePath(_documentPath, relative);

        if (!_files.TryGetValue(path, out string? json))
            throw new InvalidOperationException($"Unresolved $ref: '{reference}' (file '{path}' not found).");

        if (!_resolving.Add(path))
            throw new InvalidOperationException($"Circular $ref detected: '{reference}'.");

        try
        {
            JToken targetRoot = JToken.Parse(json);
            JsonResolver target = new(targetRoot, path, _files, _resolving);
            JToken resolved = target.ResolveToken(targetRoot.DeepClone());
            if (resolved is JObject resolvedObj)
                resolvedObj.Remove("definitions");

            if (fragment.Length == 0 || fragment == "#")
                return resolved;

            JToken? pointed = target.Walk(fragment == "#" ? targetRoot : resolved, fragment.Length > 1 ? fragment[1..] : "");
            // fragment pointers into definitions must use the original document
            if (pointed is null && fragment.StartsWith("#/", StringComparison.Ordinal))
                pointed = target.Walk(targetRoot, fragment[1..]);

            if (pointed is null)
                throw new InvalidOperationException($"Unresolved $ref: '{reference}'.");

            return pointed == targetRoot ? resolved : target.ResolveToken(pointed.DeepClone());
        }
        finally
        {
            _resolving.Remove(path);
        }
    }

    private static string NormalizePath(string documentPath, string relative)
    {
        relative = Uri.UnescapeDataString(relative);
        List<string> parts = [];
        int slash = documentPath.LastIndexOf('/');
        if (slash > 0)
            parts.AddRange(documentPath[..slash].Split('/', StringSplitOptions.RemoveEmptyEntries));

        foreach (string segment in relative.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (segment == ".")
                continue;
            if (segment == "..")
            {
                if (parts.Count == 0)
                    throw new InvalidOperationException($"$ref '{relative}' escapes the schema root from '{documentPath}'.");
                parts.RemoveAt(parts.Count - 1);
                continue;
            }

            parts.Add(segment);
        }

        return string.Join('/', parts);
    }

    private JToken? Walk(JToken root, string pointer)
    {
        if (pointer.Length == 0)
            return root;

        string[] segments = pointer.Split('/', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < segments.Length; i++)
            segments[i] = UnescapePointerSegment(segments[i]);

        JToken? current = root;
        foreach (string segment in segments)
        {
            if (current is null)
                return null;
            current = Step(current, segment);
        }

        return current;
    }

    private static JToken? Step(JToken current, string segment)
    {
        return current switch
        {
            JObject o => o[segment],
            JArray a when int.TryParse(segment, out int index) && index >= 0 && index < a.Count => a[index],
            _ => null,
        };
    }

    private static string UnescapePointerSegment(string segment) =>
        segment.Replace("~1", "/", StringComparison.Ordinal).Replace("~0", "~", StringComparison.Ordinal);
}
