function scr_crar_settings_load()
{
    var easySell = __CRAR_DEF_EASY_SELL__;
    var inPurses = __CRAR_DEF_IN_PURSES__;
    var t3AmmoGated = __CRAR_DEF_T3_AMMO_GATED__;
    var hideCharredNoSticks = __CRAR_DEF_HIDE_CHARRED_NO_STICKS__;
    var charArrMin = __CRAR_DEF_CHAR_ARR_MIN__;
    var charArrMax = __CRAR_DEF_CHAR_ARR_MAX__;
    var charBltMin = __CRAR_DEF_CHAR_BLT_MIN__;
    var charBltMax = __CRAR_DEF_CHAR_BLT_MAX__;
    var charDmg = __CRAR_DEF_CHAR_DMG__;
    var charAp = __CRAR_DEF_CHAR_AP__;
    var glueArrMin = __CRAR_DEF_GLUE_ARR_MIN__;
    var glueArrMax = __CRAR_DEF_GLUE_ARR_MAX__;
    var glueBltMin = __CRAR_DEF_GLUE_BLT_MIN__;
    var glueBltMax = __CRAR_DEF_GLUE_BLT_MAX__;
    var glueDmg = __CRAR_DEF_GLUE_DMG__;
    var glueAp = __CRAR_DEF_GLUE_AP__;
    var glueAcc = __CRAR_DEF_GLUE_ACC__;
    var glueDmgType = __CRAR_DEF_GLUE_DMGTYPE__;
    var fragDiv = __CRAR_DEF_FRAG_DIV__;
    var regDrop = __CRAR_DEF_REG_DROP__;
    var fragDrop = __CRAR_DEF_FRAG_DROP__;

    ini_open(__CRAR_INI_FILE__);
    easySell = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_arrowheads_easy_sell", easySell));
    inPurses = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_arrowheads_in_purses", inPurses));
    t3AmmoGated = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_rondel_sawtooth_tier3_plus", t3AmmoGated));
    hideCharredNoSticks = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_hide_charred_no_sticks", hideCharredNoSticks));
    charArrMin = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_charred_arrows_min", charArrMin));
    charArrMax = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_charred_arrows_max", charArrMax));
    charBltMin = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_charred_bolts_min", charBltMin));
    charBltMax = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_charred_bolts_max", charBltMax));
    charDmg = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_charred_dmg", charDmg));
    charAp = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_charred_ap", charAp));
    glueArrMin = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_glue_arrows_min", glueArrMin));
    glueArrMax = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_glue_arrows_max", glueArrMax));
    glueBltMin = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_glue_bolts_min", glueBltMin));
    glueBltMax = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_glue_bolts_max", glueBltMax));
    glueDmg = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_glue_dmg", glueDmg));
    glueAp = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_glue_ap", glueAp));
    glueAcc = floor(ini_read_real(__CRAR_INI_SECTION__, "crar_glue_acc", glueAcc));
    glueDmgType = ini_read_string(__CRAR_INI_SECTION__, "crar_glue_damage_type", glueDmgType);
    fragDiv = ini_read_real(__CRAR_INI_SECTION__, "crar_fragile_break_divisor", fragDiv);
    regDrop = ini_read_real(__CRAR_INI_SECTION__, "crar_regular_tip_drop_chance", regDrop);
    fragDrop = ini_read_real(__CRAR_INI_SECTION__, "crar_fragile_tip_drop_chance", fragDrop);
    ini_close();

    global.crar_arrowheads_easy_sell = (easySell != 0);
    global.crar_arrowheads_in_purses = (inPurses != 0);
    global.crar_t3_ammo_gated = (t3AmmoGated != 0);
    global.crar_hide_charred_no_sticks = (hideCharredNoSticks != 0);
    global.crar_charred_arrows_min = clamp(charArrMin, 0, 20);
    global.crar_charred_arrows_max = max(global.crar_charred_arrows_min, clamp(charArrMax, 0, 20));
    global.crar_charred_bolts_min = clamp(charBltMin, 0, 20);
    global.crar_charred_bolts_max = max(global.crar_charred_bolts_min, clamp(charBltMax, 0, 20));
    global.crar_charred_dmg = clamp(charDmg, -100, 100);
    global.crar_charred_ap = clamp(charAp, -100, 100);
    global.crar_glue_arrows_min = clamp(glueArrMin, 0, 20);
    global.crar_glue_arrows_max = max(global.crar_glue_arrows_min, clamp(glueArrMax, 0, 20));
    global.crar_glue_bolts_min = clamp(glueBltMin, 0, 20);
    global.crar_glue_bolts_max = max(global.crar_glue_bolts_min, clamp(glueBltMax, 0, 20));
    global.crar_glue_dmg = clamp(glueDmg, -100, 100);
    global.crar_glue_ap = clamp(glueAp, -100, 100);
    global.crar_glue_acc = clamp(glueAcc, -50, 50);

    if (glueDmgType != "Blunt_Damage" && glueDmgType != "Piercing_Damage" && glueDmgType != "Slashing_Damage" && glueDmgType != "Rending_Damage")
    {
        glueDmgType = "Blunt_Damage";
    }
    global.crar_glue_damage_type = glueDmgType;

    global.crar_fragile_break_divisor = clamp(fragDiv, 1, 20);
    global.crar_regular_tip_drop_chance = clamp(regDrop, 0, 100);
    global.crar_fragile_tip_drop_chance = clamp(fragDrop, 0, 100);
}
