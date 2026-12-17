using ingot.Core;
using ingot.Core.Compiling;
using ingot.Tests.Content;
using ingot.Tests.Support;

namespace ingot.Tests.Compile;

public class CompileSessionIsolationTest
{
    [Fact]
    public void Compile_SequentialSessions_DoNotAccumulateWarningCounts()
    {
        using TempOutputDirectory first = CompileTestHelper.CreateTempDirectory();
        using TempOutputDirectory second = CompileTestHelper.CreateTempDirectory();

        Pack packA = Pack.Create(TestUuids.Behaviour, "iso-a", "a", TestUuids.Resource);
        Pack packB = Pack.Create(
            "00000000-0000-4000-8000-000000000011",
            "iso-b",
            "b",
            "00000000-0000-4000-8000-000000000012");

        CompileResult resultA = packA.Compile(new CompileOptions(
            Path.Combine(first.Path, "bp"),
            Path.Combine(first.Path, "rp"),
            first.Path,
            Verbose: false));

        CompileResult resultB = packB.Compile(new CompileOptions(
            Path.Combine(second.Path, "bp"),
            Path.Combine(second.Path, "rp"),
            second.Path,
            Verbose: false));

        Assert.Equal(0, resultA.WarningCount);
        Assert.Equal(0, resultB.WarningCount);
        Assert.True(resultA.InfoCount > 0);
        Assert.True(resultB.InfoCount > 0);
    }

}

