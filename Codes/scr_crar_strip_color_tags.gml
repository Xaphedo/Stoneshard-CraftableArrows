function scr_crar_strip_color_tags()
{
    var rawText = argument0;
    if (!is_string(rawText))
    {
        return string(rawText);
    }

    var cleaned = string_replace_all(rawText, "~r~", "");
    cleaned = string_replace_all(cleaned, "~/~", "");
    return cleaned;
}
