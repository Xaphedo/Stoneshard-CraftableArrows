#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using CraftableArrows.Localization;

namespace CraftableArrows.Config;

internal static class SimpleJsonParser
{
    public static object? Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        int i = 0;
        int len = json.Length;
        SkipWhitespace(json, ref i, len);
        return ReadValue(json, ref i, len);
    }

    public static Dictionary<string, string> ParseFlatStringObject(string json)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (Parse(json) is not Dictionary<string, object?> obj)
            return result;

        foreach (KeyValuePair<string, object?> kv in obj)
        {
            if (kv.Value is string s)
                result[kv.Key] = s;
            else if (kv.Value != null)
                result[kv.Key] = Convert.ToString(kv.Value, CultureInfo.InvariantCulture) ?? string.Empty;
        }
        return result;
    }

    private static object? ReadValue(string s, ref int i, int len)
    {
        SkipWhitespace(s, ref i, len);
        if (i >= len)
            throw new FormatException("[CrAr] Unexpected end of JSON.");

        char c = s[i];
        if (c == '{')
            return ReadObject(s, ref i, len);
        if (c == '[')
            return ReadArray(s, ref i, len);
        if (c == '"')
            return ReadString(s, ref i, len);
        if (c == 't' && i + 4 <= len && s.Substring(i, 4) == "true")
        {
            i += 4;
            return true;
        }
        if (c == 'f' && i + 5 <= len && s.Substring(i, 5) == "false")
        {
            i += 5;
            return false;
        }
        if (c == 'n' && i + 4 <= len && s.Substring(i, 4) == "null")
        {
            i += 4;
            return null;
        }

        return ReadNumber(s, ref i, len);
    }

    private static Dictionary<string, object?> ReadObject(string s, ref int i, int len)
    {
        var obj = new Dictionary<string, object?>(StringComparer.Ordinal);
        i++;

        while (true)
        {
            SkipWhitespace(s, ref i, len);
            if (i >= len)
                throw new FormatException("[CrAr] Unterminated JSON object.");
            if (s[i] == '}')
            {
                i++;
                return obj;
            }

            string key = ReadString(s, ref i, len);
            SkipWhitespace(s, ref i, len);
            if (i >= len || s[i] != ':')
                throw new FormatException($"[CrAr] Expected ':' after key '{key}'.");
            i++;

            object? value = ReadValue(s, ref i, len);
            obj[key] = value;

            SkipWhitespace(s, ref i, len);
            if (i < len && s[i] == ',')
            {
                i++;
                continue;
            }
            if (i < len && s[i] == '}')
            {
                i++;
                return obj;
            }

            throw new FormatException($"[CrAr] Expected ',' or '}}' after value for key '{key}'.");
        }
    }

    private static List<object?> ReadArray(string s, ref int i, int len)
    {
        var list = new List<object?>();
        i++;

        while (true)
        {
            SkipWhitespace(s, ref i, len);
            if (i >= len)
                throw new FormatException("[CrAr] Unterminated JSON array.");
            if (s[i] == ']')
            {
                i++;
                return list;
            }

            list.Add(ReadValue(s, ref i, len));

            SkipWhitespace(s, ref i, len);
            if (i < len && s[i] == ',')
            {
                i++;
                continue;
            }
            if (i < len && s[i] == ']')
            {
                i++;
                return list;
            }

            throw new FormatException("[CrAr] Expected ',' or ']' in JSON array.");
        }
    }

    private static string ReadString(string s, ref int i, int len)
    {
        if (i >= len || s[i] != '"')
            throw new FormatException($"[CrAr] Expected '\"' at index {i}.");
        i++;

        var sb = new StringBuilder();
        while (i < len)
        {
            char c = s[i++];
            if (c == '"')
                return sb.ToString();
            if (c == '\\')
            {
                if (i >= len)
                    throw new FormatException("[CrAr] Unterminated escape sequence in JSON string.");
                char esc = s[i++];
                switch (esc)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (i + 4 > len)
                            throw new FormatException("[CrAr] Incomplete \\u escape in JSON string.");
                        int codePoint = int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        sb.Append((char)codePoint);
                        i += 4;
                        break;
                    default:
                        sb.Append(esc);
                        break;
                }
            }
            else
            {
                sb.Append(c);
            }
        }

        throw new FormatException("[CrAr] Unterminated JSON string.");
    }

    private static double ReadNumber(string s, ref int i, int len)
    {
        int start = i;
        while (i < len)
        {
            char c = s[i];
            if ((c >= '0' && c <= '9') || c == '-' || c == '+' || c == '.' || c == 'e' || c == 'E')
                i++;
            else
                break;
        }
        string token = s.Substring(start, i - start);
        if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            throw new FormatException($"[CrAr] Invalid JSON number '{token}'.");
        return value;
    }

    private static void SkipWhitespace(string s, ref int i, int len)
    {
        while (i < len && char.IsWhiteSpace(s[i]))
            i++;
    }
}

