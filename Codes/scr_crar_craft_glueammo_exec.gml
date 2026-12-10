function scr_crar_craft_glueammo_exec()
{
    var recipeKey = argument0;
    var menuInst = id;
    var isBolt = (recipeKey == "crar_gluetipped_bolts");
    var outObj = isBolt ? o_inv_crar_gluetipped_bolts : o_inv_crar_gluetipped_arrows;

    var kitInst = -4;
    var bushInst = -4;
    var featherList = [];
    var glueList = [];

    var slotCount = instance_number(o_inv_slot);
    for (var idx = 0; idx < slotCount; idx++)
    {
        var sInst = instance_find(o_inv_slot, idx);
        if (!instance_exists(sInst) || sInst.slotDestroyed || sInst.owner != menuInst)
        {
            continue;
        }
        if (sInst.object_index == o_inv_craftkit && !instance_exists(kitInst))
        {
            kitInst = sInst;
        }
        else if (sInst.object_index == o_inv_campfire_kit && !instance_exists(bushInst))
        {
            bushInst = sInst;
        }
        else if (sInst.object_index == o_inv_crar_feathers)
        {
            array_push(featherList, sInst);
        }
        else if (sInst.object_index == o_inv_crar_hideglue)
        {
            array_push(glueList, sInst);
        }
    }

    if (instance_exists(bushInst))
    {
        with (bushInst)
        {
            scr_item_destroy();
        }
    }

    var remFeathers = 10;
    for (var idxF = 0; idxF < array_length(featherList); idxF++)
    {
        if (remFeathers <= 0)
        {
            break;
        }
        var fInst = featherList[idxF];
        if (!instance_exists(fInst))
        {
            continue;
        }
        var takeF = min(remFeathers, fInst.stack);
        fInst.stack -= takeF;
        remFeathers -= takeF;
        if (fInst.stack <= 0)
        {
            with (fInst)
            {
                scr_item_destroy();
            }
        }
        else
        {
            with (fInst)
            {
                scr_item_stack_build();
            }
        }
    }

    var remGlue = 10;
    for (var idxG = 0; idxG < array_length(glueList); idxG++)
    {
        if (remGlue <= 0)
        {
            break;
        }
        var gInst = glueList[idxG];
        if (!instance_exists(gInst))
        {
            continue;
        }
        var takeG = min(remGlue, gInst.stack);
        gInst.stack -= takeG;
        remGlue -= takeG;
        if (gInst.stack <= 0)
        {
            with (gInst)
            {
                scr_item_destroy();
            }
        }
        else
        {
            with (gInst)
            {
                scr_item_stack_build();
            }
        }
    }

    if (!menuInst.workbench && instance_exists(kitInst))
    {
        with (kitInst)
        {
            charge--;
            if (charge <= 0)
            {
                scr_item_destroy();
            }
        }
    }

    var minY = isBolt ? global.crar_glue_bolts_min : global.crar_glue_arrows_min;
    var maxY = isBolt ? global.crar_glue_bolts_max : global.crar_glue_arrows_max;
    maxY = max(minY, maxY);
    var craftTotal = irandom_range(minY, maxY);

    var targetOut = -4;
    var remaining = craftTotal;
    while (remaining > 0)
    {
        var chunk = min(remaining, 20);
        remaining -= chunk;
        var spawned = scr_inventory_add_item(outObj, menuInst, chunk, true, -4, false);
        if (instance_exists(spawned))
        {
            spawned.sh_diss = 200;
            ds_map_replace(spawned.data, "i_index", spawned.i_index);
            targetOut = spawned;
            if (!scr_inventory_add(menuInst, spawned, [menuInst.consumsContainer]))
            {
                with (spawned)
                {
                    forced_drop = true;
                    event_user(15);
                }
                if (instance_exists(spawned) && instance_exists(spawned.loot_object))
                {
                    targetOut = spawned.loot_object;
                }
            }
        }
    }

    return targetOut;
}
