function scr_crar_register_missile_data()
{
    if (!variable_global_exists("missleData") || !ds_exists(global.missleData, ds_type_map))
    {
        return 0;
    }

    var charDmg = variable_global_exists("crar_charred_dmg") ? global.crar_charred_dmg : __CRAR_DEF_CHAR_DMG__;
    var charAp = variable_global_exists("crar_charred_ap") ? global.crar_charred_ap : __CRAR_DEF_CHAR_AP__;
    var glueDmg = variable_global_exists("crar_glue_dmg") ? global.crar_glue_dmg : __CRAR_DEF_GLUE_DMG__;
    var glueAp = variable_global_exists("crar_glue_ap") ? global.crar_glue_ap : __CRAR_DEF_GLUE_AP__;
    var glueAcc = variable_global_exists("crar_glue_acc") ? global.crar_glue_acc : __CRAR_DEF_GLUE_ACC__;

    ds_map_replace(global.missleData, "o_inv_crar_charredtip_arrows", [s_crar_charredtip_arrow_shoot, o_crar_charredtip_arrow_used, -4, -4, o_loot_crar_charredtip_arrows]);
    ds_map_replace(global.missleData, "o_inv_crar_gluetipped_arrows", [s_crar_gluetipped_arrow_shoot, o_crar_gluetipped_arrow_used, -4, -4, o_loot_crar_gluetipped_arrows]);
    ds_map_replace(global.missleData, "o_inv_crar_fragile_leafshaped_arrows", [s_crar_fragile_leafshaped_arrow_shoot, o_crar_fragile_leafshaped_arrow_used, -4, -4, o_loot_crar_fragile_leafshaped_arrows]);
    ds_map_replace(global.missleData, "o_inv_crar_fragile_broadhead_arrows", [s_crar_fragile_broadhead_arrow_shoot, o_crar_fragile_broadhead_arrow_used, -4, -4, o_loot_crar_fragile_broadhead_arrows]);
    ds_map_replace(global.missleData, "o_inv_crar_fragile_bodkin_arrows", [s_crar_fragile_bodkin_arrow_shoot, o_crar_fragile_bodkin_arrow_used, -4, -4, o_loot_crar_fragile_bodkin_arrows]);
    ds_map_replace(global.missleData, "o_inv_crar_fragile_hammer_arrows", [s_crar_fragile_hammer_arrow_shoot, o_crar_fragile_hammer_arrow_used, -4, -4, o_loot_crar_fragile_hammer_arrows]);
    ds_map_replace(global.missleData, "o_inv_crar_hammer_arrows", [s_crar_hammer_arrow_shoot, o_crar_hammer_arrow_used, -4, -4, o_loot_crar_hammer_arrows]);
    ds_map_replace(global.missleData, "o_inv_crar_rondel_arrows", [s_crar_rondel_arrow_shoot, o_crar_rondel_arrow_used, -4, -4, o_loot_crar_rondel_arrows]);
    ds_map_replace(global.missleData, "o_inv_crar_sawtooth_arrows", [s_crar_sawtooth_arrow_shoot, o_crar_sawtooth_arrow_used, -4, -4, o_loot_crar_sawtooth_arrows]);

    var charBoltMap = __dsDebuggerMapCreate();
    ds_map_add(charBoltMap, "Weapon_Damage", charDmg);
    ds_map_add(charBoltMap, "Armor_Piercing", charAp);
    ds_map_replace(global.missleData, "o_inv_crar_charredtip_bolts", [s_crar_charredtip_bolt_shoot, o_crar_charredtip_bolt_used, charBoltMap, 6384, o_loot_crar_charredtip_bolts]);

    var glueBoltMap = __dsDebuggerMapCreate();
    ds_map_add(glueBoltMap, "Weapon_Damage", glueDmg);
    ds_map_add(glueBoltMap, "Armor_Piercing", glueAp);
    ds_map_add(glueBoltMap, "Hit_Chance", glueAcc);
    ds_map_replace(global.missleData, "o_inv_crar_gluetipped_bolts", [s_crar_gluetipped_bolt_shoot, o_crar_gluetipped_bolt_used, glueBoltMap, 6384, o_loot_crar_gluetipped_bolts]);

    ds_map_replace(global.missleData, "o_inv_crar_fragile_leafshaped_bolts", [s_crar_fragile_leafshaped_bolt_shoot, o_crar_fragile_leafshaped_bolt_used, __dsDebuggerMapCreate(), 6384, o_loot_crar_fragile_leafshaped_bolts]);

    var fragBroadBoltMap = __dsDebuggerMapCreate();
    ds_map_add(fragBroadBoltMap, "Weapon_Damage", 10);
    ds_map_add(fragBroadBoltMap, "Bodypart_Damage", 25);
    ds_map_add(fragBroadBoltMap, "Armor_Piercing", -15);
    ds_map_add(fragBroadBoltMap, "Hit_Chance", -10);
    ds_map_replace(global.missleData, "o_inv_crar_fragile_broadhead_bolts", [s_crar_fragile_broadhead_bolt_shoot, o_crar_fragile_broadhead_bolt_used, fragBroadBoltMap, 6382, o_loot_crar_fragile_broadhead_bolts]);

    var fragBodkinBoltMap = __dsDebuggerMapCreate();
    ds_map_add(fragBodkinBoltMap, "Weapon_Damage", -20);
    ds_map_add(fragBodkinBoltMap, "Armor_Piercing", 20);
    ds_map_add(fragBodkinBoltMap, "Hit_Chance", 10);
    ds_map_replace(global.missleData, "o_inv_crar_fragile_bodkin_bolts", [s_crar_fragile_bodkin_bolt_shoot, o_crar_fragile_bodkin_bolt_used, fragBodkinBoltMap, 6383, o_loot_crar_fragile_bodkin_bolts]);

    var hammerBoltMap = __dsDebuggerMapCreate();
    ds_map_add(hammerBoltMap, "Weapon_Damage", -10);
    ds_map_add(hammerBoltMap, "Stagger_Chance", 20);
    ds_map_add(hammerBoltMap, "Knockback_Chance", 15);
    ds_map_add(hammerBoltMap, "Armor_Piercing", -65);
    ds_map_add(hammerBoltMap, "Bleeding_Chance", -25);
    ds_map_add(hammerBoltMap, "Range", -1);
    ds_map_replace(global.missleData, "o_inv_crar_hammer_bolts", [s_crar_hammer_bolt_shoot, o_crar_hammer_bolt_used, hammerBoltMap, 6384, o_loot_crar_hammer_bolts]);

    var fragHammerBoltMap = __dsDebuggerMapCreate();
    ds_map_add(fragHammerBoltMap, "Weapon_Damage", -10);
    ds_map_add(fragHammerBoltMap, "Stagger_Chance", 20);
    ds_map_add(fragHammerBoltMap, "Knockback_Chance", 15);
    ds_map_add(fragHammerBoltMap, "Armor_Piercing", -65);
    ds_map_add(fragHammerBoltMap, "Bleeding_Chance", -25);
    ds_map_add(fragHammerBoltMap, "Range", -1);
    ds_map_replace(global.missleData, "o_inv_crar_fragile_hammer_bolts", [s_crar_fragile_hammer_bolt_shoot, o_crar_fragile_hammer_bolt_used, fragHammerBoltMap, 6384, o_loot_crar_fragile_hammer_bolts]);

    var rondelBoltMap = __dsDebuggerMapCreate();
    ds_map_add(rondelBoltMap, "Armor_Piercing", 35);
    ds_map_add(rondelBoltMap, "Armor_Damage", 30);
    ds_map_add(rondelBoltMap, "Range", -3);
    ds_map_replace(global.missleData, "o_inv_crar_rondel_bolts", [s_crar_rondel_bolt_shoot, o_crar_rondel_bolt_used, rondelBoltMap, 6383, o_loot_crar_rondel_bolts]);

    var sawtoothBoltMap = __dsDebuggerMapCreate();
    ds_map_add(sawtoothBoltMap, "Weapon_Damage", 20);
    ds_map_add(sawtoothBoltMap, "Bleeding_Chance", 25);
    ds_map_add(sawtoothBoltMap, "Armor_Piercing", -35);
    ds_map_replace(global.missleData, "o_inv_crar_sawtooth_bolts", [s_crar_sawtooth_bolt_shoot, o_crar_sawtooth_bolt_used, sawtoothBoltMap, 6382, o_loot_crar_sawtooth_bolts]);
}
