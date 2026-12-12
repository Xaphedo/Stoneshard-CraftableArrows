#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using CraftableArrows.Config;
using ModShardLauncher;
using ModShardLauncher.Mods;
using UndertaleModLib;
using UndertaleModLib.Models;

namespace CraftableArrows;

public class CraftableArrows : Mod
{
    public override string Author => "Xaphedo";
    public override string Name => "Craftable Arrows";
    public override string Description => "Craft shafts yourself or simply attach and swap arrowheads as needed. Adds 4 new arrows/bolts types, from cheap as sticks to tier 3 ammo.";
    public override string ShortDesc => "Craft shafts, add or swap arrowheads. 4 new arrows/bolts.";
    public override string Version => "3.0.0.0";
    public override string TargetVersion => "0.9.3.14";

    public override void PatchMod()
    {
        string? overrideDir = ResolveOverrideDirectory();
        PatchConfig config = PatchConfig.Load(overrideDir);
        LootEconomyConfig lootConfig = LootEconomyConfig.Load(overrideDir);
        LocalizationBundle localization = LocalizationBundle.Load(overrideDir);

        // 1. Patch vanilla tables (items, item stats, crafting recipes, log, gui).
        PatchItemLocalizationTable(localization);
        PatchItemStatsTable(config);
        PatchRecipesCraftTable();
        PatchTextSectionTable(VanillaSymbols.TableLog, ModConstants.LogKeys, localization);
        PatchTextSectionTable(VanillaSymbols.TableGui, ModConstants.GuiKeys, localization);

        // 2. Configure sprite origins, playback speeds, and collision masks.
        ConfigureSprites();

        // 3. Register custom objects (create/step events that do not depend on scr_crar_* first).
        RegisterCustomObjects();

        // 4. Register CrAr GML functions (one function per file, leaf helpers first).
        RegisterGmlFunctions(config, lootConfig);

        // 5. Attach events that call scr_crar_* functions now that all scripts are registered.
        AttachScriptDependentEvents();

        // 6. Patch vanilla GML hooks cleanly via Msl.LoadGML + verified anchors.
        PatchVanillaHooks();
    }

    private string? ResolveOverrideDirectory()
    {
        if (ModFiles != null && !string.IsNullOrEmpty(ModFiles.Path))
        {
            string? modDir = Path.GetDirectoryName(ModFiles.Path);
            if (!string.IsNullOrEmpty(modDir))
            {
                string sidecarDir = Path.Combine(modDir, "CraftableArrows");
                if (Directory.Exists(sidecarDir))
                    return sidecarDir;
            }
        }

        if (!string.IsNullOrEmpty(ModLoader.ModSourcesPath))
        {
            string sourceDir = Path.Combine(ModLoader.ModSourcesPath, "CraftableArrows");
            if (Directory.Exists(sourceDir))
                return sourceDir;
        }

        return null;
    }

    private static void PatchItemLocalizationTable(LocalizationBundle localization)
    {
        List<string> table = ModLoader.GetTable(VanillaSymbols.TableItems)
            ?? throw new InvalidOperationException($"[CrAr] Failed to load vanilla table '{VanillaSymbols.TableItems}'.");

        if (table.Count == 0)
            throw new InvalidOperationException($"[CrAr] Vanilla table '{VanillaSymbols.TableItems}' is empty.");

        string headerRow = table[0];
        string[] headerColumns = headerRow.Split(';');
        bool hasTrailingDelimiter = headerRow.EndsWith(";", StringComparison.Ordinal);

        // Remove previously injected CrAr rows to stay idempotent.
        table.RemoveAll(row => row.StartsWith(ModConstants.ModTagLower + "_", StringComparison.Ordinal));

        var nameRows = new List<string>(ModConstants.ItemIds.Length);
        var midRows = new List<string>(ModConstants.ItemIds.Length);
        var descRows = new List<string>(ModConstants.ItemIds.Length);

        foreach (string itemId in ModConstants.ItemIds)
        {
            nameRows.Add(localization.BuildTableRow(itemId, "item." + itemId + ".name", headerColumns, hasTrailingDelimiter));
            midRows.Add(localization.BuildTableRow(itemId, "item." + itemId + ".mid", headerColumns, hasTrailingDelimiter));
            descRows.Add(localization.BuildTableRow(itemId, "item." + itemId + ".desc", headerColumns, hasTrailingDelimiter));
        }

        InsertBeforeMarker(table, VanillaSymbols.ConsumNameEndMarker, nameRows, VanillaSymbols.TableItems);
        InsertBeforeMarker(table, VanillaSymbols.ConsumMidEndMarker, midRows, VanillaSymbols.TableItems);
        InsertBeforeMarker(table, VanillaSymbols.ConsumDescEndMarker, descRows, VanillaSymbols.TableItems);

        ModLoader.SetTable(table, VanillaSymbols.TableItems);
    }

