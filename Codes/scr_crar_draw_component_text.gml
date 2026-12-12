function scr_crar_draw_component_text()
{
    var drawX = argument0;
    var drawY = argument1;
    var rawText = argument2;
    var baseColor = argument3;
    var maxWidth = argument4;
    var textScale = argument5;

    if (!is_string(rawText) || string_pos("~r~", rawText) == 0)
    {
        scr_drawTextExt(drawX, drawY, rawText, baseColor, maxWidth, 0, 0, global.f_dmg, textScale);
        return 0;
    }

    var tmpMap = __dsDebuggerMapCreate();
    scr_colorTextCreate(tmpMap, rawText, baseColor, maxWidth, textScale);
    scr_colorTextDraw(tmpMap, drawX, drawY);
    __dsDebuggerMapDestroy(tmpMap);
}