internal sealed class PatchConfig
{
    public bool ArrowheadsEasySell { get; set; } = true;
    public bool ArrowheadsInPurses { get; set; } = true;
    public bool RondelSawtoothTier3Plus { get; set; } = true;
    public bool HideCharredWithoutSticks { get; set; } = true;
    public int CharredArrowsMin { get; set; } = 1;
    public int CharredArrowsMax { get; set; } = 1;
    public int CharredBoltsMin { get; set; } = 1;
    public int CharredBoltsMax { get; set; } = 1;
    public int CharredAmmoDamage { get; set; } = -25;
    public int CharredAmmoArmorP { get; set; } = -50;
    public int GlueArrowsMin { get; set; } = 10;
    public int GlueArrowsMax { get; set; } = 10;
    public int GlueBoltsMin { get; set; } = 10;
    public int GlueBoltsMax { get; set; } = 10;
    public int GlueAmmoDamage { get; set; } = -75;
    public int GlueAmmoArmorP { get; set; } = -75;
    public int GlueAmmoAccuracy { get; set; } = 10;
    public string GlueDamageType { get; set; } = "Blunt_Damage";
    public double FragileBreakDivisor { get; set; } = 4.0;
    public double RegularTipDropChance { get; set; } = 50.0;
    public double FragileTipDropChance { get; set; } = 87.5;
    public int HideGlueBasePrice { get; set; } = 2;
    public int HideTier1MaxPrice { get; set; } = 50;
    public double HideTier1Rate { get; set; } = 0.25;
    public int HideTier2MaxPrice { get; set; } = 100;
    public double HideTier2Rate { get; set; } = 0.50;
    public double HideTier3Rate { get; set; } = 0.75;
    public double HideHorseRate { get; set; } = 4.0;

    public static PatchConfig Load(string? overrideRootDir)
    {
        string json = EmbeddedJsonPayloads.DefaultConfigJson;
        if (!string.IsNullOrEmpty(overrideRootDir))
        {
            string overridePath = Path.Combine(overrideRootDir, "Config", "crar_config.json");
            if (File.Exists(overridePath))
            {
                try
                {
                    json = File.ReadAllText(overridePath);
                }
                catch
                {
                    // Fall back to embedded config JSON.
                }
            }
        }

        PatchConfig? parsed = Parse(json);
        return parsed ?? Parse(EmbeddedJsonPayloads.DefaultConfigJson) ?? new PatchConfig();
    }

