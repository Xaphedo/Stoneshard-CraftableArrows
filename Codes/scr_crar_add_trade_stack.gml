function scr_crar_add_trade_stack()
{
    var tradeInvId = argument0;
    var targetObj = argument1;
    var minQty = argument2;
    var maxQty = argument3;
    var stockScale = argument4;

    if (!instance_exists(tradeInvId) || !object_exists(targetObj))
    {
        return 0;
    }

    var scale = max(0.5, stockScale);
    var lo = max(1, round(minQty * scale));
    var hi = max(lo, round(maxQty * scale));
    var totalQty = irandom_range(lo, hi);

    var maxPerStack = 20;
    if (object_is_ancestor(targetObj, o_inv_crar_arrowheads_parent))
    {
        maxPerStack = 100;
    }
    else if (targetObj == o_inv_crar_hideglue)
    {
        maxPerStack = 500;
    }
    else if (object_is_ancestor(targetObj, o_inv_recipes_craft))
    {
        maxPerStack = 1;
        totalQty = 1;
    }

    var remaining = totalQty;
    while (remaining > 0)
    {
        var chunk = min(remaining, maxPerStack);
        remaining -= chunk;
        var spawned = scr_inventory_add_item(targetObj, tradeInvId, chunk, true, -4, true);
        if (instance_exists(spawned))
        {
            spawned.identified = true;
            ds_map_replace(spawned.data, "is_trade_item", true);
            if (ds_list_find_index(tradeInvId.loot_list, spawned) < 0)
            {
                ds_list_add(tradeInvId.loot_list, spawned);
            }
            if (ds_list_find_index(tradeInvId.slot_list, spawned) < 0)
            {
                ds_list_add(tradeInvId.slot_list, spawned);
            }
        }
    }

    return totalQty;
}
