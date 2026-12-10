function scr_crar_count_player_item()
{
    var targetObj = argument0;
    if (!instance_exists(o_inventory) || !object_exists(targetObj))
    {
        return 0;
    }

    var totalQty = 0;
    var totalCount = instance_number(targetObj);
    for (var idx = 0; idx < totalCount; idx++)
    {
        var instRef = instance_find(targetObj, idx);
        if (instance_exists(instRef) && !instRef.slotDestroyed && !instRef.select && scr_crar_is_available_owner(instRef.owner))
        {
            if (instRef.can_stack)
            {
                totalQty += max(0, instRef.stack);
            }
            else
            {
                totalQty += 1;
            }
        }
    }

    var targetObjName = object_get_name(targetObj);
    var bagCount = instance_number(c_inv_moneybag);
    for (var bIdx = 0; bIdx < bagCount; bIdx++)
    {
        var bagRef = instance_find(c_inv_moneybag, bIdx);
        if (!instance_exists(bagRef) || bagRef.slotDestroyed || bagRef.is_open)
        {
            continue;
        }
        if (instance_exists(bagRef.owner) && bagRef.owner.object_index == o_trade_inventory)
        {
            continue;
        }
        if (!bagRef.equipped && !scr_crar_is_available_owner(bagRef.owner))
        {
            continue;
        }
        if (ds_exists(bagRef.data, ds_type_map))
        {
            var bagLootList = ds_map_find_value(bagRef.data, "lootList");
            if (!__is_undefined(bagLootList) && ds_exists(bagLootList, ds_type_list))
            {
                totalQty += scr_crar_count_lootlist_item(bagLootList, targetObjName);
            }
        }
    }

    return totalQty;
}
