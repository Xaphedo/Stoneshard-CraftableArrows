function scr_crar_on_arrow_break()
{
    var hitTarget = argument0;
    var lootObj = argument1;
    var slingFlag = argument2;
    var hitX = (argument_count > 3) ? argument3 : x;
    var hitY = (argument_count > 4) ? argument4 : y;
    if (slingFlag || !object_exists(lootObj))
    {
        return false;
    }

    var isBounce = scr_crar_is_bouncing_ammo(lootObj);
    if (!isBounce && (!instance_exists(hitTarget) || !object_is_ancestor(hitTarget.object_index, o_enemy)))
    {
        return false;
    }

    var metaArr = scr_crar_ammo_meta_get(object_get_name(lootObj));
    var isFragile = metaArr[0];
    var tipLootObj = metaArr[1];
    var tipDropOverride = metaArr[7];
    if (tipLootObj == -4 || !object_exists(tipLootObj))
    {
        return false;
    }

    var dropChance = 0;
    if (tipDropOverride >= 0)
    {
        dropChance = tipDropOverride;
    }
    else
    {
        dropChance = isFragile
            ? (variable_global_exists("crar_fragile_tip_drop_chance") ? global.crar_fragile_tip_drop_chance : 87.5)
            : (variable_global_exists("crar_regular_tip_drop_chance") ? global.crar_regular_tip_drop_chance : 50.0);
    }

    if (dropChance >= 100 || (dropChance > 0 && scr_chance_value(dropChance)))
    {
        if (isBounce)
        {
            var dropX = hitX;
            var dropY = hitY;
            if (instance_exists(hitTarget))
            {
                dropX = hitTarget.x;
                dropY = hitTarget.y;
            }
            with (scr_loot_drop(dropX, dropY, tipLootObj))
            {
                stack = 1;
            }
        }
        else
        {
            scr_enemy_inventory_add(hitTarget, tipLootObj);
        }
    }

    return false;
}
