function scr_crar_consume_player_item()
{
    var targetObj = argument0;
    var qtyNeeded = argument1;
    if (!instance_exists(o_inventory) || !object_exists(targetObj) || qtyNeeded <= 0)
    {
        return 0;
    }

    var invId = o_inventory.id;
    var instList = [];
    var otherList = [];
    var totalCount = instance_number(targetObj);
    for (var idx = 0; idx < totalCount; idx++)
    {
        var instRef = instance_find(targetObj, idx);
        if (instance_exists(instRef) && !instRef.slotDestroyed && !instRef.select)
        {
            if (instRef.owner == invId)
            {
                array_push(instList, instRef);
            }
            else if (scr_crar_is_available_owner(instRef.owner))
            {
                array_push(otherList, instRef);
            }
        }
    }
    for (var oIdx = 0; oIdx < array_length(otherList); oIdx++)
    {
        array_push(instList, otherList[oIdx]);
    }

    var remaining = qtyNeeded;
    for (var idx = 0; idx < array_length(instList); idx++)
    {
        if (remaining <= 0)
        {
            break;
        }
        var curInst = instList[idx];
        if (!instance_exists(curInst))
        {
            continue;
        }
        if (curInst.can_stack)
        {
            var takeQty = min(remaining, curInst.stack);
            curInst.stack -= takeQty;
            remaining -= takeQty;
            if (curInst.stack <= 0)
            {
                with (curInst)
                {
                    scr_item_destroy();
                }
            }
            else
            {
                with (curInst)
                {
                    scr_item_stack_build();
                }
            }
        }
        else
        {
            remaining -= 1;
            with (curInst)
            {
                scr_item_destroy();
            }
        }
    }

    if (remaining > 0)
    {
        var targetObjName = object_get_name(targetObj);
        var bagCount = instance_number(c_inv_moneybag);
        for (var bIdx = 0; bIdx < bagCount; bIdx++)
        {
            if (remaining <= 0)
            {
                break;
            }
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
                    var bagTaken = scr_crar_consume_lootlist_item(bagLootList, targetObjName, remaining);
                    remaining -= bagTaken;
                    if (bagTaken > 0 && object_is_ancestor(bagRef.object_index, o_inv_quiver_parent))
                    {
                        var newOrder = [];
                        var qSize = ds_list_size(bagLootList);
                        for (var qIdx = 0; qIdx < qSize; qIdx++)
                        {
                            var qItem = ds_list_find_value(bagLootList, qIdx);
                            var qItemId = ds_list_find_value(qItem, 0);
                            if (!scr_array_contains(newOrder, qItemId))
                            {
                                array_push(newOrder, qItemId);
                            }
                        }
                        bagRef.ammo_order = newOrder;
                    }
                }
            }
        }
    }

    return qtyNeeded - remaining;
}
