using System;
using System.Collections.Generic;
using System.Linq;

namespace pixelgun3dtool2026;

public static class BuildInfo
{
    public const string Version = "wk67-72ab40";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// xr7p-23be
