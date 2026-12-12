#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using CraftableArrows.Localization;

namespace CraftableArrows.Config;

internal sealed class LootEconomyConfig
{
    public int BirdFeatherChance { get; set; } = 50;
    public int BirdFeatherMin { get; set; } = 1;
    public int BirdFeatherMax { get; set; } = 1;
    public int ChickenCoopFeathersPerEggMin { get; set; } = 1;
    public int ChickenCoopFeathersPerEggMax { get; set; } = 2;
    public int WildNestFeatherChancePerEgg { get; set; } = 50;
    public int WildNestFeathersPerEggMin { get; set; } = 1;
    public int WildNestFeathersPerEggMax { get; set; } = 4;

    public int SchematicGuaranteedChance { get; set; } = 100;
    public int SchematicStandardChance { get; set; } = 35;
    public List<SchematicSellerItem> Schematics { get; } = new();
    public List<string> SchematicGuaranteedNpcs { get; } = new();
    public List<string> SchematicStandardNpcs { get; } = new();

    public List<MerchantGroupRule> Merchants { get; } = new();
    public List<EnemyDropGroupRule> EnemyDrops { get; } = new();
    public List<ContainerLootRule> Containers { get; } = new();

    public static LootEconomyConfig Load(string? overrideRootDir)
    {
        string json = EmbeddedJsonPayloads.DefaultLootEconomyJson;
        if (!string.IsNullOrEmpty(overrideRootDir))
        {
            string overridePath = Path.Combine(overrideRootDir, "Config", "crar_loot_economy.json");
            if (File.Exists(overridePath))
            {
                try
                {
                    json = File.ReadAllText(overridePath);
                }
                catch
                {
                    // Fall back to embedded JSON if override cannot be read.
                }
            }
        }

        return Parse(json) ?? Parse(EmbeddedJsonPayloads.DefaultLootEconomyJson) ?? new LootEconomyConfig();
    }

