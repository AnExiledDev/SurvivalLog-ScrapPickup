using System.Text.Json;
using ScrapPickup.Core;
using Xunit;

namespace ScrapPickup.Tests;

public class ScrapActionsTests
{
    [Theory]
    [InlineData(127)]
    [InlineData(131)]
    [InlineData(9408)]
    public void Scrap_actions_count_as_scrap(int effect) => Assert.True(ScrapActions.IsScrap(effect));

    /// <summary>Demolish (199) has its own hook, and taking a loaf of bread (9083) removes furniture without scrapping it.</summary>
    [Theory]
    [InlineData(199)]
    [InlineData(9083)]
    [InlineData(126)]
    [InlineData(132)]
    public void Other_actions_that_remove_furniture_are_not_scrap(int effect) => Assert.False(ScrapActions.IsScrap(effect));

    /// <summary>
    /// Every furniture button that scraps (回收, 拆除回收) and hands out an item package must count as scrap, so a game
    /// update that adds a new scrap action shows up here. The tables are the ones Data Dump wrote for the build the mods
    /// compile against (game-ref/BepInEx/data-dump). Without the dump on this machine there is nothing to check against.
    /// </summary>
    [Fact]
    [Trait("Category", "GameBuild")]
    public void Every_scrap_button_in_the_game_counts_as_scrap()
    {
        var folder = DumpFolder();

        if (folder == null) return;

        var packageEffects = Rows(folder, "Effect")
            .Where(r => r.GetProperty("ConfigName").GetString() == "Action/Furniture_Bar_Default" && r.GetProperty("ItemGetEnd").GetArrayLength() > 0)
            .Select(r => r.GetProperty("ID").GetInt32())
            .ToHashSet();
        var actionEffects = Rows(folder, "Action").ToDictionary(r => r.GetProperty("ID").GetInt32(), r => r.GetProperty("EffectConfigID").GetInt32());
        var scrapEffects = Rows(folder, "FurnitureFunc")
            .Where(r => r.GetProperty("BtnName_Local").GetString() is "回收" or "拆除回收")
            .SelectMany(r => r.GetProperty("ActionIds").EnumerateArray().Select(a => actionEffects[a.GetInt32()]))
            .Where(packageEffects.Contains)
            .Distinct()
            .ToList();

        Assert.Contains(9408, scrapEffects);
        Assert.All(scrapEffects, effect => Assert.True(ScrapActions.IsScrap(effect), $"effect {effect}"));
    }

    private static IEnumerable<JsonElement> Rows(string folder, string table) =>
        File.ReadLines(Path.Combine(folder, "Config_" + table + ".jsonl")).Where(line => line.Length > 0).Select(line => JsonDocument.Parse(line).RootElement);

    private static string? DumpFolder()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "game-ref", "BepInEx", "data-dump");

            if (File.Exists(Path.Combine(candidate, "Config_FurnitureFunc.jsonl"))) return candidate;
        }

        return null;
    }
}
