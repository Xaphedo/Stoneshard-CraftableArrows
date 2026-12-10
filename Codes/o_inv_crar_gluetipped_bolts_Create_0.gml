event_inherited();
var dmgVal = variable_global_exists("crar_glue_dmg") ? global.crar_glue_dmg : -75;
var accVal = variable_global_exists("crar_glue_acc") ? global.crar_glue_acc : 10;
var apVal = variable_global_exists("crar_glue_ap") ? global.crar_glue_ap : -75;
scr_consum_attribute_simple_add("Weapon_Damage", dmgVal, true);
scr_consum_attribute_simple_add("Hit_Chance", accVal, true);
scr_consum_attribute_simple_add("Armor_Piercing", apVal, true);
