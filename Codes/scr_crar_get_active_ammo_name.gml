function scr_crar_get_active_ammo_name()
{
    var mainHandItem = argument0;
    if (!instance_exists(mainHandItem))
    {
        return "";
    }

    if (mainHandItem.isCrossbow)
    {
        var loadedBolt = ds_map_find_value_ext(mainHandItem.data, "bolt", "");
        return is_string(loadedBolt) ? loadedBolt : "";
    }

    if (mainHandItem.type == "bow")
    {
        var quiverCount = instance_number(o_inv_quiver_parent);
        for (var idx = 0; idx < quiverCount; idx++)
        {
            var qInst = instance_find(o_inv_quiver_parent, idx);
            if (instance_exists(qInst) && qInst.equipped && qInst.contentType == 5276)
            {
                var lootList = ds_map_find_value(qInst.data, "lootList");
                if (!__is_undefined(lootList) && ds_exists(lootList, ds_type_list) && ds_list_size(lootList) > 0)
                {
                    var firstEntry = ds_list_find_value(lootList, 0);
                    if (ds_exists(firstEntry, ds_type_list) && ds_list_size(firstEntry) > 0)
                    {
                        var qAmmoName = ds_list_find_value(firstEntry, 0);
                        return is_string(qAmmoName) ? qAmmoName : "";
                    }
                }
            }
        }

        var arrCount = instance_number(o_inv_arrows_parent);
        for (var idxA = 0; idxA < arrCount; idxA++)
        {
            var aInst = instance_find(o_inv_arrows_parent, idxA);
            if (instance_exists(aInst) && aInst.equipped)
            {
                return object_get_name(aInst.object_index);
            }
        }
    }

    return "";
}
