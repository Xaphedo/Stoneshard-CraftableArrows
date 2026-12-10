event_inherited();
var glueDesc = ds_map_find_value_ext(global.consum_desc, "crar_hideglue", "");
if (variable_instance_exists(id, "desc") && glueDesc != "")
{
    desc = desc + "\n\n" + glueDesc;
}
