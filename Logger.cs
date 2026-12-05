using System;
using System.Collections.Generic;
using System.Linq;

namespace warframemenu;

public static class BuildInfo
{
    public const string Version = "xerx-66c8d3";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// page-xerx-66c8d3
