function scr_crar_on_wild_nest_harvested()
{
    var nestObj = argument0;
    var eggCount = argument1;

    if (eggCount <= 0 || __CRAR_NEST_FEATHER_CHANCE__ <= 0)
    {
        return 0;
    }

    if (nestObj != o_interactive_nest && !object_is_ancestor(nestObj, o_interactive_nest))
    {
        return 0;
    }

    var totalFeathers = 0;
    repeat (eggCount)
    {
        if (scr_chance_value(__CRAR_NEST_FEATHER_CHANCE__))
        {
            totalFeathers += irandom_range(__CRAR_NEST_FEATHER_MIN__, __CRAR_NEST_FEATHER_MAX__);
        }
    }

    if (totalFeathers > 0)
    {
        scr_crar_add_item_stacked(o_inv_crar_feathers, totalFeathers);
    }

    return totalFeathers;
}
