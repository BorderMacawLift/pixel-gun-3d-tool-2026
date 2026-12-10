using System;
using System.Collections.Generic;
using System.Linq;

namespace pixelgun3dtool2026;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "wk67-72ab40";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// h4c9-4c44
