function scr_crar_loot_chickencoop()
{
    var eggCount = 0;
    repeat (5)
    {
        if (scr_chance_value(33))
        {
            scr_inventory_add_item(o_inv_egg);
            eggCount += 1;
        }
    }

    if (eggCount > 0)
    {
        var totalFeathers = 0;
        repeat (eggCount)
        {
            totalFeathers += irandom_range(__CRAR_COOP_FEATHER_MIN__, __CRAR_COOP_FEATHER_MAX__);
        }
        if (totalFeathers > 0)
        {
            scr_inventory_add_item(o_inv_crar_feathers, id, totalFeathers);
        }
    }
}
