event_inherited();
if (settingKind == 0)
{
    global.crar_arrowheads_easy_sell = selected;
}
else if (settingKind == 1)
{
    global.crar_arrowheads_in_purses = selected;
}
else if (settingKind == 2)
{
    global.crar_hide_charred_no_sticks = selected;
}
else if (settingKind == 3)
{
    global.crar_t3_ammo_gated = selected;
}
if (crarReady)
{
    scr_crar_settings_save();
    scr_crar_apply_runtime_settings();
}
