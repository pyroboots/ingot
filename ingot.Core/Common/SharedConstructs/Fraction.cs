using ingot.Core.Common.Internal;

using Newtonsoft.Json;

namespace ingot.Core.Common.SharedConstructs;

/// <summary>
/// Defines a fraction using a numerator and denominator
/// </summary>
internal class FractionJsonConverter : JsonConverter<Fraction>
{
    public override void WriteJson(JsonWriter writer, Fraction? value, JsonSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value.Numerator == 1 || value.Denominator == 1)
            throw new ArgumentException("cannot be equal to 1");

        if (value.Denominator == value.Numerator)
            throw new ArgumentException("denominator cannot be equal to numerator");

        JsonHelper json = new(writer);
        json.Object("", () =>
        {
            json.Property("numerator", value.Numerator);
            json.Property("denominator", value.Denominator);
        });
    }

    public override Fraction? ReadJson(JsonReader reader, Type objectType, Fraction? existingValue, bool hasExistingValue,
        JsonSerializer serializer) =>
        throw new NotImplementedException();
}

/// <summary>
/// A numerator and denominator pair
/// </summary>
[JsonConverter(typeof(FractionJsonConverter))]
public class Fraction
{
    /// <summary>
    /// Numerator value of fraction
    /// </summary>
    public required int Numerator;
    /// <summary>
    /// Denominator value of fraction
    /// </summary>
    public required int Denominator;
}