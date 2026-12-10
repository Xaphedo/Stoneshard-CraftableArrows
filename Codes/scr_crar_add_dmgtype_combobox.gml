function scr_crar_add_dmgtype_combobox()
{
    var parentCont = argument0;
    var uiDepth = argument1;

    var grp = scr_guiCreateContainer(parentCont, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    scr_guiContainerChildrenSpaceUpdate(grp, 0, 2);
    var labelColor = make_colour_rgb(149, 121, 106);
    var dmgTypeLbl = ds_map_find_value_ext(global.color_hovers_text, "crar_set_glue_dmgtype", "Glue-Tipped ammo damage type");
    scr_guiCreateText(grp, uiDepth - 1, 0, 0, dmgTypeLbl, labelColor);
    scr_guiCreateCombobox(grp, o_combobox_crar_dmgtype, uiDepth - 1, 0, 0, "N/A");
}