    private static LootEconomyConfig? Parse(string json)
    {
        if (SimpleJsonParser.Parse(json) is not Dictionary<string, object?> root)
            return null;

        var cfg = new LootEconomyConfig();

        if (root.TryGetValue("world", out object? worldObj) && worldObj is Dictionary<string, object?> worldMap)
        {
            cfg.BirdFeatherChance = ClampInt(ReadInt(worldMap, "birdFeatherChance", 50), 0, 100);
            cfg.BirdFeatherMin = Math.Max(1, ReadInt(worldMap, "birdFeatherMin", 1));
            cfg.BirdFeatherMax = Math.Max(cfg.BirdFeatherMin, ReadInt(worldMap, "birdFeatherMax", 1));
            cfg.ChickenCoopFeathersPerEggMin = Math.Max(0, ReadInt(worldMap, "chickenCoopFeathersPerEggMin", 1));
            cfg.ChickenCoopFeathersPerEggMax = Math.Max(cfg.ChickenCoopFeathersPerEggMin, ReadInt(worldMap, "chickenCoopFeathersPerEggMax", 2));
            cfg.WildNestFeatherChancePerEgg = ClampInt(ReadInt(worldMap, "wildNestFeatherChancePerEgg", 50), 0, 100);
            cfg.WildNestFeathersPerEggMin = Math.Max(0, ReadInt(worldMap, "wildNestFeathersPerEggMin", 1));
            cfg.WildNestFeathersPerEggMax = Math.Max(cfg.WildNestFeathersPerEggMin, ReadInt(worldMap, "wildNestFeathersPerEggMax", 4));
        }

        if (root.TryGetValue("schematicSellers", out object? schemObj) && schemObj is Dictionary<string, object?> schemMap)
        {
            cfg.SchematicGuaranteedChance = ClampInt(ReadInt(schemMap, "guaranteedChance", 100), 0, 100);
            cfg.SchematicStandardChance = ClampInt(ReadInt(schemMap, "standardChance", 35), 0, 100);
            ReadStringList(schemMap, "guaranteedNpcs", cfg.SchematicGuaranteedNpcs);
            ReadStringList(schemMap, "standardNpcs", cfg.SchematicStandardNpcs);

            if (schemMap.TryGetValue("schematics", out object? listObj) && listObj is List<object?> list)
            {
                foreach (object? entry in list)
                {
                    if (entry is Dictionary<string, object?> sMap)
                    {
                        string recipeId = ReadString(sMap, "recipeId");
                        string item = ReadString(sMap, "item");
                        if (!string.IsNullOrEmpty(recipeId) && !string.IsNullOrEmpty(item))
                        {
                            cfg.Schematics.Add(new SchematicSellerItem(recipeId, item));
                        }
                    }
                }
            }
        }

        if (root.TryGetValue("merchants", out object? merchObj) && merchObj is List<object?> merchList)
        {
            foreach (object? entry in merchList)
            {
                if (entry is Dictionary<string, object?> mMap)
                {
                    var group = new MerchantGroupRule
                    {
                        Group = ReadString(mMap, "group"),
                        MatchNameContains = ReadString(mMap, "matchNameContains"),
                        MatchAncestor = ReadString(mMap, "matchAncestor"),
                    };
                    ReadStringList(mMap, "npcs", group.Npcs);

                    if (mMap.TryGetValue("stock", out object? stockObj) && stockObj is List<object?> stockList)
                    {
                        foreach (object? itemObj in stockList)
                        {
                            StockEntry? parsed = ParseStockEntry(itemObj);
                            if (parsed != null)
                                group.Stock.Add(parsed);
                        }
                    }

                    if (mMap.TryGetValue("pickOneVariant", out object? varObj) && varObj is List<object?> varList)
                    {
                        foreach (object? variantObj in varList)
                        {
                            if (variantObj is List<object?> variantEntries)
                            {
                                var variant = new List<StockEntry>();
                                foreach (object? itemObj in variantEntries)
                                {
                                    StockEntry? parsed = ParseStockEntry(itemObj);
                                    if (parsed != null)
                                        variant.Add(parsed);
                                }
                                if (variant.Count > 0)
                                    group.Variants.Add(variant);
                            }
                        }
                    }

                    cfg.Merchants.Add(group);
                }
            }
        }

        if (root.TryGetValue("enemyDrops", out object? enemyObj) && enemyObj is List<object?> enemyList)
        {
            foreach (object? entry in enemyList)
            {
                if (entry is Dictionary<string, object?> eMap)
                {
                    var group = new EnemyDropGroupRule
                    {
                        Group = ReadString(eMap, "group"),
                    };
                    ReadStringList(eMap, "enemies", group.Enemies);

                    if (eMap.TryGetValue("drops", out object? dropsObj) && dropsObj is List<object?> dropsList)
                    {
                        foreach (object? itemObj in dropsList)
                        {
                            StockEntry? parsed = ParseStockEntry(itemObj);
                            if (parsed != null)
                                group.Drops.Add(parsed);
                        }
                    }

                    if (group.Enemies.Count > 0 && group.Drops.Count > 0)
                        cfg.EnemyDrops.Add(group);
                }
            }
        }

        if (root.TryGetValue("containers", out object? contObj) && contObj is List<object?> contList)
        {
            foreach (object? entry in contList)
            {
                if (entry is Dictionary<string, object?> cMap)
                {
                    var rule = new ContainerLootRule
                    {
                        Group = ReadString(cMap, "group"),
                        ArrowheadChance = ClampInt(ReadInt(cMap, "arrowheadChance", 0), 0, 100),
                        ArrowheadMinBase = Math.Max(0, ReadInt(cMap, "arrowheadMinBase", 1)),
                        ArrowheadMinPerTier = Math.Max(0, ReadInt(cMap, "arrowheadMinPerTier", 1)),
                        ArrowheadMaxBase = Math.Max(1, ReadInt(cMap, "arrowheadMaxBase", 4)),
                        ArrowheadMaxPerTier = Math.Max(0, ReadInt(cMap, "arrowheadMaxPerTier", 2)),
                        CharredChance = ClampInt(ReadInt(cMap, "charredChance", 0), 0, 100),
                        CharredMin = Math.Max(1, ReadInt(cMap, "charredMin", 3)),
                        CharredMax = Math.Max(1, ReadInt(cMap, "charredMax", 8)),
                    };
                    rule.CharredMax = Math.Max(rule.CharredMin, rule.CharredMax);
                    ReadStringList(cMap, "matchPrefixes", rule.MatchPrefixes);
                    ReadStringList(cMap, "matchContains", rule.MatchContains);

                    if (cMap.TryGetValue("extraDrops", out object? extraObj) && extraObj is List<object?> extraList)
                    {
                        foreach (object? eEntry in extraList)
                        {
                            if (eEntry is Dictionary<string, object?> xMap)
                            {
                                string invObjName = ReadString(xMap, "inv");
                                string lootObjName = ReadString(xMap, "loot");
                                if (!string.IsNullOrEmpty(invObjName) && !string.IsNullOrEmpty(lootObjName))
                                {
                                    int minQ = Math.Max(1, ReadInt(xMap, "min", 1));
                                    int maxQ = Math.Max(minQ, ReadInt(xMap, "max", minQ));
                                    rule.ExtraDrops.Add(new ContainerExtraDrop
                                    {
                                        InvItem = invObjName,
                                        LootItem = lootObjName,
                                        Min = minQ,
                                        Max = maxQ,
                                        Chance = ClampInt(ReadInt(xMap, "chance", 10), 0, 100),
                                    });
                                }
                            }
                        }
                    }

                    if (rule.MatchPrefixes.Count > 0 || rule.MatchContains.Count > 0)
                        cfg.Containers.Add(rule);
                }
            }
        }

        return cfg;
    }

