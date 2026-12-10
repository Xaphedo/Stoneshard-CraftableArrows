event_inherited();
var intVal = clamp(round(value), valueMin, valueMax);
var halfVal = clamp(round(value * 2) / 2, valueMin, valueMax);
var formatted = string(intVal);

switch (settingKind)
{
    case 0:
        global.crar_charred_arrows_min = intVal;
        if (global.crar_charred_arrows_max < intVal) global.crar_charred_arrows_max = intVal;
        break;
    case 1:
        global.crar_charred_arrows_max = max(global.crar_charred_arrows_min, intVal);
        formatted = string(global.crar_charred_arrows_max);
        break;
    case 2:
        global.crar_charred_bolts_min = intVal;
        if (global.crar_charred_bolts_max < intVal) global.crar_charred_bolts_max = intVal;
        break;
    case 3:
        global.crar_charred_bolts_max = max(global.crar_charred_bolts_min, intVal);
        formatted = string(global.crar_charred_bolts_max);
        break;
    case 4:
        global.crar_charred_dmg = intVal;
        formatted = (intVal > 0 ? "+" : "") + string(intVal) + "%";
        break;
    case 5:
        global.crar_charred_ap = intVal;
        formatted = (intVal > 0 ? "+" : "") + string(intVal) + "%";
        break;
    case 6:
        global.crar_glue_arrows_min = intVal;
        if (global.crar_glue_arrows_max < intVal) global.crar_glue_arrows_max = intVal;
        break;
    case 7:
        global.crar_glue_arrows_max = max(global.crar_glue_arrows_min, intVal);
        formatted = string(global.crar_glue_arrows_max);
        break;
    case 8:
        global.crar_glue_bolts_min = intVal;
        if (global.crar_glue_bolts_max < intVal) global.crar_glue_bolts_max = intVal;
        break;
    case 9:
        global.crar_glue_bolts_max = max(global.crar_glue_bolts_min, intVal);
        formatted = string(global.crar_glue_bolts_max);
        break;
    case 10:
        global.crar_glue_dmg = intVal;
        formatted = (intVal > 0 ? "+" : "") + string(intVal) + "%";
        break;
    case 11:
        global.crar_glue_ap = intVal;
        formatted = (intVal > 0 ? "+" : "") + string(intVal) + "%";
        break;
    case 12:
        global.crar_glue_acc = intVal;
        formatted = (intVal > 0 ? "+" : "") + string(intVal) + "%";
        break;
    case 13:
        global.crar_fragile_break_divisor = halfVal;
        formatted = string(halfVal) + "x";
        break;
    case 14:
        global.crar_regular_tip_drop_chance = halfVal;
        formatted = string(halfVal) + "%";
        break;
    case 15:
        global.crar_fragile_tip_drop_chance = halfVal;
        formatted = string(halfVal) + "%";
        break;
}

if (instance_exists(guiParent))
{
    guiParent.valueLeftDraw = false;
    guiParent.valueRightDraw = true;
    guiParent.valueRight = formatted;
}

if (crarReady)
{
    scr_crar_settings_save();
    scr_crar_apply_runtime_settings();
}
