function scr_crar_add_item_stacked()
{
    var targetObj = argument0;
    var qtyToAdd = floor(argument1);
    var strictOwnerOnly = (argument_count >= 3) ? argument2 : false;
    var destOwner = (argument_count >= 4 && instance_exists(argument3)) ? argument3.id : o_inventory.id;
    if (!instance_exists(o_inventory) || !object_exists(targetObj) || qtyToAdd <= 0)
    {
        return -4;
    }

    var invId = o_inventory.id;
    var maxPerStack = 20;
    if (object_is_ancestor(targetObj, o_inv_crar_arrowheads_parent))
    {
        maxPerStack = 100;
    }
    else if (targetObj == o_inv_crar_hideglue || targetObj == o_inv_crar_feathers)
    {
        maxPerStack = 500;
    }

    var remaining = qtyToAdd;
    var lastSpawned = -4;
    while (remaining > 0)
    {
        var chunk = min(remaining, maxPerStack);
        remaining -= chunk;
        var spawned = scr_inventory_add_item(targetObj, destOwner, chunk, true, -4, false);
        if (instance_exists(spawned))
        {
            spawned.sh_diss = 200;
            var placed = scr_inventory_stack(destOwner, spawned, true, strictOwnerOnly, true, strictOwnerOnly);
            if (!placed && destOwner != invId)
            {
                placed = scr_inventory_stack(invId, spawned, true, strictOwnerOnly, true, strictOwnerOnly);
            }
            if (!placed)
            {
                with (spawned)
                {
                    forced_drop = true;
                    event_user(15);
                }
            }
            lastSpawned = spawned;
        }
    }

    return lastSpawned;
}
