using ingot.Core.Behaviour.Loot;
using ingot.Core.Common;

using Newtonsoft.Json;

namespace ingot.Tests.Loot;

public class RandomBlockStateJsonContainsBlockStateKeyTest
{
    [Fact]
    public void Compile_RandomBlockStateJsonContainsBlockStateKey()
    {
        RandomBlockState function = new()
        {
            Values = new IntRange(0, 1),
            BlockState = "test:variant",
        };

        using StringWriter writer = new();
        JsonWriter jsonWriter = new JsonTextWriter(writer);
        JsonSerializer.CreateDefault().Serialize(jsonWriter, function);

        Assert.Contains("\"block_state\"", writer.ToString());
        Assert.DoesNotContain("\"blocK_state\"", writer.ToString());
    }
}