function scr_crar_add_toggle_adv_button()
{
    var parentCont = argument0;
    var uiDepth = argument1;
    var btn = scr_guiCreateInteractive(parentCont, o_button_crar_toggle_adv, uiDepth - 1, 0, 0);
    return btn;
}
