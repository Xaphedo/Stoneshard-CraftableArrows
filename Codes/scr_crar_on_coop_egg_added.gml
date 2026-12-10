function scr_crar_on_coop_egg_added()
{
    var containerInst = argument0;
    var itemRef = argument1;
    var lootListRef = argument2;
    var isAdded = argument3;

    if (!isAdded || !instance_exists(containerInst))
    {
        return 0;
    }
    if (containerInst.object_index != o_carvancoop)
    {
        return 0;
    }

    var isEgg = false;
    if (is_string(itemRef) && itemRef == "o_inv_egg")
    {
        isEgg = true;
    }
    else if (is_real(itemRef) && itemRef == o_inv_egg)
    {
        isEgg = true;
    }

    if (!isEgg)
    {
        return 0;
    }

    var featherCount = irandom_range(__CRAR_COOP_FEATHER_MIN__, __CRAR_COOP_FEATHER_MAX__);
    with (containerInst)
    {
        scr_container_add_new_item(o_inv_crar_feathers, featherCount, -4, lootListRef);
    }
}
