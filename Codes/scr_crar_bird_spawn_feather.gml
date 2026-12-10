function scr_crar_bird_spawn_feather()
{
    var birdInst = argument0;
    if (!instance_exists(birdInst))
    {
        return 0;
    }
    if (variable_instance_exists(birdInst, "crar_feather_checked"))
    {
        return 0;
    }
    birdInst.crar_feather_checked = true;

    if (instance_exists(o_roomEntityLoader) || instance_exists(o_caravanLoader))
    {
        return 0;
    }

    var locTag = scr_locationGenerateTag();
    var rmTag = scr_locationRoomGenerateTag();
    if (scr_locationRoomPresetHasSaveData(locTag, rmTag, "default") && !scr_locationRoomPresetFlagGet(locTag, rmTag, "default", 1, false))
    {
        return 0;
    }

    if (!scr_chance_value(__CRAR_BIRD_FEATHER_CHANCE__))
    {
        return 0;
    }

    var cx = scr_round_cell(birdInst.x);
    var cy = scr_round_cell(birdInst.y);
    if (cx < 26 || cy < 26 || cx >= room_width - 26 || cy >= room_height - 26)
    {
        return 0;
    }

    var midX = cx + 13;
    var midY = cy + 13;
    if (scr_is_ground(midX, midY) == -1)
    {
        return 0;
    }
    if (position_meeting(midX, midY, o_crar_feathersGrow) || position_meeting(midX, midY, o_loot_crar_feathers))
    {
        return 0;
    }

    var fQty = max(1, irandom_range(__CRAR_BIRD_FEATHER_MIN__, __CRAR_BIRD_FEATHER_MAX__));
    var dropInst = instance_create_depth(midX, midY, 0, o_crar_feathersGrow);
    if (instance_exists(dropInst))
    {
        dropInst.stack = fQty;
        dropInst.bstack = fQty;
        dropInst.targ_x = midX;
        dropInst.targ_y = midY;
        scr_locationRoomEntityGenerateType(dropInst, "dynamic");
        scr_locationRoomEntityGenerateTag(dropInst, "drop");
        scr_locationRoomEntityGeneratePresetTag(dropInst, "default");
        with (o_loot_collector)
        {
            array_push(loot_array, dropInst);
        }
        return 1;
    }

    return 0;
}
