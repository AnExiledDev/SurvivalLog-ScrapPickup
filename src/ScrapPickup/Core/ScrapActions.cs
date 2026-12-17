using System.Collections.Generic;

namespace ScrapPickup.Core;

/// <summary>
/// The effects of the scrap actions (回收 and 努力拆除). Each one breaks the furniture down into an item package. Other
/// effects that also remove furniture, such as taking a loaf of bread (拿走, 9083), are not scrap and keep the game's
/// handling.
/// </summary>
public static class ScrapActions
{
    /// <summary>127 to 131 are the scrap actions on most furniture. Survival Log 1.2 added 9408, on the Discarded Glass Bottles.</summary>
    private static readonly HashSet<int> Effects = new() { 127, 128, 129, 130, 131, 9408 };

    public static bool IsScrap(int effectConfigId) => Effects.Contains(effectConfigId);
}
