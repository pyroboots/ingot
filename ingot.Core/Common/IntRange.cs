using Newtonsoft.Json;

namespace ingot.Core.Common;

internal sealed class IntRangeJsonConverter : JsonConverter<IntRange>
{
    public override void WriteJson(JsonWriter writer, IntRange? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value.Min == value.Max)
        {
            writer.WriteValue(value.Min);
            return;
        }

        writer.WriteStartObject();
        writer.WritePropertyName("min");
        writer.WriteValue(value.Min);
        writer.WritePropertyName("max");
        writer.WriteValue(value.Max);
        writer.WriteEndObject();
    }

    // deserialization is intentionally left to a later pass
    public override IntRange? ReadJson(JsonReader reader, Type objectType, IntRange? existingValue, bool hasExistingValue,
        JsonSerializer serializer) => throw new InvalidOperationException();
}

/// <summary>
/// An exact integer or an inclusive min/max range used by loot tables
/// </summary>
[JsonConverter(typeof(IntRangeJsonConverter))]
public record IntRange
{
    /// <summary>
    /// Minimum value
    /// </summary>
    public int Min { get; init; }
    /// <summary>
    /// Maximum value
    /// </summary>
    public int Max { get; init; }

    /// <summary>
    /// Creates an exact value
    /// </summary>
    /// <param name="value">Value used for both bounds</param>
    public IntRange(int value)
    {
        Min = value;
        Max = value;
    }

    /// <summary>
    /// Creates an inclusive range
    /// </summary>
    /// <param name="min">Lower bound</param>
    /// <param name="max">Upper bound</param>
    public IntRange(int min, int max)
    {
        Min = min;
        Max = max;
    }

    /// <summary>
    /// Wraps a single integer as an exact value
    /// </summary>
    /// <param name="value">Exact value</param>
    public static implicit operator IntRange(int value) => new(value);
}