    private static StockEntry? ParseStockEntry(object? raw)
    {
        if (raw is not Dictionary<string, object?> map)
            return null;

        var entry = new StockEntry
        {
            Item = ReadString(map, "item"),
            Min = Math.Max(1, ReadInt(map, "min", 1)),
            Max = Math.Max(1, ReadInt(map, "max", 1)),
            Chance = ClampInt(ReadInt(map, "chance", 100), 0, 100),
            MinTier = Math.Max(0, ReadInt(map, "minTier", 0)),
            MaxTier = Math.Max(0, ReadInt(map, "maxTier", 0)),
            DropOnceKey = ReadString(map, "dropOnceKey"),
        };
        if (entry.Max < entry.Min)
            entry.Max = entry.Min;
        ReadStringList(map, "pickOne", entry.PickOne);

        if (!ReadIntList(map, "minByTier", entry.MinByTier))
            ReadIntList(map, "minPerTier", entry.MinByTier);
        if (!ReadIntList(map, "maxByTier", entry.MaxByTier))
            ReadIntList(map, "maxPerTier", entry.MaxByTier);

        bool autoT3 = ContainsRondelOrSawtooth(entry.Item);
        if (!autoT3)
        {
            foreach (string pick in entry.PickOne)
            {
                if (ContainsRondelOrSawtooth(pick))
                {
                    autoT3 = true;
                    break;
                }
            }
        }
        entry.Tier3OptionGated = ReadBool(map, "tier3OptionGated", autoT3);

        if (string.IsNullOrEmpty(entry.Item) && entry.PickOne.Count == 0)
            return null;

        return entry;
    }