    private static void PatchItemStatsTable(PatchConfig config)
    {
        List<string> table = ModLoader.GetTable(VanillaSymbols.TableItemsStats)
            ?? throw new InvalidOperationException($"[CrAr] Failed to load vanilla table '{VanillaSymbols.TableItemsStats}'.");

        if (table.Count == 0)
            throw new InvalidOperationException($"[CrAr] Vanilla table '{VanillaSymbols.TableItemsStats}' is empty.");

        string headerRow = table[0];
        string[] headers = headerRow.Split(';');
        bool hasTrailing = headerRow.EndsWith(";", StringComparison.Ordinal);

        table.RemoveAll(row =>
            row.StartsWith("crar_", StringComparison.Ordinal) ||
            row.StartsWith("recipe_crar_", StringComparison.Ordinal));

        string gluePrice = config.HideGlueBasePrice.ToString(System.Globalization.CultureInfo.InvariantCulture);

        table.Add(BuildStatsRow(headers, hasTrailing, "crar_hideglue", gluePrice, "material", "", "organic", "Light", false, "500", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_feathers", "0", "material", "", "organic", "Very Light", false, "500", false, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_arrowheads_leafshaped", "3", "material", "", "metal", "Light", true, "100", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_arrowheads_broadhead", "5", "material", "", "metal", "Light", true, "100", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_arrowheads_bodkin", "5", "material", "", "metal", "Light", true, "100", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_arrowheads_hammer", "5", "material", "", "metal", "Light", true, "100", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_arrowheads_rondel", "10", "material", "", "metal", "Light", true, "100", false, "uncommon", "3"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_arrowheads_sawtooth", "10", "material", "", "metal", "Light", true, "100", false, "uncommon", "3"));

        table.Add(BuildStatsRow(headers, hasTrailing, "crar_charredtip_arrows", "1", "ammo", "", "wood", "Light", false, "20", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_charredtip_bolts", "1", "ammo", "", "wood", "Light", false, "20", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_gluetipped_arrows", "3", "ammo", "", "wood", "Light", false, "20", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_gluetipped_bolts", "3", "ammo", "", "wood", "Light", false, "20", false, "common"));

        table.Add(BuildStatsRow(headers, hasTrailing, "crar_fragile_leafshaped_arrows", "3", "ammo", "", "wood", "Light", false, "20", false, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_fragile_broadhead_arrows", "5", "ammo", "", "wood", "Light", false, "20", false, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_fragile_bodkin_arrows", "5", "ammo", "", "wood", "Light", false, "20", false, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_fragile_hammer_arrows", "5", "ammo", "", "wood", "Light", false, "20", false, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_fragile_leafshaped_bolts", "3", "ammo", "", "wood", "Light", false, "20", false, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_fragile_broadhead_bolts", "5", "ammo", "", "wood", "Light", false, "20", false, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_fragile_bodkin_bolts", "5", "ammo", "", "wood", "Light", false, "20", false, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_fragile_hammer_bolts", "5", "ammo", "", "wood", "Light", false, "20", false, "special"));

        table.Add(BuildStatsRow(headers, hasTrailing, "crar_hammer_arrows", "6", "ammo", "", "wood", "Light", false, "20", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_hammer_bolts", "6", "ammo", "", "wood", "Light", false, "20", false, "common"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_rondel_arrows", "12", "ammo", "", "wood", "Light", false, "20", false, "uncommon", "3"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_rondel_bolts", "12", "ammo", "", "wood", "Light", false, "20", false, "uncommon", "3"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_sawtooth_arrows", "12", "ammo", "", "wood", "Light", false, "20", false, "uncommon", "3"));
        table.Add(BuildStatsRow(headers, hasTrailing, "crar_sawtooth_bolts", "12", "ammo", "", "wood", "Light", false, "20", false, "uncommon", "3"));

        table.Add(BuildStatsRow(headers, hasTrailing, "recipe_crar_hideglue", "80", "schematic", "", "paper", "Very Light", false, "", true, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "recipe_crar_gluetipped_arrows", "100", "schematic", "", "paper", "Very Light", false, "", true, "special"));
        table.Add(BuildStatsRow(headers, hasTrailing, "recipe_crar_gluetipped_bolts", "100", "schematic", "", "paper", "Very Light", false, "", true, "special"));

        ModLoader.SetTable(table, VanillaSymbols.TableItemsStats);
    }

    private static string BuildStatsRow(
        string[] headers,
        bool hasTrailing,
        string id,
        string price,
        string cat,
        string subcat,
        string material,
        string weight,
        bool purse,
        string stack,
        bool dropsOnce,
        string tags,
        string tier = "")
    {
        var cells = new string[headers.Length];
        for (int i = 0; i < cells.Length; i++)
            cells[i] = string.Empty;

        SetCol(headers, cells, "id", id);
        SetCol(headers, cells, "Price", price);
        if (!string.IsNullOrEmpty(tier)) SetCol(headers, cells, "tier", tier);
        SetCol(headers, cells, "Cat", cat);
        SetCol(headers, cells, "Subcat", subcat);
        SetCol(headers, cells, "Material", material);
        SetCol(headers, cells, "Weight", weight);
        if (purse) SetCol(headers, cells, "purse", "1");
        if (!string.IsNullOrEmpty(stack)) SetCol(headers, cells, "stack", stack);
        if (dropsOnce) SetCol(headers, cells, "dropsOnce", "1");
        if (!string.IsNullOrEmpty(tags)) SetCol(headers, cells, "tags", tags);

        if (hasTrailing && cells.Length > 1)
            cells[cells.Length - 1] = string.Empty;

        return string.Join(";", cells);
    }

    private static void SetCol(string[] headers, string[] cells, string colName, string val)
    {
        for (int i = 0; i < headers.Length; i++)
        {
            if (string.Equals(headers[i].Trim(), colName, StringComparison.Ordinal))
            {
                cells[i] = val;
                return;
            }
        }
    }

    private static void PatchRecipesCraftTable()
    {
        List<string> table = ModLoader.GetTable(VanillaSymbols.TableRecipesCraft)
            ?? throw new InvalidOperationException($"[CrAr] Failed to load vanilla table '{VanillaSymbols.TableRecipesCraft}'.");

        table.RemoveAll(row => row.StartsWith("crar_", StringComparison.Ordinal));

        int otherIdx = table.FindIndex(row => row.StartsWith(VanillaSymbols.TableRecipesOtherHeader, StringComparison.Ordinal));
        if (otherIdx < 0)
            throw new InvalidOperationException($"[CrAr] Could not find '{VanillaSymbols.TableRecipesOtherHeader}' marker in '{VanillaSymbols.TableRecipesCraft}'.");

        var rows = new List<string>
        {
            "crar_hideglue;advanced;craftkit, workbench;hide;-;-;-;-;1;15;Trade;",
            "crar_gluetipped_arrows;advanced;craftkit, workbench;campfire_kit;crar_hideglue*10;crar_feathers*10;-;-;10;20;Trade;",
            "crar_gluetipped_bolts;advanced;craftkit, workbench;campfire_kit;crar_hideglue*10;crar_feathers*10;-;-;10;20;Trade;",
        };

        table.InsertRange(otherIdx, rows);
        ModLoader.SetTable(table, VanillaSymbols.TableRecipesCraft);
    }

    private static void PatchTextSectionTable(string tableScriptName, string[] keysToInsert, LocalizationBundle localization)
    {
        List<string> table = ModLoader.GetTable(tableScriptName)
            ?? throw new InvalidOperationException($"[CrAr] Failed to load vanilla table '{tableScriptName}'.");

        if (table.Count == 0)
            throw new InvalidOperationException($"[CrAr] Vanilla table '{tableScriptName}' is empty.");

        string headerRow = table[0];
        string[] headerColumns = headerRow.Split(';');
        bool hasTrailingDelimiter = headerRow.EndsWith(";", StringComparison.Ordinal);

        table.RemoveAll(row => row.StartsWith(ModConstants.ModTagLower + "_", StringComparison.Ordinal));

        var rowsToInsert = new List<string>(keysToInsert.Length);
        foreach (string key in keysToInsert)
        {
            rowsToInsert.Add(localization.BuildTableRow(key, key, headerColumns, hasTrailingDelimiter));
        }

        InsertBeforeMarker(table, VanillaSymbols.TableTextEndMarker, rowsToInsert, tableScriptName);
        ModLoader.SetTable(table, tableScriptName);
    }

    private static void InsertBeforeMarker(List<string> table, string markerPrefix, List<string> rowsToInsert, string tableName)
    {
        int idx = table.FindIndex(row => row.StartsWith(markerPrefix, StringComparison.Ordinal));
        if (idx < 0)
            throw new InvalidOperationException($"[CrAr] Could not find '{markerPrefix}' marker in '{tableName}'.");
        table.InsertRange(idx, rowsToInsert);
    }

    private static void ConfigureSprites()
    {
        string[] invSprites =
        {
            "s_inv_crar_charredtip_arrows",
            "s_inv_crar_charredtip_bolts",
            "s_inv_crar_gluetipped_arrows",
            "s_inv_crar_gluetipped_bolts",
            "s_inv_crar_fragile_leafshaped_arrows",
            "s_inv_crar_fragile_broadhead_arrows",
            "s_inv_crar_fragile_bodkin_arrows",
            "s_inv_crar_fragile_hammer_arrows",
            "s_inv_crar_fragile_leafshaped_bolts",
            "s_inv_crar_fragile_broadhead_bolts",
            "s_inv_crar_fragile_bodkin_bolts",
            "s_inv_crar_fragile_hammer_bolts",
            "s_inv_crar_hammer_arrows",
            "s_inv_crar_hammer_bolts",
            "s_inv_crar_rondel_arrows",
            "s_inv_crar_rondel_bolts",
            "s_inv_crar_sawtooth_arrows",
            "s_inv_crar_sawtooth_bolts",
            "s_inv_crar_hideglue",
            "s_inv_crar_feathers",
            "s_inv_crar_arrowheads_leafshaped",
            "s_inv_crar_arrowheads_broadhead",
            "s_inv_crar_arrowheads_bodkin",
            "s_inv_crar_arrowheads_hammer",
            "s_inv_crar_arrowheads_rondel",
            "s_inv_crar_arrowheads_sawtooth",
            "s_inv_recipe_crar_hideglue",
            "s_inv_recipe_crar_gluetipped_arrows",
            "s_inv_recipe_crar_gluetipped_bolts",
        };
        foreach (string sprName in invSprites)
        {
            ConfigureSprite(sprName, 0, 0, 15, true);
        }

        string[] lootSprites =
        {
            "s_loot_crar_charredtip_arrows",
            "s_loot_crar_charredtip_bolts",
            "s_loot_crar_gluetipped_arrows",
            "s_loot_crar_gluetipped_bolts",
            "s_loot_crar_fragile_leafshaped_arrows",
            "s_loot_crar_fragile_broadhead_arrows",
            "s_loot_crar_fragile_bodkin_arrows",
            "s_loot_crar_fragile_hammer_arrows",
            "s_loot_crar_fragile_leafshaped_bolts",
            "s_loot_crar_fragile_broadhead_bolts",
            "s_loot_crar_fragile_bodkin_bolts",
            "s_loot_crar_fragile_hammer_bolts",
            "s_loot_crar_hammer_arrows",
            "s_loot_crar_hammer_bolts",
            "s_loot_crar_rondel_arrows",
            "s_loot_crar_rondel_bolts",
            "s_loot_crar_sawtooth_arrows",
            "s_loot_crar_sawtooth_bolts",
            "s_loot_crar_hideglue",
            "s_loot_crar_feathers",
            "s_loot_crar_arrowheads_generic",
        };
        foreach (string sprName in lootSprites)
        {
            ConfigureSprite(sprName, 0, 0, 0, false);
        }

        string[] lootSchematicSprites =
        {
            "s_loot_recipe_crar_hideglue",
            "s_loot_recipe_crar_gluetipped_arrows",
            "s_loot_recipe_crar_gluetipped_bolts",
        };
        foreach (string sprName in lootSchematicSprites)
        {
            ConfigureSprite(sprName, 7, 5, 0, false);
        }

        string[] shootSprites =
        {
            "s_crar_charredtip_arrow_shoot",
            "s_crar_charredtip_bolt_shoot",
            "s_crar_gluetipped_arrow_shoot",
            "s_crar_gluetipped_bolt_shoot",
            "s_crar_fragile_leafshaped_arrow_shoot",
            "s_crar_fragile_broadhead_arrow_shoot",
            "s_crar_fragile_bodkin_arrow_shoot",
            "s_crar_fragile_hammer_arrow_shoot",
            "s_crar_fragile_leafshaped_bolt_shoot",
            "s_crar_fragile_broadhead_bolt_shoot",
            "s_crar_fragile_bodkin_bolt_shoot",
            "s_crar_fragile_hammer_bolt_shoot",
            "s_crar_hammer_arrow_shoot",
            "s_crar_hammer_bolt_shoot",
            "s_crar_rondel_arrow_shoot",
            "s_crar_rondel_bolt_shoot",
            "s_crar_sawtooth_arrow_shoot",
            "s_crar_sawtooth_bolt_shoot",
        };
        foreach (string sprName in shootSprites)
        {
            ConfigureSprite(sprName, 20, 9, 1, true);
        }

        string[] usedArrowSprites =
        {
            "s_crar_charredtip_arrow_used",
            "s_crar_gluetipped_arrow_used",
            "s_crar_fragile_leafshaped_arrow_used",
            "s_crar_fragile_broadhead_arrow_used",
            "s_crar_fragile_bodkin_arrow_used",
            "s_crar_fragile_hammer_arrow_used",
            "s_crar_hammer_arrow_used",
            "s_crar_rondel_arrow_used",
            "s_crar_sawtooth_arrow_used",
        };
        foreach (string sprName in usedArrowSprites)
        {
            ConfigureSprite(sprName, 15, 9, 1, true);
        }

        string[] usedBoltSprites =
        {
            "s_crar_charredtip_bolt_used",
            "s_crar_gluetipped_bolt_used",
            "s_crar_fragile_leafshaped_bolt_used",
            "s_crar_fragile_broadhead_bolt_used",
            "s_crar_fragile_bodkin_bolt_used",
            "s_crar_fragile_hammer_bolt_used",
            "s_crar_hammer_bolt_used",
            "s_crar_rondel_bolt_used",
            "s_crar_sawtooth_bolt_used",
        };
        foreach (string sprName in usedBoltSprites)
        {
            ConfigureSprite(sprName, 13, 9, 1, true);
        }

        string[] quivertailPrefixes =
        {
            "s_inv_quivertail_arrows_charredtip_",
            "s_inv_quivertail_arrows_gluetipped_",
            "s_inv_quivertail_arrows_fragile_leafshaped_",
            "s_inv_quivertail_arrows_fragile_broadhead_",
            "s_inv_quivertail_arrows_fragile_bodkin_",
            "s_inv_quivertail_arrows_fragile_hammer_",
            "s_inv_quivertail_arrows_hammer_",
            "s_inv_quivertail_arrows_rondel_",
            "s_inv_quivertail_arrows_sawtooth_",
            "s_inv_quivertail_bolts_charredtip_",
            "s_inv_quivertail_bolts_gluetipped_",
            "s_inv_quivertail_bolts_fragile_leafshaped_",
            "s_inv_quivertail_bolts_fragile_broadhead_",
            "s_inv_quivertail_bolts_fragile_bodkin_",
            "s_inv_quivertail_bolts_fragile_hammer_",
            "s_inv_quivertail_bolts_hammer_",
            "s_inv_quivertail_bolts_rondel_",
            "s_inv_quivertail_bolts_sawtooth_",
        };
        string[] quivertailSlots = { "2_1", "2_2", "3_1", "3_2", "3_3", "4_1", "4_2", "4_3", "4_4" };
        foreach (string prefix in quivertailPrefixes)
        {
            foreach (string slot in quivertailSlots)
            {
                string importedName = prefix + slot.Replace("_", "x");
                string runtimeName = prefix + slot;
                UndertaleSprite spr = ConfigureSprite(importedName, 0, 0, 0, false);
                spr.Name = DataLoader.data.Strings.MakeString(runtimeName);
            }
        }
    }

    private static UndertaleSprite ConfigureSprite(string spriteName, int originX, int originY, float speed, bool gms2)
    {
        UndertaleSprite spr = Msl.GetSprite(spriteName);
        spr.OriginX = originX;
        spr.OriginY = originY;
        if (gms2)
        {
            spr.IsSpecialType = true;
            spr.SVersion = 3;
            spr.GMS2PlaybackSpeed = speed;
            spr.GMS2PlaybackSpeedType = AnimSpeedType.FramesPerSecond;
        }
        return spr;
    }

    private void RegisterCustomObjects()
    {
        // Materials
        UndertaleGameObject hideglueObj = Msl.AddObject("o_inv_crar_hideglue", "s_inv_crar_hideglue", "o_inv_consum_passive", true, true, true);
        hideglueObj.CollisionShape = CollisionShapeFlags.Circle;
        Msl.AddNewEvent(hideglueObj, ModFiles.GetCode("o_inv_crar_hideglue_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(hideglueObj, ModFiles.GetCode("o_inv_crar_propstack_Step_0.gml"), EventType.Step, 0);

        UndertaleGameObject lootHideglueObj = Msl.AddObject("o_loot_crar_hideglue", "s_loot_crar_hideglue", "o_consument_loot", true, false, true);
        lootHideglueObj.CollisionShape = CollisionShapeFlags.Circle;

        UndertaleGameObject feathersObj = Msl.AddObject("o_inv_crar_feathers", "s_inv_crar_feathers", "o_inv_consum_passive", true, true, true);
        feathersObj.CollisionShape = CollisionShapeFlags.Circle;
        Msl.AddNewEvent(feathersObj, ModFiles.GetCode("o_inv_crar_feathers_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(feathersObj, ModFiles.GetCode("o_inv_crar_feathers_Step_0.gml"), EventType.Step, 0);

        UndertaleGameObject lootFeathersObj = Msl.AddObject("o_loot_crar_feathers", "s_loot_crar_feathers", "o_consument_loot", true, false, true);
        lootFeathersObj.CollisionShape = CollisionShapeFlags.Circle;

        UndertaleGameObject feathersGrowObj = Msl.AddObject("o_crar_feathersGrow", "s_loot_crar_feathers", "o_stickGrow", true, false, true);
        feathersGrowObj.CollisionShape = CollisionShapeFlags.Circle;

        // Arrowheads parent + 3 variants (Create_0 attached after all ammo objects exist)
        UndertaleGameObject ahParent = Msl.AddObject("o_inv_crar_arrowheads_parent", "", "o_inv_consum_passive", true, true, true);
        ahParent.CollisionShape = CollisionShapeFlags.Circle;
        Msl.AddNewEvent(ahParent, ModFiles.GetCode("o_inv_crar_arrowheads_parent_Step_0.gml"), EventType.Step, 0);

        AddArrowheadVariant("leafshaped");
        AddArrowheadVariant("broadhead");
        AddArrowheadVariant("bodkin");
        AddArrowheadVariant("hammer");
        AddArrowheadVariant("rondel");
        AddArrowheadVariant("sawtooth");

        // Custom ammo types (Create_0 attached after scr_crar_* where needed, or directly for stat-only items)
        AddAmmoBundle("o_inv_crar_charredtip_arrows", "o_loot_crar_charredtip_arrows", "o_crar_charredtip_arrow_used",
            "s_inv_crar_charredtip_arrows", "s_loot_crar_charredtip_arrows", "s_crar_charredtip_arrow_used",
            "o_inv_arrows_parent", "o_inv_crar_charredtip_arrows_Create_0.gml");

        AddAmmoBundle("o_inv_crar_charredtip_bolts", "o_loot_crar_charredtip_bolts", "o_crar_charredtip_bolt_used",
            "s_inv_crar_charredtip_bolts", "s_loot_crar_charredtip_bolts", "s_crar_charredtip_bolt_used",
            "o_inv_bolts_parent", "o_inv_crar_charredtip_bolts_Create_0.gml");

        AddAmmoBundle("o_inv_crar_gluetipped_arrows", "o_loot_crar_gluetipped_arrows", "o_crar_gluetipped_arrow_used",
            "s_inv_crar_gluetipped_arrows", "s_loot_crar_gluetipped_arrows", "s_crar_gluetipped_arrow_used",
            "o_inv_arrows_parent", "o_inv_crar_gluetipped_arrows_Create_0.gml");

        AddAmmoBundle("o_inv_crar_gluetipped_bolts", "o_loot_crar_gluetipped_bolts", "o_crar_gluetipped_bolt_used",
            "s_inv_crar_gluetipped_bolts", "s_loot_crar_gluetipped_bolts", "s_crar_gluetipped_bolt_used",
            "o_inv_bolts_parent", "o_inv_crar_gluetipped_bolts_Create_0.gml");

        AddAmmoBundle("o_inv_crar_fragile_leafshaped_arrows", "o_loot_crar_fragile_leafshaped_arrows", "o_crar_fragile_leafshaped_arrow_used",
            "s_inv_crar_fragile_leafshaped_arrows", "s_loot_crar_fragile_leafshaped_arrows", "s_crar_fragile_leafshaped_arrow_used",
            "o_inv_arrows_parent", null);

        AddAmmoBundle("o_inv_crar_fragile_broadhead_arrows", "o_loot_crar_fragile_broadhead_arrows", "o_crar_fragile_broadhead_arrow_used",
            "s_inv_crar_fragile_broadhead_arrows", "s_loot_crar_fragile_broadhead_arrows", "s_crar_fragile_broadhead_arrow_used",
            "o_inv_arrows_parent", "o_inv_crar_fragile_broadhead_arrows_Create_0.gml");

        AddAmmoBundle("o_inv_crar_fragile_bodkin_arrows", "o_loot_crar_fragile_bodkin_arrows", "o_crar_fragile_bodkin_arrow_used",
            "s_inv_crar_fragile_bodkin_arrows", "s_loot_crar_fragile_bodkin_arrows", "s_crar_fragile_bodkin_arrow_used",
            "o_inv_arrows_parent", "o_inv_crar_fragile_bodkin_arrows_Create_0.gml");

        AddAmmoBundle("o_inv_crar_fragile_leafshaped_bolts", "o_loot_crar_fragile_leafshaped_bolts", "o_crar_fragile_leafshaped_bolt_used",
            "s_inv_crar_fragile_leafshaped_bolts", "s_loot_crar_fragile_leafshaped_bolts", "s_crar_fragile_leafshaped_bolt_used",
            "o_inv_bolts_parent", null);

        AddAmmoBundle("o_inv_crar_fragile_broadhead_bolts", "o_loot_crar_fragile_broadhead_bolts", "o_crar_fragile_broadhead_bolt_used",
            "s_inv_crar_fragile_broadhead_bolts", "s_loot_crar_fragile_broadhead_bolts", "s_crar_fragile_broadhead_bolt_used",
            "o_inv_bolts_parent", "o_inv_crar_fragile_broadhead_bolts_Create_0.gml");

        AddAmmoBundle("o_inv_crar_fragile_bodkin_bolts", "o_loot_crar_fragile_bodkin_bolts", "o_crar_fragile_bodkin_bolt_used",
            "s_inv_crar_fragile_bodkin_bolts", "s_loot_crar_fragile_bodkin_bolts", "s_crar_fragile_bodkin_bolt_used",
            "o_inv_bolts_parent", "o_inv_crar_fragile_bodkin_bolts_Create_0.gml");

        AddAmmoBundle("o_inv_crar_hammer_arrows", "o_loot_crar_hammer_arrows", "o_crar_hammer_arrow_used",
            "s_inv_crar_hammer_arrows", "s_loot_crar_hammer_arrows", "s_crar_hammer_arrow_used",
            "o_inv_arrows_parent", "o_inv_crar_hammer_arrows_Create_0.gml");

        AddAmmoBundle("o_inv_crar_hammer_bolts", "o_loot_crar_hammer_bolts", "o_crar_hammer_bolt_used",
            "s_inv_crar_hammer_bolts", "s_loot_crar_hammer_bolts", "s_crar_hammer_bolt_used",
            "o_inv_bolts_parent", "o_inv_crar_hammer_bolts_Create_0.gml");

        AddAmmoBundle("o_inv_crar_fragile_hammer_arrows", "o_loot_crar_fragile_hammer_arrows", "o_crar_fragile_hammer_arrow_used",
            "s_inv_crar_fragile_hammer_arrows", "s_loot_crar_fragile_hammer_arrows", "s_crar_fragile_hammer_arrow_used",
            "o_inv_arrows_parent", "o_inv_crar_hammer_arrows_Create_0.gml");

        AddAmmoBundle("o_inv_crar_fragile_hammer_bolts", "o_loot_crar_fragile_hammer_bolts", "o_crar_fragile_hammer_bolt_used",
            "s_inv_crar_fragile_hammer_bolts", "s_loot_crar_fragile_hammer_bolts", "s_crar_fragile_hammer_bolt_used",
            "o_inv_bolts_parent", "o_inv_crar_hammer_bolts_Create_0.gml");

        AddAmmoBundle("o_inv_crar_rondel_arrows", "o_loot_crar_rondel_arrows", "o_crar_rondel_arrow_used",
            "s_inv_crar_rondel_arrows", "s_loot_crar_rondel_arrows", "s_crar_rondel_arrow_used",
            "o_inv_arrows_parent", "o_inv_crar_rondel_arrows_Create_0.gml");

        AddAmmoBundle("o_inv_crar_rondel_bolts", "o_loot_crar_rondel_bolts", "o_crar_rondel_bolt_used",
            "s_inv_crar_rondel_bolts", "s_loot_crar_rondel_bolts", "s_crar_rondel_bolt_used",
            "o_inv_bolts_parent", "o_inv_crar_rondel_bolts_Create_0.gml");

        AddAmmoBundle("o_inv_crar_sawtooth_arrows", "o_loot_crar_sawtooth_arrows", "o_crar_sawtooth_arrow_used",
            "s_inv_crar_sawtooth_arrows", "s_loot_crar_sawtooth_arrows", "s_crar_sawtooth_arrow_used",
            "o_inv_arrows_parent", "o_inv_crar_sawtooth_arrows_Create_0.gml");

        AddAmmoBundle("o_inv_crar_sawtooth_bolts", "o_loot_crar_sawtooth_bolts", "o_crar_sawtooth_bolt_used",
            "s_inv_crar_sawtooth_bolts", "s_loot_crar_sawtooth_bolts", "s_crar_sawtooth_bolt_used",
            "o_inv_bolts_parent", "o_inv_crar_sawtooth_bolts_Create_0.gml");

        // Schematics
        UndertaleGameObject recGlue = Msl.AddObject("o_inv_recipe_crar_hideglue", "s_inv_recipe_crar_hideglue", "o_inv_recipes_craft", true, true, true);
        recGlue.CollisionShape = CollisionShapeFlags.Circle;
        Msl.AddNewEvent(recGlue, ModFiles.GetCode("o_inv_recipe_crar_hideglue_Create_0.gml"), EventType.Create, 0);
        UndertaleGameObject lootRecGlue = Msl.AddObject("o_loot_recipe_crar_hideglue", "s_loot_recipe_crar_hideglue", "o_loot_recipes_craft", true, false, true);
        lootRecGlue.CollisionShape = CollisionShapeFlags.Circle;

        UndertaleGameObject recGlueArr = Msl.AddObject("o_inv_recipe_crar_gluetipped_arrows", "s_inv_recipe_crar_gluetipped_arrows", "o_inv_recipes_craft", true, true, true);
        recGlueArr.CollisionShape = CollisionShapeFlags.Circle;
        UndertaleGameObject lootRecGlueArr = Msl.AddObject("o_loot_recipe_crar_gluetipped_arrows", "s_loot_recipe_crar_gluetipped_arrows", "o_loot_recipes_craft", true, false, true);
        lootRecGlueArr.CollisionShape = CollisionShapeFlags.Circle;

        UndertaleGameObject recGlueBlt = Msl.AddObject("o_inv_recipe_crar_gluetipped_bolts", "s_inv_recipe_crar_gluetipped_bolts", "o_inv_recipes_craft", true, true, true);
        recGlueBlt.CollisionShape = CollisionShapeFlags.Circle;
        UndertaleGameObject lootRecGlueBlt = Msl.AddObject("o_loot_recipe_crar_gluetipped_bolts", "s_loot_recipe_crar_gluetipped_bolts", "o_loot_recipes_craft", true, false, true);
        lootRecGlueBlt.CollisionShape = CollisionShapeFlags.Circle;

        // Settings UI widgets
        UndertaleGameObject cbObj = Msl.AddObject("o_checkbox_crar_setting", "s_point", "o_checkbox", true, false, true);
        Msl.AddNewEvent(cbObj, ModFiles.GetCode("o_checkbox_crar_setting_Create_0.gml"), EventType.Create, 0);

        UndertaleGameObject sliderObj = Msl.AddObject("o_slider_crar_setting", "s_music_slide", "o_slider", true, false, true);
        Msl.AddNewEvent(sliderObj, ModFiles.GetCode("o_slider_crar_setting_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(sliderObj, ModFiles.GetCode("o_slider_crar_setting_Step_0.gml"), EventType.Step, 0);
        Msl.AddNewEvent(sliderObj, ModFiles.GetCode("o_slider_crar_setting_CleanUp_0.gml"), EventType.CleanUp, 0);

        UndertaleGameObject comboObj = Msl.AddObject("o_combobox_crar_dmgtype", "s_point", "o_combobox", true, false, true);
        Msl.AddNewEvent(comboObj, ModFiles.GetCode("o_combobox_crar_dmgtype_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(comboObj, ModFiles.GetCode("o_combobox_crar_dmgtype_Other_24.gml"), EventType.Other, 24);
        Msl.AddNewEvent(comboObj, ModFiles.GetCode("o_combobox_crar_dmgtype_Step_0.gml"), EventType.Step, 0);
        Msl.AddNewEvent(comboObj, ModFiles.GetCode("o_combobox_crar_dmgtype_CleanUp_0.gml"), EventType.CleanUp, 0);

        UndertaleGameObject toggleAdvBtnObj = Msl.AddObject("o_button_crar_toggle_adv", "s_point", "o_button", true, false, true);
        Msl.AddNewEvent(toggleAdvBtnObj, ModFiles.GetCode("o_button_crar_toggle_adv_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(toggleAdvBtnObj, ModFiles.GetCode("o_button_crar_toggle_adv_Draw_0.gml"), EventType.Draw, 0);
        Msl.AddNewEvent(toggleAdvBtnObj, ModFiles.GetCode("o_button_crar_toggle_adv_Step_0.gml"), EventType.Step, 0);
        Msl.AddNewEvent(toggleAdvBtnObj, ModFiles.GetCode("o_button_crar_toggle_adv_CleanUp_0.gml"), EventType.CleanUp, 0);
    }

    private void AddArrowheadVariant(string variant)
    {
        UndertaleGameObject invObj = Msl.AddObject(
            "o_inv_crar_arrowheads_" + variant,
            "s_inv_crar_arrowheads_" + variant,
            "o_inv_crar_arrowheads_parent",
            true, true, true);
        invObj.CollisionShape = CollisionShapeFlags.Circle;

        UndertaleGameObject lootObj = Msl.AddObject(
            "o_loot_crar_arrowheads_" + variant,
            "s_loot_crar_arrowheads_generic",
            "o_consument_loot",
            true, false, true);
        lootObj.CollisionShape = CollisionShapeFlags.Circle;
    }

    private void AddAmmoBundle(
        string invName,
        string lootName,
        string usedName,
        string invSprite,
        string lootSprite,
        string usedSprite,
        string invParent,
        string? invCreateFile)
    {
        UndertaleGameObject invObj = Msl.AddObject(invName, invSprite, invParent, true, true, true);
        invObj.CollisionShape = CollisionShapeFlags.Circle;
        if (!string.IsNullOrEmpty(invCreateFile))
        {
            Msl.AddNewEvent(invObj, ModFiles.GetCode(invCreateFile), EventType.Create, 0);
        }

        UndertaleGameObject lootObj = Msl.AddObject(lootName, lootSprite, "o_loot_arrows_parent", true, false, true);
        lootObj.CollisionShape = CollisionShapeFlags.Circle;
        Msl.AddNewEvent(lootObj, ModFiles.GetCode("o_loot_crar_ammo_Create_0.gml"), EventType.Create, 0);

        UndertaleGameObject usedObj = Msl.AddObject(usedName, usedSprite, lootName, true, false, true);
        usedObj.CollisionShape = CollisionShapeFlags.Box;
        Msl.AddNewEvent(usedObj, ModFiles.GetCode("o_crar_used_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent(usedObj, ModFiles.GetCode("o_crar_used_Draw_0.gml"), EventType.Draw, 0);
    }

    private void RegisterGmlFunctions(PatchConfig config, LootEconomyConfig lootConfig)
    {
        // Leaf helpers first
        AddTemplatedFunction("scr_crar_settings_load.gml", "scr_crar_settings_load", config);
        AddTemplatedFunction("scr_crar_settings_save.gml", "scr_crar_settings_save", config);
        AddPlainFunction("scr_crar_sync_arrowhead_flags.gml", "scr_crar_sync_arrowhead_flags");
        AddPlainFunction("scr_crar_refresh_bolt_maps.gml", "scr_crar_refresh_bolt_maps");
        AddPlainFunction("scr_crar_apply_runtime_settings.gml", "scr_crar_apply_runtime_settings");
        AddTemplatedFunction("scr_crar_settings_reset.gml", "scr_crar_settings_reset", config);
        AddTemplatedFunction("scr_crar_register_missile_data.gml", "scr_crar_register_missile_data", config);
        AddPlainFunction("scr_crar_init.gml", "scr_crar_init");

        AddPlainFunction("scr_crar_ammo_meta_get.gml", "scr_crar_ammo_meta_get");
        AddPlainFunction("scr_crar_has_blade.gml", "scr_crar_has_blade");
        AddPlainFunction("scr_crar_is_available_owner.gml", "scr_crar_is_available_owner");
        AddPlainFunction("scr_crar_count_lootlist_item.gml", "scr_crar_count_lootlist_item");
        AddPlainFunction("scr_crar_consume_lootlist_item.gml", "scr_crar_consume_lootlist_item");
        AddPlainFunction("scr_crar_count_player_item.gml", "scr_crar_count_player_item");
        AddPlainFunction("scr_crar_consume_player_item.gml", "scr_crar_consume_player_item");
        AddPlainFunction("scr_crar_add_item_stacked.gml", "scr_crar_add_item_stacked");
        AddPlainFunction("scr_crar_drop_loot_stack.gml", "scr_crar_drop_loot_stack");

        AddPlainFunction("scr_crar_get_active_ammo_name.gml", "scr_crar_get_active_ammo_name");
        AddPlainFunction("scr_crar_ammo_is_gluetipped.gml", "scr_crar_ammo_is_gluetipped");
        AddPlainFunction("scr_crar_get_ammo_dmgtype.gml", "scr_crar_get_ammo_dmgtype");
        AddPlainFunction("scr_crar_calc_survival_chance.gml", "scr_crar_calc_survival_chance");
        AddPlainFunction("scr_crar_is_bouncing_ammo.gml", "scr_crar_is_bouncing_ammo");
        AddPlainFunction("scr_crar_on_arrow_break.gml", "scr_crar_on_arrow_break");

        AddPlainFunction("scr_crar_pluck_feathers.gml", "scr_crar_pluck_feathers");
        AddPlainFunction("scr_crar_make_charred.gml", "scr_crar_make_charred");
        AddPlainFunction("scr_crar_glue_arrowheads.gml", "scr_crar_glue_arrowheads");
        AddPlainFunction("scr_crar_strip_tips.gml", "scr_crar_strip_tips");
        AddPlainFunction("scr_crar_context_menu_build.gml", "scr_crar_context_menu_build");
        AddPlainFunction("scr_crar_context_menu_exec.gml", "scr_crar_context_menu_exec");

        AddPlainFunction("scr_crar_craft_hideglue_check.gml", "scr_crar_craft_hideglue_check");
        AddTemplatedFunction("scr_crar_craft_hideglue_exec.gml", "scr_crar_craft_hideglue_exec", config);
        AddPlainFunction("scr_crar_strip_color_tags.gml", "scr_crar_strip_color_tags");
        AddPlainFunction("scr_crar_draw_component_text.gml", "scr_crar_draw_component_text");
        AddPlainFunction("scr_crar_recipe_check_stacks.gml", "scr_crar_recipe_check_stacks");
        AddPlainFunction("scr_crar_craft_glueammo_exec.gml", "scr_crar_craft_glueammo_exec");

        AddPlainFunction("scr_crar_add_trade_stack.gml", "scr_crar_add_trade_stack");
        AddPlainFunction("scr_crar_is_unsellable.gml", "scr_crar_is_unsellable");
        AddPlainFunction("scr_crar_adjust_trade_price.gml", "scr_crar_adjust_trade_price");
        Msl.AddFunction(lootConfig.BuildTraderStockGml(), "scr_crar_trader_stock");
        AddPlainFunction("scr_crar_on_trader_restocked.gml", "scr_crar_on_trader_restocked");
        Msl.AddFunction(lootConfig.BuildContainerLootBonusGml(), "scr_crar_loot_table_bonus");
        Msl.AddFunction(lootConfig.BuildEnemyLootDropGml(), "scr_crar_enemy_loot_drop");

        Msl.AddFunction(lootConfig.ApplyWorldTemplate(ModFiles.GetCode("scr_crar_bird_spawn_feather.gml")), "scr_crar_bird_spawn_feather");
        Msl.AddFunction(lootConfig.ApplyWorldTemplate(ModFiles.GetCode("scr_crar_loot_chickencoop.gml")), "scr_crar_loot_chickencoop");
        Msl.AddFunction(lootConfig.ApplyWorldTemplate(ModFiles.GetCode("scr_crar_on_coop_egg_added.gml")), "scr_crar_on_coop_egg_added");
        Msl.AddFunction(lootConfig.ApplyWorldTemplate(ModFiles.GetCode("scr_crar_on_wild_nest_harvested.gml")), "scr_crar_on_wild_nest_harvested");

        AddPlainFunction("scr_crar_add_checkbox.gml", "scr_crar_add_checkbox");
        AddPlainFunction("scr_crar_add_slider.gml", "scr_crar_add_slider");
        AddPlainFunction("scr_crar_add_dmgtype_combobox.gml", "scr_crar_add_dmgtype_combobox");
        AddPlainFunction("scr_crar_add_toggle_adv_button.gml", "scr_crar_add_toggle_adv_button");

        string settingsUiGml = ModFiles.GetCode("scr_crar_settings_ui.gml")
            .Replace("__CRAR_SETTINGS_UI_CONTROLS__", BuildSettingsUiControls());
        Msl.AddFunction(settingsUiGml, "scr_crar_settings_ui");
    }

    private static string BuildSettingsUiControls()
    {
        // Comment out any individual line below to hide that option from Settings -> MODS.
        var controls = new List<string>
        {
            "    scr_crar_add_checkbox(bodyContainer, uiDepth - 1, 0, \"crar_set_easy_sell\", \"crar_set_easy_sell_tip\", global.crar_arrowheads_easy_sell);",
            "    scr_crar_add_checkbox(bodyContainer, uiDepth - 1, 1, \"crar_set_in_purses\", \"crar_set_in_purses_tip\", global.crar_arrowheads_in_purses);",
            "    scr_crar_add_checkbox(bodyContainer, uiDepth - 1, 3, \"crar_set_t3_ammo_gated\", \"crar_set_t3_ammo_gated_tip\", global.crar_t3_ammo_gated);",
            "    scr_crar_add_toggle_adv_button(bodyContainer, uiDepth);",
            "    if (variable_global_exists(\"crar_show_advanced\") && global.crar_show_advanced)",
            "    {",
            "        scr_crar_add_checkbox(bodyContainer, uiDepth - 1, 2, \"crar_set_hide_charred_no_sticks\", \"crar_set_hide_charred_no_sticks_tip\", global.crar_hide_charred_no_sticks);",
            "        scr_crar_add_dmgtype_combobox(bodyContainer, uiDepth);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 0, \"crar_set_char_arr_min\", 0, 20, 20, global.crar_charred_arrows_min);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 1, \"crar_set_char_arr_max\", 0, 20, 20, global.crar_charred_arrows_max);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 2, \"crar_set_char_blt_min\", 0, 20, 20, global.crar_charred_bolts_min);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 3, \"crar_set_char_blt_max\", 0, 20, 20, global.crar_charred_bolts_max);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 4, \"crar_set_char_dmg\", -95, 50, 29, global.crar_charred_dmg);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 5, \"crar_set_char_ap\", -95, 50, 29, global.crar_charred_ap);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 6, \"crar_set_glue_arr_min\", 0, 20, 20, global.crar_glue_arrows_min);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 7, \"crar_set_glue_arr_max\", 0, 20, 20, global.crar_glue_arrows_max);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 8, \"crar_set_glue_blt_min\", 0, 20, 20, global.crar_glue_bolts_min);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 9, \"crar_set_glue_blt_max\", 0, 20, 20, global.crar_glue_bolts_max);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 10, \"crar_set_glue_dmg\", -95, 50, 29, global.crar_glue_dmg);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 11, \"crar_set_glue_ap\", -95, 50, 29, global.crar_glue_ap);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 12, \"crar_set_glue_acc\", -20, 30, 50, global.crar_glue_acc);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 13, \"crar_set_fragile_div\", 1, 10, 18, global.crar_fragile_break_divisor);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 14, \"crar_set_reg_tip_drop\", 0, 100, 200, global.crar_regular_tip_drop_chance);",
            "        scr_crar_add_slider(bodyContainer, headerWidth, uiDepth, 15, \"crar_set_frag_tip_drop\", 0, 100, 200, global.crar_fragile_tip_drop_chance);",
            "    }",
        };
        return string.Join("\n", controls);
    }

    private void AttachScriptDependentEvents()
    {
        Msl.AddNewEvent("o_inv_crar_arrowheads_parent", ModFiles.GetCode("o_inv_crar_arrowheads_parent_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent("o_inv_crar_arrowheads_leafshaped", ModFiles.GetCode("o_inv_crar_arrowheads_leafshaped_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent("o_inv_crar_arrowheads_broadhead", ModFiles.GetCode("o_inv_crar_arrowheads_broadhead_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent("o_inv_crar_arrowheads_bodkin", ModFiles.GetCode("o_inv_crar_arrowheads_bodkin_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent("o_inv_crar_arrowheads_hammer", ModFiles.GetCode("o_inv_crar_arrowheads_hammer_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent("o_inv_crar_arrowheads_rondel", ModFiles.GetCode("o_inv_crar_arrowheads_rondel_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent("o_inv_crar_arrowheads_sawtooth", ModFiles.GetCode("o_inv_crar_arrowheads_sawtooth_Create_0.gml"), EventType.Create, 0);

        Msl.AddNewEvent("o_loot_crar_feathers", ModFiles.GetCode("o_loot_crar_feathers_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent("o_loot_crar_hideglue", ModFiles.GetCode("o_loot_crar_hideglue_Create_0.gml"), EventType.Create, 0);
        Msl.AddNewEvent("o_crar_feathersGrow", ModFiles.GetCode("o_crar_feathersGrow_Create_0.gml"), EventType.Create, 0);

        string[] arrowheadVariants = { "leafshaped", "broadhead", "bodkin", "hammer", "rondel", "sawtooth" };
        string ahLootCreateGml = ModFiles.GetCode("o_loot_crar_arrowheads_Create_0.gml");
        string ahLootOther12Gml = ModFiles.GetCode("o_loot_crar_arrowheads_Other_12.gml");
        foreach (string variant in arrowheadVariants)
        {
            Msl.AddNewEvent("o_loot_crar_arrowheads_" + variant, ahLootCreateGml, EventType.Create, 0);
            Msl.AddNewEvent("o_loot_crar_arrowheads_" + variant, ahLootOther12Gml, EventType.Other, 12);
        }

        Msl.AddNewEvent("o_checkbox_crar_setting", ModFiles.GetCode("o_checkbox_crar_setting_Other_11.gml"), EventType.Other, 11);
        Msl.AddNewEvent("o_slider_crar_setting", ModFiles.GetCode("o_slider_crar_setting_Other_10.gml"), EventType.Other, 10);
        Msl.AddNewEvent("o_slider_crar_setting", ModFiles.GetCode("o_slider_crar_setting_Other_11.gml"), EventType.Other, 11);
        Msl.AddNewEvent("o_combobox_crar_dmgtype", ModFiles.GetCode("o_combobox_crar_dmgtype_Other_11.gml"), EventType.Other, 11);
        Msl.AddNewEvent("o_button_crar_toggle_adv", ModFiles.GetCode("o_button_crar_toggle_adv_Other_10.gml"), EventType.Other, 10);
    }

    private void AddPlainFunction(string gmlFileName, string functionName)
    {
        Msl.AddFunction(ModFiles.GetCode(gmlFileName), functionName);
    }

    private void AddTemplatedFunction(string gmlFileName, string functionName, PatchConfig config)
    {
        string gml = config.ApplyTemplate(ModFiles.GetCode(gmlFileName));
        Msl.AddFunction(gml, functionName);
    }

    private static void PatchVanillaHooks()
    {
        // 1. Boot init in o_dataLoader_Other_10
        Msl.LoadGML(VanillaSymbols.ObjectDataLoaderOther10)
            .MatchFrom("texture_prefetch(\"GUI\")")
            .InsertBelow("scr_crar_init();")
            .Save();

        // 2. Projectile & Quiver registration
        Msl.LoadGML(VanillaSymbols.ScriptDsInit)
            .MatchFrom("ds_map_add(global.missleData, \"o_inv_broadhead_bolts\", [4794, 5303, _broadhead_boltsMap, 6382, 4553])")
            .InsertBelow("    scr_crar_register_missile_data();")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectQuiverParentCreate0)
            .MatchFrom("ds_map_add(slot_data, \"o_inv_bodkin_arrows\", [\"s_inv_ba_\", 7063])")
            .InsertBelow(@"    ds_map_add(slot_data, ""o_inv_crar_charredtip_arrows"", [""s_inv_quivertail_arrows_charredtip_"", 7061]);
    ds_map_add(slot_data, ""o_inv_crar_gluetipped_arrows"", [""s_inv_quivertail_arrows_gluetipped_"", 7061]);
    ds_map_add(slot_data, ""o_inv_crar_fragile_leafshaped_arrows"", [""s_inv_quivertail_arrows_fragile_leafshaped_"", 7061]);
    ds_map_add(slot_data, ""o_inv_crar_fragile_broadhead_arrows"", [""s_inv_quivertail_arrows_fragile_broadhead_"", 7064]);
    ds_map_add(slot_data, ""o_inv_crar_fragile_bodkin_arrows"", [""s_inv_quivertail_arrows_fragile_bodkin_"", 7063]);
    ds_map_add(slot_data, ""o_inv_crar_fragile_hammer_arrows"", [""s_inv_quivertail_arrows_fragile_hammer_"", 7061]);
    ds_map_add(slot_data, ""o_inv_crar_hammer_arrows"", [""s_inv_quivertail_arrows_hammer_"", 7061]);
    ds_map_add(slot_data, ""o_inv_crar_rondel_arrows"", [""s_inv_quivertail_arrows_rondel_"", 7063]);
    ds_map_add(slot_data, ""o_inv_crar_sawtooth_arrows"", [""s_inv_quivertail_arrows_sawtooth_"", 7064]);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectBoltQuiverParentCreate0)
            .MatchFrom("ds_map_add(slot_data, \"o_inv_bodkin_bolts\", [\"s_inv_bb_\", 7067])")
            .InsertBelow(@"    ds_map_add(slot_data, ""o_inv_crar_charredtip_bolts"", [""s_inv_quivertail_bolts_charredtip_"", 7066]);
    ds_map_add(slot_data, ""o_inv_crar_gluetipped_bolts"", [""s_inv_quivertail_bolts_gluetipped_"", 7066]);
    ds_map_add(slot_data, ""o_inv_crar_fragile_leafshaped_bolts"", [""s_inv_quivertail_bolts_fragile_leafshaped_"", 7066]);
    ds_map_add(slot_data, ""o_inv_crar_fragile_broadhead_bolts"", [""s_inv_quivertail_bolts_fragile_broadhead_"", 7072]);
    ds_map_add(slot_data, ""o_inv_crar_fragile_bodkin_bolts"", [""s_inv_quivertail_bolts_fragile_bodkin_"", 7067]);
    ds_map_add(slot_data, ""o_inv_crar_fragile_hammer_bolts"", [""s_inv_quivertail_bolts_fragile_hammer_"", 7066]);
    ds_map_add(slot_data, ""o_inv_crar_hammer_bolts"", [""s_inv_quivertail_bolts_hammer_"", 7066]);
    ds_map_add(slot_data, ""o_inv_crar_rondel_bolts"", [""s_inv_quivertail_bolts_rondel_"", 7067]);
    ds_map_add(slot_data, ""o_inv_crar_sawtooth_bolts"", [""s_inv_quivertail_bolts_sawtooth_"", 7072]);")
            .Save();

        // 3. Modular Glue-Tipped / Hammer / Sawtooth damage type & Glue-Tipped 0% bleed override in scr_atr_calc_combat
        Msl.LoadGML(VanillaSymbols.ScriptAtrCalcCombat)
            .MatchFrom("offBleed = clamp((_bleedChance + offBleed), 0, 100)")
            .InsertBelow(@"    var crarActiveAmmo = scr_crar_get_active_ammo_name(_mainHandItem);
    var crarIsGlueAmmo = scr_crar_ammo_is_gluetipped(crarActiveAmmo);
    var crarAmmoDmgType = scr_crar_get_ammo_dmgtype(crarActiveAmmo);
    if (crarIsGlueAmmo)
    {
        Bleeding_Chance = 0;
        mainBleed = 0;
        offBleed = 0;
    }")
            .MatchFrom("Rending_Damage = _mainRending + _offRending + _buffRending")
            .InsertBelow(@"    if (crarAmmoDmgType != """" && crarAmmoDmgType != ""Piercing_Damage"" && _mainPiercing > 0)
    {
        var crarConv = _mainPiercing;
        Piercing_Damage -= crarConv;
        _mainPiercing = 0;
        if (crarAmmoDmgType == ""Blunt_Damage"")
        {
            Blunt_Damage += crarConv;
            _mainBlunt += crarConv;
        }
        else if (crarAmmoDmgType == ""Slashing_Damage"")
        {
            Slashing_Damage += crarConv;
            _mainSlashing += crarConv;
        }
        else if (crarAmmoDmgType == ""Rending_Damage"")
        {
            Rending_Damage += crarConv;
            _mainRending += crarConv;
        }
    }")
            .Save();

        // 4. Modular breakage scaling, bouncing impact drops & broken-tip recovery on hit/miss
        Msl.LoadGML(VanillaSymbols.ObjectArrowOther10)
            .MatchFrom("if (used_object_index != noone && (!isSlingAmmo))")
            .ReplaceBy("                    if (used_object_index != noone && (!isSlingAmmo) && !scr_crar_is_bouncing_ammo(loot_object))")
            .MatchFrom("if _targetIsFake")
            .ReplaceBy("        if (_targetIsFake && !scr_crar_is_bouncing_ammo(_arrow_id.loot_object))")
            .MatchFrom("if scr_chance_value(_arrowInsertChance)")
            .InsertAbove("_arrowInsertChance = scr_crar_calc_survival_chance(loot_object, _arrowInsertChance);")
            .MatchFrom("if isSlingAmmo")
            .ReplaceBy("    if (isSlingAmmo || scr_crar_is_bouncing_ammo(loot_object))")
            .MatchFrom("else if isSlingAmmo")
            .ReplaceBy("else if (scr_crar_on_arrow_break(target, loot_object, isSlingAmmo, x, y) || isSlingAmmo)")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectArrowOther11)
            .MatchFrom("with (scr_loot_drop((target_x + (irandom_range(-3, 3))), (target_y + (irandom_range(-3, 3))), used_object_index))")
            .ReplaceBy("        with (scr_loot_drop((target_x + (irandom_range(-3, 3))), (target_y + (irandom_range(-3, 3))), scr_crar_is_bouncing_ammo(loot_object) ? loot_object : used_object_index))")
            .MatchFrom("if other.isSlingAmmo")
            .ReplaceBy("                if (other.isSlingAmmo || scr_crar_is_bouncing_ammo(other.loot_object))")
            .MatchFrom("if other.isSlingAmmo")
            .ReplaceBy("            if (other.isSlingAmmo || scr_crar_is_bouncing_ammo(other.loot_object))")
            .Save();

        // 5. Campfire context menu, store split-stack, and inventory crafting context menu
        Msl.LoadGML(VanillaSymbols.ObjectCampfireParentMouse5)
            .MatchFrom("scr_create_context_menu(\"Cook\", \"Fire\")")
            .ReplaceBy("    scr_create_context_menu(\"Cook\", \"Fire\", \"CrAr_Make_Charred_Arrows\", \"CrAr_Make_Charred_Bolts\")")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectInvSlotMouse5)
            .MatchFrom("scr_create_context_menu(\"Buy\")")
            .ReplaceBy("    scr_create_context_menu(\"Buy\", \"Split_Stack\")")
            .MatchFrom("scr_create_context_menu(\"Sell\", \"Load_Ammo\", \"Switch_Ammo\", \"Remove\", \"Replace\", \"Equip\", \"Play\", \"Use\", \"Attach_to_Belt\", \"Eat\", \"Use_scroll\", \"Toggle_Visor\", \"Stack\", \"Flay\", \"Repair\", \"Use_Fragment\", \"Take_Apart\", \"Douse\", \"Throw_Sling\", \"Throw_Fire_Torch\", \"Throw\", \"Split_Stack\", \"Drain\", \"Drop\")")
            .ReplaceBy("    scr_create_context_menu(\"Sell\", \"Load_Ammo\", \"Switch_Ammo\", \"Remove\", \"Replace\", \"Equip\", \"Play\", \"Use\", \"Attach_to_Belt\", \"Eat\", \"Use_scroll\", \"Toggle_Visor\", \"Stack\", \"Flay\", \"Repair\", \"Use_Fragment\", \"Take_Apart\", \"Douse\", \"Throw_Sling\", \"Throw_Fire_Torch\", \"Throw\", \"CrAr_Glue_Arrows\", \"CrAr_Glue_Bolts\", \"CrAr_Glue_Fragile_Arrows\", \"CrAr_Glue_Fragile_Bolts\", \"CrAr_Strip_Tips\", \"Split_Stack\", \"Drain\", \"Drop\")")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectSplitStackSliderOther10)
            .MatchFrom("var _owner = itemID.owner")
            .InsertBelow("        var crarIsTradeItem = undefined;")
            .MatchFrom("var _is_execute = ds_map_find_value(data, \"is_execute\")")
            .InsertAbove("            crarIsTradeItem = ds_map_find_value(data, \"is_trade_item\");")
            .MatchFrom("event_user(1)")
            .InsertAbove("            if (!__is_undefined(crarIsTradeItem))\n            {\n                ds_map_replace(data, \"is_trade_item\", crarIsTradeItem);\n            }")
            .Save();

        Msl.LoadGML(VanillaSymbols.ScriptCreateContextMenu)
            .MatchFrom("switch _arg")
            .InsertAbove("            if (scr_crar_context_menu_build(_arg, id))\n            {\n                continue;\n            }")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectContextButtonMouse4)
            .MatchFrom("audio_play_sound(snd_skill_flaying_birds, 4, 0)")
            .InsertBelow("                if (object_is_ancestor(object_index, o_inv_birds))\n                {\n                    scr_crar_pluck_feathers(max(1, cells));\n                }")
            .MatchFrom("with (guiParent)")
            .InsertAbove("    scr_crar_context_menu_exec(func, interact_id);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectPlayerOther17)
            .MatchFrom("if (interract_event != -4)")
            .ReplaceBy(@"                if (interract_event == 90)
                {
                    scr_crar_make_charred(crar_pending_campfire_mode == 2);
                }
                else if (interract_event != -4)")
            .Save();

        // 6. Workbench crafting recipes & generic stackable ingredient checks/tooltips
        Msl.LoadGML(VanillaSymbols.ScriptCraftingRecipeGetComponentsData)
            .MatchFrom("_componentKey = string_trim(_componentPartsArray[_j])")
            .InsertBelow(@"            var crarStarPos = string_pos(""*"", _componentKey);
            if (crarStarPos > 0)
            {
                _componentKey = string_trim(string_copy(_componentKey, 1, crarStarPos - 1));
            }")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectHoverRecipeOther20)
            .MatchFrom("var _componentTextHeight = scr_stringGetHeightExt(_componentText, componentTextWidth, global.f_dmg, textScale)")
            .ReplaceBy("    var _componentTextHeight = scr_stringGetHeightExt(scr_crar_strip_color_tags(_componentText), componentTextWidth, global.f_dmg, textScale)")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectHoverRecipeOther21)
            .MatchFrom("scr_drawTextExt((contentX + componentIconWidth), (contentY + _offsetY), _componentText, c_white, componentTextWidth, fa_left, fa_top, global.f_dmg, textScale)")
            .ReplaceBy("            scr_crar_draw_component_text((contentX + componentIconWidth), (contentY + _offsetY), _componentText, c_white, componentTextWidth, textScale)")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectCraftingMenuRecipeButtonOther10)
            .MatchFrom("scr_crafting_recipe_components_check(id)")
            .ReplaceBy("        scr_crar_recipe_check_stacks(id, false)")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectCraftingFoodMenuOther13)
            .MatchFrom("other.canCraft = scr_crafting_recipe_components_check(id, true)")
            .ReplaceBy("                other.canCraft = scr_crar_recipe_check_stacks(id, true)")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectCraftingConsumsMenuOther13)
            .MatchFrom("    canCraft = scr_craft_trinket()")
            .InsertBelow(@"else if (idName == ""crar_hideglue"")
    canCraft = scr_crar_craft_hideglue_check(activeRecipeButton)")
            .MatchFrom("    canCraft = scr_crafting_recipe_components_check(activeRecipeButton, true)")
            .ReplaceBy("    canCraft = scr_crar_recipe_check_stacks(activeRecipeButton, true)")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectCraftingConsumsMenuOther14)
            .MatchFrom("else if _object")
            .InsertAbove(@"else if (idName == ""crar_hideglue"")
{
    _target = scr_crar_craft_hideglue_exec();
    _xp = 15;
    var crarXpList1 = scr_atr(""recipesConsumsXpList"");
    if (instance_exists(o_pass_skill_resourcefulness) && o_pass_skill_resourcefulness.is_open)
    {
        _xp *= 2;
    }
    if (ds_list_find_index(crarXpList1, idName) < 0)
    {
        ds_list_add(crarXpList1, idName);
        _xp *= 5;
    }
    if (scr_atr(""classKey"") == ""Dervish"")
    {
        scr_random_speech(""craftMahir"");
    }
}
else if (idName == ""crar_gluetipped_arrows"" || idName == ""crar_gluetipped_bolts"")
{
    _target = scr_crar_craft_glueammo_exec(idName);
    _xp = 20;
    var crarXpList2 = scr_atr(""recipesConsumsXpList"");
    if (instance_exists(o_pass_skill_resourcefulness) && o_pass_skill_resourcefulness.is_open)
    {
        _xp *= 2;
    }
    if (ds_list_find_index(crarXpList2, idName) < 0)
    {
        ds_list_add(crarXpList2, idName);
        _xp *= 5;
    }
    if (scr_atr(""classKey"") == ""Dervish"")
    {
        scr_random_speech(""craftMahir"");
    }
}")
            .Save();

        // 7. Merchant stock, trade pricing/sellability & loot drops
        Msl.LoadGML(VanillaSymbols.ScriptNpcSetGlobalInfo)
            .MatchFrom("ds_map_replace(argument2, argument0, argument1)")
            .InsertBelow("    scr_crar_on_trader_restocked(argument0, argument1);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ScriptIsBuying)
            .MatchFrom("if (base_price == 0)")
            .InsertAbove(@"        if (scr_crar_is_unsellable(object_index))
        {
            trade_message = ds_list_find_value(global.context_menu, 37);
            return false;
        }")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectInvSlotStep0)
            .MatchFrom("if (image_alpha == 1 && owner.object_index != o_trade_inventory)")
            .InsertAbove("            price = scr_crar_adjust_trade_price(id, price, _stack_mod);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectContainerOther13)
            .MatchFrom("script_execute(other.loot_script, other.loot_script_key, other.loot_script_tier)")
            .InsertBelow("        scr_crar_loot_table_bonus(other.loot_script_key, other.loot_script_tier, false);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectContainerDestroy0)
            .MatchFrom("scr_loot_from_tables(loot_script_key, loot_script_tier, true)")
            .InsertBelow("        scr_crar_loot_table_bonus(loot_script_key, loot_script_tier, true);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ScriptUnitDeathMorale)
            .MatchFrom("scr_unit_ally_process(false, gml_Script_scr_morale_ally_death)")
            .InsertBelow("    if (object_is_ancestor(object_index, o_enemy) && can_drop_loot)\n    {\n        scr_crar_enemy_loot_drop(object_index, x, y);\n    }")
            .Save();

        // 7b. World bird feather spawns & chicken coop feathers
        Msl.LoadGML(VanillaSymbols.ObjectBirdParentCreate0)
            .MatchFrom("ai_script = gml_Script_scr_enemy_choose_state_animals_prey")
            .InsertBelow("scr_crar_bird_spawn_feather(id);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectVillageChickenCreate0)
            .MatchFrom("loot_corpse = 2543")
            .InsertBelow("scr_crar_bird_spawn_feather(id);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectVillageChicken2Create0)
            .MatchFrom("sound_kd = 2")
            .InsertBelow("scr_crar_bird_spawn_feather(id);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ScriptItemCanAddToContainer)
            .MatchFrom("else if (_container_content_type == o_inv_plants && argument1.object_index == o_inv_fleawort)")
            .InsertAbove("        else if (_container_content_type == o_inv_egg && argument1.object_index == o_inv_crar_feathers)\n            return true;")
            .MatchFrom("else if (argument0 == o_inv_plants && argument1.object_index == o_inv_fleawort)")
            .InsertAbove("    else if (argument0 == o_inv_egg && argument1.object_index == o_inv_crar_feathers)\n        return true;")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectInteractiveHarvestOther10)
            .MatchFrom("instance_destroy(highsign)")
            .InsertAbove("    scr_crar_on_wild_nest_harvested(object_index, _berryCountMax);")
            .Save();

        Msl.LoadGML(VanillaSymbols.ScriptLootChickencoop)
            .MatchFrom("repeat (5)")
            .InsertAbove("    scr_crar_loot_chickencoop();\n    return 0;")
            .Save();

        Msl.LoadGML(VanillaSymbols.ScriptInvFindFreeCell)
            .MatchFrom("return is_add;")
            .InsertAbove("    scr_crar_on_coop_egg_added(id, argument0, argument3, is_add);")
            .Save();

        // 8. Settings -> MODS UI
        Msl.LoadGML(VanillaSymbols.ObjectSettingsTabOther10)
            .MatchFrom("global.settingsMenuTab = object_index")
            .InsertBelow("if (object_get_name(object_index) == \"o_msl_menu_mod\")\n{\n    scr_crar_settings_ui(guiParent.rightContainer, guiParent.rightContainerWidth - 10, guiParent.depth);\n}")
            .Save();

        Msl.LoadGML(VanillaSymbols.ObjectSettingsTabOther11)
            .MatchAll()
            .InsertBelow("if (object_get_name(object_index) == \"o_msl_menu_mod\")\n{\n    scr_crar_settings_reset();\n}")
            .Save();
    }
}