    private static PatchConfig? Parse(string json)
    {
        if (SimpleJsonParser.Parse(json) is not Dictionary<string, object?> root)
            return null;

        var cfg = new PatchConfig
        {
            ArrowheadsEasySell = ReadBool(root, "arrowheadsEasySell", true),
            ArrowheadsInPurses = ReadBool(root, "arrowheadsInPurses", true),
            RondelSawtoothTier3Plus = ReadBool(root, "rondelSawtoothTier3Plus", true),
            HideCharredWithoutSticks = ReadBool(root, "hideCharredWithoutSticks", true),
            CharredArrowsMin = ClampInt(ReadInt(root, "charredArrowsMin", 1), 0, 20),
            CharredArrowsMax = ClampInt(ReadInt(root, "charredArrowsMax", 1), 0, 20),
            CharredBoltsMin = ClampInt(ReadInt(root, "charredBoltsMin", 1), 0, 20),
            CharredBoltsMax = ClampInt(ReadInt(root, "charredBoltsMax", 1), 0, 20),
            CharredAmmoDamage = ClampInt(ReadInt(root, "charredAmmoDamage", -25), -100, 100),
            CharredAmmoArmorP = ClampInt(ReadInt(root, "charredAmmoArmorP", -50), -100, 100),
            GlueArrowsMin = ClampInt(ReadInt(root, "glueArrowsMin", 10), 0, 20),
            GlueArrowsMax = ClampInt(ReadInt(root, "glueArrowsMax", 10), 0, 20),
            GlueBoltsMin = ClampInt(ReadInt(root, "glueBoltsMin", 10), 0, 20),
            GlueBoltsMax = ClampInt(ReadInt(root, "glueBoltsMax", 10), 0, 20),
            GlueAmmoDamage = ClampInt(ReadInt(root, "glueAmmoDamage", -75), -100, 100),
            GlueAmmoArmorP = ClampInt(ReadInt(root, "glueAmmoArmorP", -75), -100, 100),
            GlueAmmoAccuracy = ClampInt(ReadInt(root, "glueAmmoAccuracy", 10), -50, 50),
            GlueDamageType = ValidateDamageType(ReadString(root, "glueDamageType")),
            FragileBreakDivisor = ClampDouble(ReadDouble(root, "fragileBreakDivisor", 4.0), 1.0, 20.0),
            RegularTipDropChance = ClampDouble(ReadDouble(root, "regularTipDropChance", 50.0), 0.0, 100.0),
            FragileTipDropChance = ClampDouble(ReadDouble(root, "fragileTipDropChance", 87.5), 0.0, 100.0),
            HideGlueBasePrice = Math.Max(1, ReadInt(root, "hideGlueBasePrice", 2)),
            HideTier1MaxPrice = Math.Max(1, ReadInt(root, "hideTier1MaxPrice", 50)),
            HideTier1Rate = ClampDouble(ReadDouble(root, "hideTier1Rate", 0.25), 0.05, 10.0),
            HideTier2MaxPrice = Math.Max(2, ReadInt(root, "hideTier2MaxPrice", 100)),
            HideTier2Rate = ClampDouble(ReadDouble(root, "hideTier2Rate", 0.50), 0.05, 10.0),
            HideTier3Rate = ClampDouble(ReadDouble(root, "hideTier3Rate", 0.75), 0.05, 10.0),
            HideHorseRate = ClampDouble(ReadDouble(root, "hideHorseRate", 4.0), 0.1, 20.0),
        };

        if (cfg.CharredArrowsMax < cfg.CharredArrowsMin) cfg.CharredArrowsMax = cfg.CharredArrowsMin;
        if (cfg.CharredBoltsMax < cfg.CharredBoltsMin) cfg.CharredBoltsMax = cfg.CharredBoltsMin;
        if (cfg.GlueArrowsMax < cfg.GlueArrowsMin) cfg.GlueArrowsMax = cfg.GlueArrowsMin;
        if (cfg.GlueBoltsMax < cfg.GlueBoltsMin) cfg.GlueBoltsMax = cfg.GlueBoltsMin;
        return cfg;
    }

