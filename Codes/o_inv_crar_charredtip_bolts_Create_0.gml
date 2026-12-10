event_inherited();
var dmgVal = variable_global_exists("crar_charred_dmg") ? global.crar_charred_dmg : -25;
var apVal = variable_global_exists("crar_charred_ap") ? global.crar_charred_ap : -50;
scr_consum_attribute_simple_add("Weapon_Damage", dmgVal, true);
scr_consum_attribute_simple_add("Armor_Piercing", apVal, true);
