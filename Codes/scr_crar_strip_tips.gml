function scr_crar_strip_tips()
{
    var ammoInst = argument0;
    if (!instance_exists(ammoInst) || ammoInst.slotDestroyed || !instance_exists(o_inventory))
    {
        return 0;
    }
    if (!scr_crar_is_available_owner(ammoInst.owner))
    {
        return 0;
    }

    var ammoName = object_get_name(ammoInst.object_index);
    var metaArr = scr_crar_ammo_meta_get(ammoName);
    var isFragile = metaArr[0];
    var tipInvObj = metaArr[2];
    var isStrippable = metaArr[4];
    var isBolt = metaArr[5];
    if (!isStrippable || tipInvObj == -4 || !object_exists(tipInvObj))
    {
        return 0;
    }

    var qty = max(1, ammoInst.stack);
    var srcOwner = ammoInst.owner;
    var srcKey = string_delete(ammoName, 1, 6);
    var srcDisplay = scr_consum_get_name(srcKey);
    var formattedSrc = scr_colorTextStringColorTagApply(string(qty) + "x " + srcDisplay, "~lg~");

    with (ammoInst)
    {
        scr_item_destroy();
    }

    var shaftOutObj = -4;
    if (isFragile)
    {
        shaftOutObj = isBolt ? o_inv_crar_charredtip_bolts : o_inv_crar_charredtip_arrows;
    }
    else
    {
        shaftOutObj = isBolt ? o_inv_crar_gluetipped_bolts : o_inv_crar_gluetipped_arrows;
    }
    scr_crar_add_item_stacked(shaftOutObj, qty, true, srcOwner);
    scr_crar_add_item_stacked(tipInvObj, qty, false);

    scr_actionsLog("crar_log_strip_tips", [scr_actionsLogGetName(o_player), formattedSrc]);
    var sndPick = asset_get_index("snd_caltrop_pick");
    if (sndPick >= 0)
    {
        audio_play_sound(sndPick, 4, false);
    }
    else
    {
        audio_play_sound(1155, 4, false);
    }

    return qty;
}
