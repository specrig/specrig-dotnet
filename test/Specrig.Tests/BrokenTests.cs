namespace Specrig.Tests;

public sealed class BrokenTests : IDisposable
{
    readonly string dir = Directory.CreateTempSubdirectory().FullName;

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("SPECRIG_BREAK", null);
        Directory.Delete(dir, true);
    }

    [Theory]
    [InlineData("""{"Replace":{"/src/Program.cs":"/tmp/Program.cs"}}""", true, true)]
    [InlineData("""{"Replace":{"/src/Program.cs":"/tmp/Program.cs"}}""", false, false)]
    [InlineData("""{"Replace":{}}""", false, true)]
    public void ABreakIsTakenOnceTheBuildHasSwappedTheFile(string overlay, bool compiled, bool taken)
    {
        File.WriteAllText(Path.Combine(dir, "overlay.json"), overlay);
        if (compiled)
        {
            File.WriteAllText(Path.Combine(dir, "compiled"), "");
        }
        Environment.SetEnvironmentVariable("SPECRIG_BREAK", dir);

        Broken.Take();

        Assert.Equal((dir, taken), (Broken.Directory, File.Exists(Path.Combine(dir, "taken"))));
    }

    [Fact]
    public void WithNoBreakThereIsNothingToTake()
    {
        Broken.Take();

        Assert.Null(Broken.Directory);
    }
}
