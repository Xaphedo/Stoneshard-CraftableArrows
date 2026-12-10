function scr_crar_craft_hideglue_exec()
{
    var menuInst = id;
    var itemArr = menuInst.item_array;
    var hideInst = -4;
    var kitInst = -4;

    for (var idx = 0; idx < array_length(itemArr); idx++)
    {
        var entry = itemArr[idx];
        if (!instance_exists(entry))
        {
            continue;
        }
        if (entry.object_index == o_inv_craftkit)
        {
            kitInst = entry;
        }
        else if (object_is_ancestor(entry.object_index, o_inv_hide)
            || (variable_instance_exists(entry, "category") && ds_exists(entry.category, ds_type_list) && ds_list_find_index(entry.category, "hide") >= 0)
            || (variable_instance_exists(entry, "additional_category") && entry.additional_category == "hide")
            || (variable_instance_exists(entry, "idName") && is_string(entry.idName) && string_pos("hide_", entry.idName) == 1))
        {
            hideInst = entry;
        }
    }

    if (!instance_exists(hideInst))
    {
        return -4;
    }

    var hidePrice = max(1, hideInst.base_price);
    var rate = __CRAR_HIDE_T3_RATE__;
    if (hideInst.idName == "hide_horse")
    {
        rate = __CRAR_HIDE_HORSE_RATE__;
    }
    else if (hidePrice <= __CRAR_HIDE_T1_MAX__)
    {
        rate = __CRAR_HIDE_T1_RATE__;
    }
    else if (hidePrice <= __CRAR_HIDE_T2_MAX__)
    {
        rate = __CRAR_HIDE_T2_RATE__;
    }

    var glueUnits = max(1, ceil(((hidePrice * rate) / __CRAR_GLUE_BASE_PRICE__) - 0.0001));

    with (hideInst)
    {
        scr_item_destroy();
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

    var targetOut = -4;
    var remaining = glueUnits;
    while (remaining > 0)
    {
        var chunk = min(remaining, 500);
        remaining -= chunk;
        var spawned = scr_inventory_add_item(o_inv_crar_hideglue, menuInst, chunk, true, -4, false);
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
