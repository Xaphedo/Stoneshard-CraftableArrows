function scr_crar_settings_save()
{
    ini_open(__CRAR_INI_FILE__);
    ini_write_real(__CRAR_INI_SECTION__, "crar_arrowheads_easy_sell", global.crar_arrowheads_easy_sell ? 1 : 0);
    ini_write_real(__CRAR_INI_SECTION__, "crar_arrowheads_in_purses", global.crar_arrowheads_in_purses ? 1 : 0);
    ini_write_real(__CRAR_INI_SECTION__, "crar_rondel_sawtooth_tier3_plus", global.crar_t3_ammo_gated ? 1 : 0);
    ini_write_real(__CRAR_INI_SECTION__, "crar_hide_charred_no_sticks", global.crar_hide_charred_no_sticks ? 1 : 0);
    ini_write_real(__CRAR_INI_SECTION__, "crar_charred_arrows_min", global.crar_charred_arrows_min);
    ini_write_real(__CRAR_INI_SECTION__, "crar_charred_arrows_max", global.crar_charred_arrows_max);
    ini_write_real(__CRAR_INI_SECTION__, "crar_charred_bolts_min", global.crar_charred_bolts_min);
    ini_write_real(__CRAR_INI_SECTION__, "crar_charred_bolts_max", global.crar_charred_bolts_max);
    ini_write_real(__CRAR_INI_SECTION__, "crar_charred_dmg", global.crar_charred_dmg);
    ini_write_real(__CRAR_INI_SECTION__, "crar_charred_ap", global.crar_charred_ap);
    ini_write_real(__CRAR_INI_SECTION__, "crar_glue_arrows_min", global.crar_glue_arrows_min);
    ini_write_real(__CRAR_INI_SECTION__, "crar_glue_arrows_max", global.crar_glue_arrows_max);
    ini_write_real(__CRAR_INI_SECTION__, "crar_glue_bolts_min", global.crar_glue_bolts_min);
    ini_write_real(__CRAR_INI_SECTION__, "crar_glue_bolts_max", global.crar_glue_bolts_max);
    ini_write_real(__CRAR_INI_SECTION__, "crar_glue_dmg", global.crar_glue_dmg);
    ini_write_real(__CRAR_INI_SECTION__, "crar_glue_ap", global.crar_glue_ap);
    ini_write_real(__CRAR_INI_SECTION__, "crar_glue_acc", global.crar_glue_acc);
    ini_write_string(__CRAR_INI_SECTION__, "crar_glue_damage_type", global.crar_glue_damage_type);
    ini_write_real(__CRAR_INI_SECTION__, "crar_fragile_break_divisor", global.crar_fragile_break_divisor);
    ini_write_real(__CRAR_INI_SECTION__, "crar_regular_tip_drop_chance", global.crar_regular_tip_drop_chance);
    ini_write_real(__CRAR_INI_SECTION__, "crar_fragile_tip_drop_chance", global.crar_fragile_tip_drop_chance);
    ini_close();
}
