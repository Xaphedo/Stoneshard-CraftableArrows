function scr_crar_glue_arrowheads()
{
    var arrowheadInst = argument0;
    var shaftObj = argument1;
    var outputObj = argument2;

    if (!instance_exists(arrowheadInst) || arrowheadInst.slotDestroyed || !instance_exists(o_inventory))
    {
        return 0;
    }
    if (!scr_crar_is_available_owner(arrowheadInst.owner))
    {
        return 0;
    }

    var shaftQty = scr_crar_count_player_item(shaftObj);
    var requiresGlue = (shaftObj != o_inv_crar_gluetipped_arrows && shaftObj != o_inv_crar_gluetipped_bolts);
    var craftQty = min(arrowheadInst.stack, shaftQty);
    if (requiresGlue)
    {
        var glueQty = scr_crar_count_player_item(o_inv_crar_hideglue);
        craftQty = min(craftQty, glueQty);
    }
    if (craftQty <= 0)
    {
        return 0;
    }

    scr_crar_consume_player_item(shaftObj, craftQty);
    if (requiresGlue)
    {
        scr_crar_consume_player_item(o_inv_crar_hideglue, craftQty);
    }

    arrowheadInst.stack -= craftQty;
    if (arrowheadInst.stack <= 0)
    {
        with (arrowheadInst)
        {
            scr_item_destroy();
        }
    }
    else
    {
        with (arrowheadInst)
        {
            scr_item_stack_build();
        }
    }

    scr_crar_add_item_stacked(outputObj, craftQty);

    var outKey = string_delete(object_get_name(outputObj), 1, 6);
    var outDisplay = scr_consum_get_name(outKey);
    var formattedOut = scr_colorTextStringColorTagApply(string(craftQty) + "x " + outDisplay, "~lg~");
    scr_actionsLog("crar_log_craft_ammo", [scr_actionsLogGetName(o_player), formattedOut]);

    var sndDrop = asset_get_index("snd_arrow_drop");
    if (sndDrop >= 0)
    {
        audio_play_sound(sndDrop, 4, false);
    }
    else
    {
        audio_play_sound(1313, 4, false);
    }

    return craftQty;
}
