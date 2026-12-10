function scr_crar_count_lootlist_item()
{
    var lootList = argument0;
    var targetObjName = argument1;
    if (!ds_exists(lootList, ds_type_list))
    {
        return 0;
    }

    var totalQty = 0;
    var listSize = ds_list_size(lootList);
    for (var idx = 0; idx < listSize; idx++)
    {
        var entry = ds_list_find_value(lootList, idx);
        if (!ds_exists(entry, ds_type_list))
        {
            continue;
        }
        var entryName = ds_list_find_value(entry, 0);
        if (entryName == targetObjName)
        {
            totalQty += max(1, ds_list_find_value(entry, 6));
        }
        else
        {
            var itemData = ds_list_find_value(entry, 1);
            if (ds_exists(itemData, ds_type_map))
            {
                var subList = ds_map_find_value(itemData, "lootList");
                if (!__is_undefined(subList) && ds_exists(subList, ds_type_list))
                {
                    totalQty += scr_crar_count_lootlist_item(subList, targetObjName);
                }
            }
        }
    }
    return totalQty;
}
