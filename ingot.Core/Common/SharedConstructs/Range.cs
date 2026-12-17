using System.Numerics;

using ingot.Core.Common.Internal;

using Newtonsoft.Json;

namespace ingot.Core.Common.SharedConstructs;

internal class RangeJsonConverter : JsonConverter<Range<float>>
{
    public override void WriteJson(JsonWriter writer, Range<float>? value, JsonSerializer serializer)
    {
        if (value is null) throw new ArgumentNullException(nameof(value));
        
        if (value.Max < value.Min) throw new ArgumentOutOfRangeException(nameof(value.Max));
        
        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property("min", value.Min);
            json.Property("max", value.Max);
        });
    }

    public override Range<float>? ReadJson(JsonReader reader, Type objectType, Range<float>? existingValue, bool hasExistingValue,
        JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Defines a spread between two numbers
/// </summary>
[JsonConverter(typeof(RangeJsonConverter))]
public class Range<T> where T : INumber<T>
{
    /// <summary>
    /// Minimum value
    /// </summary>
    public required T Min;
    /// <summary>
    /// Maximum value
    /// </summary>
    public required T Max;
}