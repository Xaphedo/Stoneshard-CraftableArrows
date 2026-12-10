function scr_crar_sync_arrowhead_flags()
{
    var instRef = id;
    if (argument_count > 0 && instance_exists(argument0))
    {
        instRef = argument0;
    }

    with (instRef)
    {
        var allowPurse = true;
        if (variable_global_exists("crar_arrowheads_in_purses"))
        {
            allowPurse = global.crar_arrowheads_in_purses;
        }
        is_purse = allowPurse;

        var easySell = true;
        if (variable_global_exists("crar_arrowheads_easy_sell"))
        {
            easySell = global.crar_arrowheads_easy_sell;
        }

        if (variable_instance_exists(id, "category") && ds_exists(category, ds_type_list))
        {
            __dsDebuggerListClear(category);
            ds_list_add(category, "material");
            if (easySell)
            {
                ds_list_add(category, "valuable");
            }

            if (variable_instance_exists(id, "type"))
            {
                var catCount = ds_list_size(category);
                var rebuiltType = "";
                for (var cIdx = 0; cIdx < catCount; cIdx++)
                {
                    var cKey = ds_list_find_value(category, cIdx);
                    var cLbl = ds_map_find_value_ext(global.consum_type, cKey, "");
                    if (cLbl != "")
                    {
                        rebuiltType = (rebuiltType == "") ? cLbl : (rebuiltType + ", " + cLbl);
                    }
                }
                type = rebuiltType;
            }
        }

        if (variable_instance_exists(id, "trade_category_list") && ds_exists(trade_category_list, ds_type_list))
        {
            var tIdx = ds_list_find_index(trade_category_list, "valuable");
            if (easySell && tIdx < 0)
            {
                ds_list_add(trade_category_list, "valuable");
            }
            else if (!easySell && tIdx >= 0)
            {
                ds_list_delete(trade_category_list, tIdx);
            }
        }
    }
}