    public string ApplyTemplate(string gml)
    {
        return gml
            .Replace("__CRAR_INI_FILE__", ToGmlStringLiteral(ModConstants.SettingsIniFile))
            .Replace("__CRAR_INI_SECTION__", ToGmlStringLiteral(ModConstants.SettingsIniSection))
            .Replace("__CRAR_DEF_EASY_SELL__", ArrowheadsEasySell ? "1" : "0")
            .Replace("__CRAR_DEF_IN_PURSES__", ArrowheadsInPurses ? "1" : "0")
            .Replace("__CRAR_DEF_T3_AMMO_GATED__", RondelSawtoothTier3Plus ? "1" : "0")
            .Replace("__CRAR_DEF_HIDE_CHARRED_NO_STICKS__", HideCharredWithoutSticks ? "1" : "0")
            .Replace("__CRAR_DEF_CHAR_ARR_MIN__", CharredArrowsMin.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_CHAR_ARR_MAX__", CharredArrowsMax.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_CHAR_BLT_MIN__", CharredBoltsMin.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_CHAR_BLT_MAX__", CharredBoltsMax.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_CHAR_DMG__", CharredAmmoDamage.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_CHAR_AP__", CharredAmmoArmorP.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_GLUE_ARR_MIN__", GlueArrowsMin.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_GLUE_ARR_MAX__", GlueArrowsMax.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_GLUE_BLT_MIN__", GlueBoltsMin.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_GLUE_BLT_MAX__", GlueBoltsMax.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_GLUE_DMG__", GlueAmmoDamage.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_GLUE_AP__", GlueAmmoArmorP.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_GLUE_ACC__", GlueAmmoAccuracy.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_GLUE_DMGTYPE__", ToGmlStringLiteral(GlueDamageType))
            .Replace("__CRAR_DEF_FRAG_DIV__", FragileBreakDivisor.ToString("0.##", CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_REG_DROP__", RegularTipDropChance.ToString("0.##", CultureInfo.InvariantCulture))
            .Replace("__CRAR_DEF_FRAG_DROP__", FragileTipDropChance.ToString("0.##", CultureInfo.InvariantCulture))
            .Replace("__CRAR_GLUE_BASE_PRICE__", HideGlueBasePrice.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_HIDE_T1_MAX__", HideTier1MaxPrice.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_HIDE_T1_RATE__", HideTier1Rate.ToString("0.####", CultureInfo.InvariantCulture))
            .Replace("__CRAR_HIDE_T2_MAX__", HideTier2MaxPrice.ToString(CultureInfo.InvariantCulture))
            .Replace("__CRAR_HIDE_T2_RATE__", HideTier2Rate.ToString("0.####", CultureInfo.InvariantCulture))
            .Replace("__CRAR_HIDE_T3_RATE__", HideTier3Rate.ToString("0.####", CultureInfo.InvariantCulture))
            .Replace("__CRAR_HIDE_HORSE_RATE__", HideHorseRate.ToString("0.####", CultureInfo.InvariantCulture));
    }

    public static string ToGmlStringLiteral(string value)
    {
        string escaped = value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\r", string.Empty)
            .Replace("\n", string.Empty);
        return "\"" + escaped + "\"";
    }

    private static string ValidateDamageType(string? raw)
    {
        return raw switch
        {
            "Blunt_Damage" => "Blunt_Damage",
            "Piercing_Damage" => "Piercing_Damage",
            "Slashing_Damage" => "Slashing_Damage",
            "Rending_Damage" => "Rending_Damage",
            _ => "Blunt_Damage",
        };
    }

    private static string? ReadString(Dictionary<string, object?> obj, string key)
    {
        return obj.TryGetValue(key, out object? val) && val is string s ? s : null;
    }

    private static bool ReadBool(Dictionary<string, object?> obj, string key, bool def)
    {
        if (obj.TryGetValue(key, out object? val))
        {
            if (val is bool b) return b;
            if (val is double d) return d != 0;
        }
        return def;
    }

    private static int ReadInt(Dictionary<string, object?> obj, string key, int def)
    {
        if (obj.TryGetValue(key, out object? val) && val is double d)
            return (int)Math.Round(d);
        return def;
    }

    private static double ReadDouble(Dictionary<string, object?> obj, string key, double def)
    {
        if (obj.TryGetValue(key, out object? val) && val is double d)
            return d;
        return def;
    }

    private static int ClampInt(int v, int min, int max) => v < min ? min : (v > max ? max : v);
    private static double ClampDouble(double v, double min, double max) => v < min ? min : (v > max ? max : v);
}

internal sealed class LocalizationBundle
{
    private readonly Dictionary<string, Dictionary<string, string>> _byLocale;

    private LocalizationBundle(Dictionary<string, Dictionary<string, string>> byLocale)
    {
        _byLocale = byLocale;
    }

    public static LocalizationBundle Load(string? overrideRootDir)
    {
        var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        foreach (string locale in ModConstants.StoneshardLocaleOrder)
        {
            string? json = null;
            if (!string.IsNullOrEmpty(overrideRootDir))
            {
                string overridePath = Path.Combine(overrideRootDir, "Localization", locale + ".json");
                if (File.Exists(overridePath))
                {
                    try
                    {
                        json = File.ReadAllText(overridePath);
                    }
                    catch
                    {
                        // Fall back to embedded JSON.
                    }
                }
            }

            if (json == null && EmbeddedJsonPayloads.LocaleJson.TryGetValue(locale, out string? embedded))
                json = embedded;

            Dictionary<string, string> parsed = json != null
                ? SimpleJsonParser.ParseFlatStringObject(json)
                : new Dictionary<string, string>(StringComparer.Ordinal);
            result[locale] = parsed;
        }

        return new LocalizationBundle(result);
    }

    public string BuildTableRow(string key, string jsonKey, string[] headerColumns, bool hasTrailingDelimiter)
    {
        int totalParts = headerColumns.Length;
        var cells = new string[totalParts];
        cells[0] = SanitizeTableCell(key);

        int lastContentCol = hasTrailingDelimiter ? totalParts - 2 : totalParts - 1;
        for (int col = 1; col <= lastContentCol; col++)
        {
            string? locale = ResolveLocaleForHeader(headerColumns[col], col);
            if (locale == null)
            {
                cells[col] = string.Empty;
            }
            else
            {
                cells[col] = SanitizeTableCell(GetValueWithFallback(locale, jsonKey));
            }
        }

        if (hasTrailingDelimiter && totalParts > 1)
        {
            cells[totalParts - 1] = string.Empty;
        }

        return string.Join(";", cells);
    }

    private static string? ResolveLocaleForHeader(string rawHeader, int colIndex)
    {
        string h = rawHeader.Trim();
        if (h.Length == 0)
        {
            if (colIndex >= 1 && colIndex <= ModConstants.StoneshardLocaleOrder.Length)
                return ModConstants.StoneshardLocaleOrder[colIndex - 1];
            return null;
        }

        if (h.IndexOf("Русский", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("Russian", StringComparison.OrdinalIgnoreCase) >= 0) return "ru-RU";
        if (h.IndexOf("English", StringComparison.OrdinalIgnoreCase) >= 0) return "en-US";
        if (h.IndexOf("中文", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("Chinese", StringComparison.OrdinalIgnoreCase) >= 0) return "zh-CN";
        if (h.IndexOf("Deutsch", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("German", StringComparison.OrdinalIgnoreCase) >= 0) return "de-DE";
        if (h.IndexOf("Español", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("Spanish", StringComparison.OrdinalIgnoreCase) >= 0) return "es-419";
        if (h.IndexOf("Français", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("French", StringComparison.OrdinalIgnoreCase) >= 0) return "fr-FR";
        if (h.IndexOf("Italiano", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("Italian", StringComparison.OrdinalIgnoreCase) >= 0) return "it-IT";
        if (h.IndexOf("Português", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("Portuguese", StringComparison.OrdinalIgnoreCase) >= 0) return "pt-BR";
        if (h.IndexOf("Polski", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("Polish", StringComparison.OrdinalIgnoreCase) >= 0) return "pl-PL";
        if (h.IndexOf("Türkçe", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("Turkish", StringComparison.OrdinalIgnoreCase) >= 0) return "tr-TR";
        if (h.IndexOf("日本語", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("Japanese", StringComparison.OrdinalIgnoreCase) >= 0) return "ja-JP";
        if (h.IndexOf("한국어", StringComparison.OrdinalIgnoreCase) >= 0 || h.IndexOf("Korean", StringComparison.OrdinalIgnoreCase) >= 0) return "ko-KR";

        return "en-US";
    }

    private string GetValueWithFallback(string locale, string jsonKey)
    {
        if (_byLocale.TryGetValue(locale, out Dictionary<string, string>? dict)
            && dict.TryGetValue(jsonKey, out string? val))
        {
            return val;
        }

        if (_byLocale.TryGetValue("en-US", out Dictionary<string, string>? enDict)
            && enDict.TryGetValue(jsonKey, out string? enVal))
        {
            return enVal;
        }

        return string.Empty;
    }

    private static string SanitizeTableCell(string value)
    {
        return value
            .Replace("\r", string.Empty)
            .Replace("\n", "#")
            .Replace(";", ",");
    }
}
