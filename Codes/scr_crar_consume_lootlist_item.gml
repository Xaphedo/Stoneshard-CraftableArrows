function scr_crar_consume_lootlist_item()
{
    var lootList = argument0;
    var targetObjName = argument1;
    var qtyNeeded = argument2;
    if (!ds_exists(lootList, ds_type_list) || qtyNeeded <= 0)
    {
        return 0;
    }

    var remaining = qtyNeeded;
    var idx = 0;
    while (idx < ds_list_size(lootList) && remaining > 0)
    {
        var entry = ds_list_find_value(lootList, idx);
        if (!ds_exists(entry, ds_type_list))
        {
            idx += 1;
            continue;
        }
        var entryName = ds_list_find_value(entry, 0);
        if (entryName == targetObjName)
        {
            var entryStack = max(1, ds_list_find_value(entry, 6));
            var takeNow = min(remaining, entryStack);
            var newStack = entryStack - takeNow;
            remaining -= takeNow;

            if (newStack <= 0)
            {
                __dsDebuggerListDestroy(entry);
                ds_list_delete(lootList, idx);
                continue;
            }
            else
            {
                ds_list_set(entry, 6, newStack);
                var newIdx = (newStack <= 5) ? max(0, newStack - 1) : 5;
                if (targetObjName == "o_inv_crar_hideglue")
                {
                    var glueRatio = newStack / 500;
                    if (glueRatio <= 0.1) newIdx = 0;
                    else if (glueRatio <= 0.2) newIdx = 1;
                    else if (glueRatio <= 0.5) newIdx = 2;
                    else if (glueRatio <= 0.6) newIdx = 3;
                    else if (glueRatio <= 0.9) newIdx = 4;
                    else newIdx = 5;
                }
                ds_list_set(entry, 4, newIdx);
                var entryData = ds_list_find_value(entry, 1);
                if (ds_exists(entryData, ds_type_map))
                {
                    ds_map_replace(entryData, "i_index", newIdx);
                }
            }
            idx += 1;
        }
        else
        {
            var itemData = ds_list_find_value(entry, 1);
            if (ds_exists(itemData, ds_type_map))
            {
                var subList = ds_map_find_value(itemData, "lootList");
                if (!__is_undefined(subList) && ds_exists(subList, ds_type_list))
                {
                    var subTaken = scr_crar_consume_lootlist_item(subList, targetObjName, remaining);
                    remaining -= subTaken;
                }
            }
            idx += 1;
        }
    }

    return qtyNeeded - remaining;
}
