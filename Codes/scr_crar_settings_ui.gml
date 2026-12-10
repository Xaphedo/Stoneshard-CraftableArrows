function scr_crar_settings_ui()
{
    var parentContainer = argument0;
    var headerWidth = argument1;
    var uiDepth = argument2;

    var sectionContainer = scr_guiCreateContainer(parentContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    var headerInst = scr_guiCreateSimple(sectionContainer, o_settings_menu_header, uiDepth - 1);
    headerInst.text = ds_map_find_value_ext(global.color_hovers_text, "crar_set_header", "Craftable Arrows");
    headerInst.image_xscale = headerWidth;
    headerInst.image_yscale = 26;
    scr_guiSizeUpdate(headerInst, headerInst.image_xscale, headerInst.image_yscale);

    var bodyContainer = scr_guiCreateContainer(sectionContainer, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    scr_guiContainerSpaceUpdate(bodyContainer, 5, 4, 0, 4);
    scr_guiContainerChildrenSpaceUpdate(bodyContainer, 0, 14);

__CRAR_SETTINGS_UI_CONTROLS__
}