    public string ApplyWorldTemplate(string gml)
    {
        return gml
            .Replace("__CRAR_BIRD_FEATHER_CHANCE__", BirdFeatherChance.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_BIRD_FEATHER_MIN__", BirdFeatherMin.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_BIRD_FEATHER_MAX__", BirdFeatherMax.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_COOP_FEATHER_MIN__", ChickenCoopFeathersPerEggMin.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_COOP_FEATHER_MAX__", ChickenCoopFeathersPerEggMax.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_NEST_FEATHER_CHANCE__", WildNestFeatherChancePerEgg.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_NEST_FEATHER_MIN__", WildNestFeathersPerEggMin.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_NEST_FEATHER_MAX__", WildNestFeathersPerEggMax.ToString(CultureInfo.InvariantCulture));
    }

    public string BuildTraderStockGml()
    {
        var sb = new StringBuilder();
        sb.AppendLine("function scr_crar_trader_stock()");
        sb.AppendLine("{");
        sb.AppendLine("    var npcObj = argument0;");
        sb.AppendLine("    var stockScale = argument1;");
        sb.AppendLine("    var tradeInvId = argument2;");
        sb.AppendLine("    var equipTierMax = (argument_count > 3) ? argument3 : 1;");
        sb.AppendLine("    equipTierMax = clamp(round(equipTierMax), 1, 5);");
        sb.AppendLine("    var crarT3Gated = (!variable_global_exists(\"crar_t3_ammo_gated\") || global.crar_t3_ammo_gated);");
        sb.AppendLine("    var equipTierT3 = crarT3Gated ? equipTierMax : max(3, equipTierMax);");
        sb.AppendLine();
        sb.AppendLine("    if (!instance_exists(tradeInvId))");
        sb.AppendLine("    {");
        sb.AppendLine("        return 0;");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    var npcName = object_get_name(npcObj);");
        sb.AppendLine();

        // 1. Schematics availability
        if (Schematics.Count > 0 && (SchematicGuaranteedNpcs.Count > 0 || SchematicStandardNpcs.Count > 0))
        {
            sb.AppendLine("    var isArrowSeller = false;");
            sb.AppendLine("    var schemChance = 0;");
            if (SchematicGuaranteedNpcs.Count > 0)
            {
                sb.AppendLine("    if (" + BuildNpcEqualsExpr(SchematicGuaranteedNpcs) + ")");
                sb.AppendLine("    {");
                sb.AppendLine("        isArrowSeller = true;");
                sb.AppendLine($"        schemChance = {SchematicGuaranteedChance.ToString(CultureInfo.InvariantCulture)};");
                sb.AppendLine("    }");
            }
            if (SchematicStandardNpcs.Count > 0)
            {
                string kw = SchematicGuaranteedNpcs.Count > 0 ? "else if (" : "if (";
                sb.AppendLine("    " + kw + BuildNpcEqualsExpr(SchematicStandardNpcs) + ")");
                sb.AppendLine("    {");
                sb.AppendLine("        isArrowSeller = true;");
                sb.AppendLine($"        schemChance = {SchematicStandardChance.ToString(CultureInfo.InvariantCulture)};");
                sb.AppendLine("    }");
            }

            sb.AppendLine("    if (isArrowSeller && schemChance > 0)");
            sb.AppendLine("    {");
            sb.AppendLine("        var openedList = scr_atr(\"recipesConsumsOpened\");");
            int sCounter = 0;
            foreach (SchematicSellerItem sch in Schematics)
            {
                sCounter++;
                string varName = $"schObj{sCounter}";
                sb.AppendLine($"        if (ds_list_find_index(openedList, {ToGmlString(sch.RecipeId)}) < 0 && scr_chance_value(schemChance))");
                sb.AppendLine("        {");
                sb.AppendLine($"            var {varName} = __asset_get_index({ToGmlString(sch.Item)});");
                sb.AppendLine($"            if (object_exists({varName}))");
                sb.AppendLine("            {");
                sb.AppendLine($"                scr_crar_add_trade_stack(tradeInvId, {varName}, 1, 1, 1);");
                sb.AppendLine("            }");
                sb.AppendLine("        }");
            }
            sb.AppendLine("    }");
            sb.AppendLine();
        }

        // 2. Merchant-specific stock groups (exact NPC lists first, then fallback name/ancestor matchers)
        sb.AppendLine("    var matchedExact = false;");
        int itemCounter = 0;

        foreach (MerchantGroupRule group in Merchants)
        {
            if (group.Npcs.Count == 0)
                continue;

            sb.AppendLine($"    // {SanitizeComment(group.Group)}");
            string kw = itemCounter == 0 ? "if (" : "else if (";
            sb.AppendLine("    " + kw + BuildNpcEqualsExpr(group.Npcs) + ")");
            sb.AppendLine("    {");
            sb.AppendLine("        matchedExact = true;");
            EmitMerchantGroupBody(sb, group, ref itemCounter);
            sb.AppendLine("    }");
        }

        var fallbacks = new List<MerchantGroupRule>();
        foreach (MerchantGroupRule group in Merchants)
        {
            if (group.Npcs.Count == 0 && (!string.IsNullOrEmpty(group.MatchNameContains) || !string.IsNullOrEmpty(group.MatchAncestor)))
                fallbacks.Add(group);
        }

        if (fallbacks.Count > 0)
        {
            sb.AppendLine("    if (!matchedExact)");
            sb.AppendLine("    {");
            for (int fIdx = 0; fIdx < fallbacks.Count; fIdx++)
            {
                if (!string.IsNullOrEmpty(fallbacks[fIdx].MatchAncestor))
                {
                    string ancVar = $"ancFallback{fIdx}";
                    sb.AppendLine($"        var {ancVar} = __asset_get_index({ToGmlString(fallbacks[fIdx].MatchAncestor)});");
                }
            }
            for (int fIdx = 0; fIdx < fallbacks.Count; fIdx++)
            {
                MerchantGroupRule fb = fallbacks[fIdx];
                string kw = fIdx == 0 ? "        if (" : "        else if (";
                string cond = !string.IsNullOrEmpty(fb.MatchNameContains)
                    ? $"string_pos({ToGmlString(fb.MatchNameContains)}, npcName) > 0"
                    : $"object_exists(ancFallback{fIdx}) && object_is_ancestor(npcObj, ancFallback{fIdx})";
                sb.AppendLine(kw + cond + ")");
                sb.AppendLine("        {");
                EmitMerchantGroupBody(sb, fb, ref itemCounter, "            ");
                sb.AppendLine("        }");
            }
            sb.AppendLine("    }");
        }

        sb.AppendLine("}");
        return sb.ToString();
    }

    private static void EmitMerchantGroupBody(StringBuilder sb, MerchantGroupRule group, ref int counter, string indent = "        ")
    {
        if (group.Variants.Count > 0)
        {
            counter++;
            string pickVar = $"varPick{counter}";
            sb.AppendLine($"{indent}var {pickVar} = irandom({group.Variants.Count - 1});");
            for (int v = 0; v < group.Variants.Count; v++)
            {
                string branchKw = v == 0 ? $"if ({pickVar} == {v})" : $"else if ({pickVar} == {v})";
                sb.AppendLine($"{indent}{branchKw}");
                sb.AppendLine($"{indent}{{");
                foreach (StockEntry st in group.Variants[v])
                {
                    EmitStockEntryTrade(sb, st, ref counter, indent + "    ");
                }
                sb.AppendLine($"{indent}}}");
            }
        }
        foreach (StockEntry st in group.Stock)
        {
            EmitStockEntryTrade(sb, st, ref counter, indent);
        }
    }

    private static void EmitStockEntryTrade(StringBuilder sb, StockEntry st, ref int counter, string indent)
    {
        counter++;
        string tierVar = st.Tier3OptionGated ? "equipTierT3" : "equipTierMax";
        var tierConds = new List<string>();
        if (st.MinTier > 0)
        {
            tierConds.Add($"{tierVar} >= {st.MinTier.ToString(CultureInfo.InvariantCulture)}");
        }
        if (st.MaxTier > 0)
        {
            tierConds.Add($"{tierVar} <= {st.MaxTier.ToString(CultureInfo.InvariantCulture)}");
        }

        bool hasTierArrays = st.MinByTier.Count > 0 || st.MaxByTier.Count > 0;
        if (!hasTierArrays)
        {
            string innerIndent = indent;
            var conds = new List<string>(tierConds);
            if (st.Chance < 100)
            {
                conds.Add($"scr_chance_value({st.Chance.ToString(CultureInfo.InvariantCulture)})");
            }

            if (conds.Count > 0)
            {
                sb.AppendLine($"{indent}if ({string.Join(" && ", conds)})");
                sb.AppendLine($"{indent}{{");
                innerIndent = indent + "    ";
            }

            EmitPickAndAddTradeStack(sb, st, counter, innerIndent, st.Min.ToString(CultureInfo.InvariantCulture), st.Max.ToString(CultureInfo.InvariantCulture));

            if (conds.Count > 0)
            {
                sb.AppendLine($"{indent}}}");
            }
            return;
        }

        string tierIndent = indent;
        if (tierConds.Count > 0)
        {
            sb.AppendLine($"{indent}if ({string.Join(" && ", tierConds)})");
            sb.AppendLine($"{indent}{{");
            tierIndent = indent + "    ";
        }

        string minVar = $"trMin{counter}";
        string maxVar = $"trMax{counter}";
        sb.AppendLine($"{tierIndent}var {minVar} = 0;");
        sb.AppendLine($"{tierIndent}var {maxVar} = 0;");

        for (int tier = 1; tier <= 5; tier++)
        {
            int rawMin = st.MinByTier.Count > 0
                ? st.MinByTier[Math.Min(tier - 1, st.MinByTier.Count - 1)]
                : st.Min;
            int rawMax = st.MaxByTier.Count > 0
                ? st.MaxByTier[Math.Min(tier - 1, st.MaxByTier.Count - 1)]
                : st.Max;

            int lo;
            int hi;
            if (rawMax <= 0)
            {
                lo = 0;
                hi = 0;
            }
            else
            {
                hi = rawMax;
                lo = Math.Max(1, Math.Min(rawMin, hi));
            }

            string branch = tier == 1
                ? $"if ({tierVar} == 1)"
                : (tier < 5 ? $"else if ({tierVar} == {tier})" : "else");
            sb.AppendLine($"{tierIndent}{branch} {{ {minVar} = {lo.ToString(CultureInfo.InvariantCulture)}; {maxVar} = {hi.ToString(CultureInfo.InvariantCulture)}; }}");
        }

        string execCond = st.Chance < 100
            ? $"{maxVar} > 0 && scr_chance_value({st.Chance.ToString(CultureInfo.InvariantCulture)})"
            : $"{maxVar} > 0";
        sb.AppendLine($"{tierIndent}if ({execCond})");
        sb.AppendLine($"{tierIndent}{{");
        EmitPickAndAddTradeStack(sb, st, counter, tierIndent + "    ", minVar, maxVar);
        sb.AppendLine($"{tierIndent}}}");

        if (tierConds.Count > 0)
        {
            sb.AppendLine($"{indent}}}");
        }
    }

    private static void EmitPickAndAddTradeStack(StringBuilder sb, StockEntry st, int counter, string indent, string minExpr, string maxExpr)
    {
        string targetVar = $"trObj{counter}";
        if (st.PickOne.Count > 0)
        {
            string pickStrVar = $"trPick{counter}";
            sb.AppendLine($"{indent}var {pickStrVar} = choose({BuildStringArgs(st.PickOne)});");
            sb.AppendLine($"{indent}var {targetVar} = __asset_get_index({pickStrVar});");
        }
        else
        {
            sb.AppendLine($"{indent}var {targetVar} = __asset_get_index({ToGmlString(st.Item)});");
        }

        sb.AppendLine($"{indent}if (object_exists({targetVar}))");
        sb.AppendLine($"{indent}{{");
        sb.AppendLine($"{indent}    scr_crar_add_trade_stack(tradeInvId, {targetVar}, {minExpr}, {maxExpr}, stockScale);");
        sb.AppendLine($"{indent}}}");
    }

    public string BuildEnemyLootDropGml()
    {
        var sb = new StringBuilder();
        sb.AppendLine("function scr_crar_enemy_loot_drop()");
        sb.AppendLine("{");
        sb.AppendLine("    var enemyObj = argument0;");
        sb.AppendLine("    var dropX = argument1;");
        sb.AppendLine("    var dropY = argument2;");
        sb.AppendLine("    var enemyName = object_get_name(enemyObj);");
        sb.AppendLine();

        int counter = 0;
        for (int g = 0; g < EnemyDrops.Count; g++)
        {
            EnemyDropGroupRule group = EnemyDrops[g];
            sb.AppendLine($"    // {SanitizeComment(group.Group)}");
            string kw = g == 0 ? "    if (" : "    else if (";
            sb.AppendLine(kw + BuildNameInExpr("enemyName", group.Enemies) + ")");
            sb.AppendLine("    {");
            foreach (StockEntry drop in group.Drops)
            {
                counter++;
                string cond = drop.Chance < 100
                    ? $"scr_chance_value({drop.Chance.ToString(CultureInfo.InvariantCulture)})"
                    : "true";
                if (!string.IsNullOrEmpty(drop.DropOnceKey))
                {
                    cond += $" && !scr_consum_check_drop_once({ToGmlString(drop.DropOnceKey)})";
                }

                sb.AppendLine($"        if ({cond})");
                sb.AppendLine("        {");
                string objVar = $"enObj{counter}";
                if (drop.PickOne.Count > 0)
                {
                    string pickVar = $"enPick{counter}";
                    sb.AppendLine($"            var {pickVar} = choose({BuildStringArgs(drop.PickOne)});");
                    sb.AppendLine($"            var {objVar} = __asset_get_index({pickVar});");
                }
                else
                {
                    sb.AppendLine($"            var {objVar} = __asset_get_index({ToGmlString(drop.Item)});");
                }
                sb.AppendLine($"            if (object_exists({objVar}))");
                sb.AppendLine("            {");
                sb.AppendLine($"                var q{counter} = ({drop.Min} == {drop.Max}) ? {drop.Min} : irandom_range({drop.Min}, {drop.Max});");
                sb.AppendLine($"                scr_crar_drop_loot_stack(dropX, dropY, {objVar}, q{counter});");
                sb.AppendLine("            }");
                sb.AppendLine("        }");
            }
            sb.AppendLine("    }");
        }

        sb.AppendLine("}");
        return sb.ToString();
    }

    public string BuildContainerLootBonusGml()
    {
        var sb = new StringBuilder();
        sb.AppendLine("function scr_crar_loot_table_bonus()");
        sb.AppendLine("{");
        sb.AppendLine("    var tableKey = argument0;");
        sb.AppendLine("    var locTier = argument1;");
        sb.AppendLine("    if (locTier == undefined || locTier <= 0)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (global.floor_counter == 0)");
        sb.AppendLine("        {");
        sb.AppendLine("            locTier = scr_globaltile_generation_get(\"spawnTier\", global.playerGridX, global.playerGridY, 1);");
        sb.AppendLine("        }");
        sb.AppendLine("        else");
        sb.AppendLine("        {");
        sb.AppendLine("            locTier = scr_globaltile_dungeon_get(\"dungeon_tier\", global.playerGridX, global.playerGridY, 1);");
        sb.AppendLine("        }");
        sb.AppendLine("    }");
        sb.AppendLine("    locTier = max(1, locTier);");
        sb.AppendLine("    var dropToGround = argument2;");
        sb.AppendLine("    var containerInst = id;");
        sb.AppendLine();
        sb.AppendLine("    if (!is_string(tableKey) || tableKey == \"\")");
        sb.AppendLine("    {");
        sb.AppendLine("        return 0;");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    var chancePct = 0;");
        sb.AppendLine("    var minQty = 2;");
        sb.AppendLine("    var maxQty = 8;");
        sb.AppendLine("    var charredChance = 0;");
        sb.AppendLine("    var charredMin = 3;");
        sb.AppendLine("    var charredMax = 8;");
        sb.AppendLine("    var matchedRule = -1;");
        sb.AppendLine();

        for (int r = 0; r < Containers.Count; r++)
        {
            ContainerLootRule rule = Containers[r];
            var conds = new List<string>();
            foreach (string p in rule.MatchPrefixes)
                conds.Add($"string_pos({ToGmlString(p)}, tableKey) == 1");
            foreach (string c in rule.MatchContains)
                conds.Add($"string_pos({ToGmlString(c)}, tableKey) > 0");

            string kw = r == 0 ? "    if (" : "    else if (";
            sb.AppendLine($"    // {SanitizeComment(rule.Group)}");
            sb.AppendLine(kw + string.Join(" || ", conds) + ")");
            sb.AppendLine("    {");
            sb.AppendLine($"        matchedRule = {r};");
            sb.AppendLine($"        chancePct = {rule.ArrowheadChance};");
            sb.AppendLine($"        minQty = {rule.ArrowheadMinBase} + (locTier * {rule.ArrowheadMinPerTier});");
            sb.AppendLine($"        maxQty = {rule.ArrowheadMaxBase} + (locTier * {rule.ArrowheadMaxPerTier});");
            sb.AppendLine($"        charredChance = {rule.CharredChance};");
            sb.AppendLine($"        charredMin = {rule.CharredMin};");
            sb.AppendLine($"        charredMax = {rule.CharredMax};");
            sb.AppendLine("    }");
        }

        sb.AppendLine();
        sb.AppendLine("    if (chancePct > 0 && scr_chance_value(chancePct))");
        sb.AppendLine("    {");
        sb.AppendLine("        var headInv = o_inv_crar_arrowheads_leafshaped;");
        sb.AppendLine("        var headLoot = o_loot_crar_arrowheads_leafshaped;");
        sb.AppendLine("        var rollType = irandom(99);");
        sb.AppendLine("        if (locTier >= 4)");
        sb.AppendLine("        {");
        sb.AppendLine("            if (rollType < 15) { headInv = o_inv_crar_arrowheads_leafshaped; headLoot = o_loot_crar_arrowheads_leafshaped; }");
        sb.AppendLine("            else if (rollType < 35) { headInv = o_inv_crar_arrowheads_broadhead; headLoot = o_loot_crar_arrowheads_broadhead; }");
        sb.AppendLine("            else if (rollType < 55) { headInv = o_inv_crar_arrowheads_bodkin; headLoot = o_loot_crar_arrowheads_bodkin; }");
        sb.AppendLine("            else if (rollType < 70) { headInv = o_inv_crar_arrowheads_hammer; headLoot = o_loot_crar_arrowheads_hammer; }");
        sb.AppendLine("            else if (rollType < 85) { headInv = o_inv_crar_arrowheads_rondel; headLoot = o_loot_crar_arrowheads_rondel; }");
        sb.AppendLine("            else { headInv = o_inv_crar_arrowheads_sawtooth; headLoot = o_loot_crar_arrowheads_sawtooth; }");
        sb.AppendLine("        }");
        sb.AppendLine("        else if (locTier >= 3)");
        sb.AppendLine("        {");
        sb.AppendLine("            if (rollType < 25) { headInv = o_inv_crar_arrowheads_leafshaped; headLoot = o_loot_crar_arrowheads_leafshaped; }");
        sb.AppendLine("            else if (rollType < 45) { headInv = o_inv_crar_arrowheads_broadhead; headLoot = o_loot_crar_arrowheads_broadhead; }");
        sb.AppendLine("            else if (rollType < 65) { headInv = o_inv_crar_arrowheads_bodkin; headLoot = o_loot_crar_arrowheads_bodkin; }");
        sb.AppendLine("            else if (rollType < 80) { headInv = o_inv_crar_arrowheads_hammer; headLoot = o_loot_crar_arrowheads_hammer; }");
        sb.AppendLine("            else if (rollType < 90) { headInv = o_inv_crar_arrowheads_rondel; headLoot = o_loot_crar_arrowheads_rondel; }");
        sb.AppendLine("            else { headInv = o_inv_crar_arrowheads_sawtooth; headLoot = o_loot_crar_arrowheads_sawtooth; }");
        sb.AppendLine("        }");
        sb.AppendLine("        else if (locTier >= 2)");
        sb.AppendLine("        {");
        sb.AppendLine("            if (rollType < 40) { headInv = o_inv_crar_arrowheads_leafshaped; headLoot = o_loot_crar_arrowheads_leafshaped; }");
        sb.AppendLine("            else if (rollType < 60) { headInv = o_inv_crar_arrowheads_broadhead; headLoot = o_loot_crar_arrowheads_broadhead; }");
        sb.AppendLine("            else if (rollType < 80) { headInv = o_inv_crar_arrowheads_bodkin; headLoot = o_loot_crar_arrowheads_bodkin; }");
        sb.AppendLine("            else { headInv = o_inv_crar_arrowheads_hammer; headLoot = o_loot_crar_arrowheads_hammer; }");
        sb.AppendLine("        }");
        sb.AppendLine("        else if (rollType >= 65)");
        sb.AppendLine("        {");
        sb.AppendLine("            var t1Pick = irandom(2);");
        sb.AppendLine("            if (t1Pick == 0) { headInv = o_inv_crar_arrowheads_broadhead; headLoot = o_loot_crar_arrowheads_broadhead; }");
        sb.AppendLine("            else if (t1Pick == 1) { headInv = o_inv_crar_arrowheads_bodkin; headLoot = o_loot_crar_arrowheads_bodkin; }");
        sb.AppendLine("            else { headInv = o_inv_crar_arrowheads_hammer; headLoot = o_loot_crar_arrowheads_hammer; }");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        var qty = irandom_range(minQty, maxQty);");
        sb.AppendLine("        if (dropToGround)");
        sb.AppendLine("        {");
        sb.AppendLine("            scr_crar_drop_loot_stack(containerInst.x, containerInst.y, headLoot, qty);");
        sb.AppendLine("        }");
        sb.AppendLine("        else");
        sb.AppendLine("        {");
        sb.AppendLine("            scr_inventory_add_item(headInv, containerInst, qty);");
        sb.AppendLine("        }");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    if (charredChance > 0 && scr_chance_value(charredChance))");
        sb.AppendLine("    {");
        sb.AppendLine("        var isBoltDrop = choose(false, true);");
        sb.AppendLine("        var charInv = isBoltDrop ? o_inv_crar_charredtip_bolts : o_inv_crar_charredtip_arrows;");
        sb.AppendLine("        var charLoot = isBoltDrop ? o_loot_crar_charredtip_bolts : o_loot_crar_charredtip_arrows;");
        sb.AppendLine("        var charQty = irandom_range(charredMin, charredMax);");
        sb.AppendLine("        if (dropToGround)");
        sb.AppendLine("        {");
        sb.AppendLine("            scr_crar_drop_loot_stack(containerInst.x, containerInst.y, charLoot, charQty);");
        sb.AppendLine("        }");
        sb.AppendLine("        else");
        sb.AppendLine("        {");
        sb.AppendLine("            scr_inventory_add_item(charInv, containerInst, charQty);");
        sb.AppendLine("        }");
        sb.AppendLine("    }");

        // Optional custom extraDrops per container rule
        int exCounter = 0;
        for (int r = 0; r < Containers.Count; r++)
        {
            ContainerLootRule rule = Containers[r];
            if (rule.ExtraDrops.Count == 0)
                continue;

            sb.AppendLine($"    if (matchedRule == {r})");
            sb.AppendLine("    {");
            foreach (ContainerExtraDrop ex in rule.ExtraDrops)
            {
                exCounter++;
                sb.AppendLine($"        if (scr_chance_value({ex.Chance}))");
                sb.AppendLine("        {");
                sb.AppendLine($"            var exQty{exCounter} = irandom_range({ex.Min}, {ex.Max});");
                sb.AppendLine("            if (dropToGround)");
                sb.AppendLine("            {");
                sb.AppendLine($"                var exL{exCounter} = __asset_get_index({ToGmlString(ex.LootItem)});");
                sb.AppendLine($"                if (object_exists(exL{exCounter})) scr_crar_drop_loot_stack(containerInst.x, containerInst.y, exL{exCounter}, exQty{exCounter});");
                sb.AppendLine("            }");
                sb.AppendLine("            else");
                sb.AppendLine("            {");
                sb.AppendLine($"                var exI{exCounter} = __asset_get_index({ToGmlString(ex.InvItem)});");
                sb.AppendLine($"                if (object_exists(exI{exCounter})) scr_inventory_add_item(exI{exCounter}, containerInst, exQty{exCounter});");
                sb.AppendLine("            }");
                sb.AppendLine("        }");
            }
            sb.AppendLine("    }");
        }

        sb.AppendLine("}");
        return sb.ToString();
    }

    private static string BuildNpcEqualsExpr(List<string> npcNames)
    {
        var parts = new List<string>(npcNames.Count);
        foreach (string n in npcNames)
            parts.Add($"npcName == {ToGmlString(n)}");
        return string.Join(" || ", parts);
    }

    private static string BuildNameInExpr(string varName, List<string> names)
    {
        var parts = new List<string>(names.Count);
        foreach (string n in names)
            parts.Add($"{varName} == {ToGmlString(n)}");
        return string.Join(" || ", parts);
    }

    private static string BuildStringArgs(List<string> values)
    {
        var parts = new List<string>(values.Count);
        foreach (string v in values)
            parts.Add(ToGmlString(v));
        return string.Join(", ", parts);
    }

    private static string ToGmlString(string value) => PatchConfig.ToGmlStringLiteral(value);

    private static string SanitizeComment(string value) => value.Replace("\r", " ").Replace("\n", " ");

    private static bool ContainsRondelOrSawtooth(string value)
    {
        if (string.IsNullOrEmpty(value))
            return false;
        return value.IndexOf("rondel", StringComparison.OrdinalIgnoreCase) >= 0
            || value.IndexOf("sawtooth", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool ReadIntList(Dictionary<string, object?> map, string key, List<int> dest)
    {
        if (!map.TryGetValue(key, out object? raw) || raw is not List<object?> list)
            return false;
        foreach (object? item in list)
        {
            if (item is double d)
                dest.Add(Math.Max(0, (int)Math.Round(d)));
        }
        return dest.Count > 0;
    }

    private static bool ReadBool(Dictionary<string, object?> map, string key, bool def)
    {
        if (map.TryGetValue(key, out object? raw))
        {
            if (raw is bool b) return b;
            if (raw is double d) return d != 0;
        }
        return def;
    }

    private static void ReadStringList(Dictionary<string, object?> map, string key, List<string> dest)
    {
        if (!map.TryGetValue(key, out object? raw) || raw is not List<object?> list)
            return;
        foreach (object? item in list)
        {
            if (item is string s && !string.IsNullOrWhiteSpace(s))
                dest.Add(s.Trim());
        }
    }

    private static string ReadString(Dictionary<string, object?> map, string key)
    {
        return map.TryGetValue(key, out object? raw) && raw is string s ? s.Trim() : string.Empty;
    }

    private static int ReadInt(Dictionary<string, object?> map, string key, int def)
    {
        if (map.TryGetValue(key, out object? raw) && raw is double d)
            return (int)Math.Round(d);
        return def;
    }

    private static int ClampInt(int v, int min, int max) => v < min ? min : (v > max ? max : v);

    internal sealed class SchematicSellerItem
    {
        public string RecipeId { get; }
        public string Item { get; }

        public SchematicSellerItem(string recipeId, string item)
        {
            RecipeId = recipeId;
            Item = item;
        }
    }

    internal sealed class MerchantGroupRule
    {
        public string Group { get; set; } = string.Empty;
        public List<string> Npcs { get; } = new();
        public string MatchNameContains { get; set; } = string.Empty;
        public string MatchAncestor { get; set; } = string.Empty;
        public List<StockEntry> Stock { get; } = new();
        public List<List<StockEntry>> Variants { get; } = new();
    }

    internal sealed class EnemyDropGroupRule
    {
        public string Group { get; set; } = string.Empty;
        public List<string> Enemies { get; } = new();
        public List<StockEntry> Drops { get; } = new();
    }

    internal sealed class StockEntry
    {
        public string Item { get; set; } = string.Empty;
        public List<string> PickOne { get; } = new();
        public int Min { get; set; } = 1;
        public int Max { get; set; } = 1;
        public int Chance { get; set; } = 100;
        public int MinTier { get; set; } = 0;
        public int MaxTier { get; set; } = 0;
        public List<int> MinByTier { get; } = new();
        public List<int> MaxByTier { get; } = new();
        public bool Tier3OptionGated { get; set; } = false;
        public string DropOnceKey { get; set; } = string.Empty;
    }

    internal sealed class ContainerLootRule
    {
        public string Group { get; set; } = string.Empty;
        public List<string> MatchPrefixes { get; } = new();
        public List<string> MatchContains { get; } = new();
        public int ArrowheadChance { get; set; }
        public int ArrowheadMinBase { get; set; }
        public int ArrowheadMinPerTier { get; set; }
        public int ArrowheadMaxBase { get; set; }
        public int ArrowheadMaxPerTier { get; set; }
        public int CharredChance { get; set; }
        public int CharredMin { get; set; }
        public int CharredMax { get; set; }
        public List<ContainerExtraDrop> ExtraDrops { get; } = new();
    }

    internal sealed class ContainerExtraDrop
    {
        public string InvItem { get; set; } = string.Empty;
        public string LootItem { get; set; } = string.Empty;
        public int Min { get; set; } = 1;
        public int Max { get; set; } = 1;
        public int Chance { get; set; } = 10;
    }
}
