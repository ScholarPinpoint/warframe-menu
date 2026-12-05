using System;
using System.Collections.Generic;
using System.Linq;

namespace warframemenu;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "xerx-66c8d3";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// page-xerx-66c8d3
