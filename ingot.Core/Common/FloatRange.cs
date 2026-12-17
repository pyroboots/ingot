using ingot.Core.Common.Internal;

using Newtonsoft.Json;

namespace ingot.Core.Common;

internal sealed class FloatRangeJsonConverter : JsonConverter<FloatRange>
{
    public override void WriteJson(JsonWriter writer, FloatRange? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property("range_min", value.RangeMin);
            json.Property("range_max", value.RangeMax);
        });
    }

    // deserialization is intentionally left to a later pass
    public override FloatRange? ReadJson(JsonReader reader, Type objectType, FloatRange? existingValue, bool hasExistingValue,
        JsonSerializer serializer) => throw new InvalidOperationException();
}

/// <summary>
/// A random value between two floats
/// </summary>
[JsonConverter(typeof(FloatRangeJsonConverter))]
public class FloatRange
{
    /// <summary>
    /// Lower bound
    /// </summary>
    public required float RangeMin;
    /// <summary>
    /// Upper bound
    /// </summary>
    public required float RangeMax;
}
