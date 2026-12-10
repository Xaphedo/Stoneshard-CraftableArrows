function scr_crar_settings_reset()
{
    global.crar_arrowheads_easy_sell = (__CRAR_DEF_EASY_SELL__ != 0);
    global.crar_arrowheads_in_purses = (__CRAR_DEF_IN_PURSES__ != 0);
    global.crar_t3_ammo_gated = (__CRAR_DEF_T3_AMMO_GATED__ != 0);
    global.crar_hide_charred_no_sticks = (__CRAR_DEF_HIDE_CHARRED_NO_STICKS__ != 0);
    global.crar_charred_arrows_min = __CRAR_DEF_CHAR_ARR_MIN__;
    global.crar_charred_arrows_max = __CRAR_DEF_CHAR_ARR_MAX__;
    global.crar_charred_bolts_min = __CRAR_DEF_CHAR_BLT_MIN__;
    global.crar_charred_bolts_max = __CRAR_DEF_CHAR_BLT_MAX__;
    global.crar_charred_dmg = __CRAR_DEF_CHAR_DMG__;
    global.crar_charred_ap = __CRAR_DEF_CHAR_AP__;
    global.crar_glue_arrows_min = __CRAR_DEF_GLUE_ARR_MIN__;
    global.crar_glue_arrows_max = __CRAR_DEF_GLUE_ARR_MAX__;
    global.crar_glue_bolts_min = __CRAR_DEF_GLUE_BLT_MIN__;
    global.crar_glue_bolts_max = __CRAR_DEF_GLUE_BLT_MAX__;
    global.crar_glue_dmg = __CRAR_DEF_GLUE_DMG__;
    global.crar_glue_ap = __CRAR_DEF_GLUE_AP__;
    global.crar_glue_acc = __CRAR_DEF_GLUE_ACC__;
    global.crar_glue_damage_type = __CRAR_DEF_GLUE_DMGTYPE__;
    global.crar_fragile_break_divisor = __CRAR_DEF_FRAG_DIV__;
    global.crar_regular_tip_drop_chance = __CRAR_DEF_REG_DROP__;
    global.crar_fragile_tip_drop_chance = __CRAR_DEF_FRAG_DROP__;
    scr_crar_settings_save();
    scr_crar_apply_runtime_settings();
}
