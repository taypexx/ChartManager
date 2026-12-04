using UnityEngine;

namespace ChartManager.Static;

internal static class Palette
{
    internal static readonly Dictionary<byte, Color> DifficultyColors;

    internal static readonly Color Purple1 = new(0.612f, 0.333f, 1f);
    internal static readonly Color Purple2 = new(0.506f, 0.153f, 1f);
    internal static readonly Color Purple3 = new(0.4f, 0.149f, 0.757f);
    internal static readonly Color Purple4 = new(0.423f, 0.259f, 0.847f);

    internal static readonly Color Yellow1 = new(1f, 0.843f, 0f);
    internal static readonly Color Yellow2 = new(1f, 0.659f, 0f);
    internal static readonly Color Yellow3 = new(0.843f, 0.561f, 0.267f);

    internal static readonly Color Cyan1 = new(0.039f, 0.921f, 1f);

    internal static readonly Color Pink1 = new(1f, 0.239f, 1f);
    internal static readonly Color Pink2 = new(1f, 0.098f, 0.506f);

    internal static readonly Color Green1 = new(0.427f, 0.992f, 0.392f);

    static Palette()
    {
        DifficultyColors = new()
        {
            [1] = Green1,
            [2] = Cyan1,
            [3] = Pink1,
            [4] = Yellow1,
            [5] = Yellow1
        };
    }
}
