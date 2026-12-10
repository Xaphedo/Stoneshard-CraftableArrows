event_inherited();
var optBlunt = ds_map_find_value_ext(global.color_hovers_text, "crar_dmg_blunt", "Blunt");
var optPierce = ds_map_find_value_ext(global.color_hovers_text, "crar_dmg_piercing", "Piercing");
var optSlash = ds_map_find_value_ext(global.color_hovers_text, "crar_dmg_slashing", "Slashing");
var optRend = ds_map_find_value_ext(global.color_hovers_text, "crar_dmg_rending", "Rending");

ds_list_add(optionsNamesList, optBlunt, optPierce, optSlash, optRend);
ds_list_add(optionsValuesList, "Blunt_Damage", "Piercing_Damage", "Slashing_Damage", "Rending_Damage");

var currentVal = "Blunt_Damage";
if (variable_global_exists("crar_glue_damage_type"))
{
    currentVal = global.crar_glue_damage_type;
}
optionIndex = ds_list_find_index(optionsValuesList, currentVal);
if (optionIndex == -1)
{
    optionIndex = 0;
    global.crar_glue_damage_type = "Blunt_Damage";
}
