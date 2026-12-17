using Newtonsoft.Json;

using Formatting = Newtonsoft.Json.Formatting;

namespace ingot.Core.Common.Internal;

internal class JsonHelper
{
    private readonly JsonWriter _w;

    public JsonHelper(JsonWriter w) => _w = w;

    // legacy call sites pass the writer by ref
    public JsonHelper(ref JsonWriter w) : this(w) { }

    public JsonWriter Writer => _w;

    public static string CompileToString(object value)
    {
        StringWriter sw = new();
        using JsonWriter w = new JsonTextWriter(sw)
        {
            Formatting = Newtonsoft.Json.Formatting.Indented,
            Indentation = 4,
        };
        JsonSerializer.CreateDefault().Serialize(w, value);
        return sw.ToString();
    }

    public void Serialize(object? value) => JsonSerializer.CreateDefault().Serialize(_w, value);

    public void Object(string key, Action content)
    {
        bool trace = !string.IsNullOrEmpty(key);
        if (trace)
            CompilerState.Push(key);

        try
        {
            if (key != "")
                _w.WritePropertyName(key);
            _w.WriteStartObject();
            content();
            _w.WriteEndObject();
        }
        finally
        {
            if (trace)
                CompilerState.Pop();
        }
    }

    public void Property(string key, object? value)
    {
        if (value is Either either)
            value = either.Value;

        if (value is null) return;
        if (value is string && ((string)value) == string.Empty) return;

        _w.WritePropertyName(key);
        JsonSerializer.CreateDefault().Serialize(_w, value);
    }

    public void Array(string key, Action items)
    {
        bool trace = !string.IsNullOrEmpty(key);
        if (trace)
            CompilerState.Push(key);

        try
        {
            if (key != "")
                _w.WritePropertyName(key);
            _w.WriteStartArray();
            items();
            _w.WriteEndArray();
        }
        finally
        {
            if (trace)
                CompilerState.Pop();
        }
    }

    // static forms kept for resource handlers that predate the converter rewrite
    public static void Object(ref JsonWriter w, string key, Action<JsonWriter> content)
    {
        JsonWriter writer = w;
        JsonHelper json = new(writer);
        json.Object(key, () => content(writer));
    }

    public static void Property(ref JsonWriter w, string key, object? value)
    {
        JsonWriter writer = w;
        JsonHelper json = new(writer);
        json.Property(key, value);
    }

    public static void Array(ref JsonWriter w, string key, Action<JsonWriter> items)
    {
        JsonWriter writer = w;
        JsonHelper json = new(writer);
        json.Array(key, () => items(writer));
    }
}
