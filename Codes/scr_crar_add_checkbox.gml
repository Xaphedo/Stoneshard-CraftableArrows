function scr_crar_add_checkbox()
{
    var parentCont = argument0;
    var uiDepth = argument1;
    var kindIdx = argument2;
    var labelKey = argument3;
    var tipKey = argument4;
    var isSelected = argument5;

    var cbInst = scr_guiCreateCheckbox(parentCont, o_checkbox_crar_setting, uiDepth);
    cbInst.settingKind = kindIdx;
    cbInst.text = ds_map_find_value_ext(global.color_hovers_text, labelKey, labelKey);
    cbInst.selected = isSelected;
    cbInst.simpleHoverText = ds_map_find_value_ext(global.color_hovers_text, tipKey, "");
    cbInst.drawHover = (cbInst.simpleHoverText != "");
    cbInst.crarReady = true;
    with (cbInst)
    {
        event_user(14);
    }
    return cbInst;
}
