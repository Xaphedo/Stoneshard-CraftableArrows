function scr_crar_refresh_bolt_maps()
{
    if (!variable_global_exists("missleData") || !ds_exists(global.missleData, ds_type_map))
    {
        return 0;
    }

    var charArr = ds_map_find_value(global.missleData, "o_inv_crar_charredtip_bolts");
    if (is_array(charArr) && ds_exists(charArr[2], ds_type_map))
    {
        ds_map_replace(charArr[2], "Weapon_Damage", global.crar_charred_dmg);
        ds_map_replace(charArr[2], "Armor_Piercing", global.crar_charred_ap);
    }

    var glueArr = ds_map_find_value(global.missleData, "o_inv_crar_gluetipped_bolts");
    if (is_array(glueArr) && ds_exists(glueArr[2], ds_type_map))
    {
        ds_map_replace(glueArr[2], "Weapon_Damage", global.crar_glue_dmg);
        ds_map_replace(glueArr[2], "Armor_Piercing", global.crar_glue_ap);
        ds_map_replace(glueArr[2], "Hit_Chance", global.crar_glue_acc);
    }
}
