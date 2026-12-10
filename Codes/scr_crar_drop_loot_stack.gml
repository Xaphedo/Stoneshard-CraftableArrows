function scr_crar_drop_loot_stack()
{
    var px = argument0;
    var py = argument1;
    var lootObj = argument2;
    var qty = max(1, round(argument3));

    if (!object_exists(lootObj))
    {
        return noone;
    }

    var inst = scr_loot_drop(px, py, lootObj);
    if (!instance_exists(inst))
    {
        return noone;
    }

    var isStackable = false;
    with (inst)
    {
        event_user(1);
        if (can_stack)
        {
            isStackable = true;
            stack = qty;
            bstack = qty;
            i_index = (qty <= 5) ? max(0, qty - 1) : 5;
            image_index = i_index;
            if (size_can_change)
            {
                sprite_index = scr_item_stack_get_sprite(stack);
                scr_loot_mask_update();
                scr_set_hl();
            }
        }
    }

    if (!isStackable && qty > 1)
    {
        repeat (qty - 1)
        {
            var extraInst = scr_loot_drop(px, py, lootObj);
            if (instance_exists(extraInst))
            {
                with (extraInst)
                {
                    event_user(1);
                }
            }
        }
    }

    return inst;
}
