using System.Text.Json;

namespace Specrig;

// "What a suite does under a break", in the protocol's cells.md: the build has swapped the file, and says so by "compiled".
public static class Broken
{
    public static string? Directory => Environment.GetEnvironmentVariable("SPECRIG_BREAK") is { Length: > 0 } dir ? dir : null;

    public static void Take()
    {
        if (Directory is not { } dir)
        {
            return;
        }
        using var overlay = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "overlay.json")));
        if (File.Exists(Path.Combine(dir, "compiled")) || !overlay.RootElement.GetProperty("Replace").EnumerateObject().Any())
        {
            File.WriteAllText(Path.Combine(dir, "taken"), "");
        }
    }
}
