function scr_crar_make_charred()
{
    var isBolts = argument0;
    var outputObj = isBolts ? o_inv_crar_charredtip_bolts : o_inv_crar_charredtip_arrows;
    var outKey = isBolts ? "crar_charredtip_bolts" : "crar_charredtip_arrows";

    var minYield = isBolts ? global.crar_charred_bolts_min : global.crar_charred_arrows_min;
    var maxYield = isBolts ? global.crar_charred_bolts_max : global.crar_charred_arrows_max;
    maxYield = max(minYield, maxYield);

    var stickQty = scr_crar_count_player_item(o_inv_stick_oak);
    var featherQty = scr_crar_count_player_item(o_inv_crar_feathers);
    var batches = min(stickQty, featherQty);
    if (batches <= 0)
    {
        return 0;
    }

    var totalCrafted = 0;
    for (var idx = 0; idx < batches; idx++)
    {
        totalCrafted += irandom_range(minYield, maxYield);
    }

    scr_crar_consume_player_item(o_inv_stick_oak, batches);
    scr_crar_consume_player_item(o_inv_crar_feathers, batches);

    if (totalCrafted > 0)
    {
        scr_crar_add_item_stacked(outputObj, totalCrafted);
        var outDisplay = scr_consum_get_name(outKey);
        var formattedOut = scr_colorTextStringColorTagApply(string(totalCrafted) + "x " + outDisplay, "~lg~");
        scr_actionsLog("crar_log_craft_ammo", [scr_actionsLogGetName(o_player), formattedOut]);
        var sndId = asset_get_index("snd_arrow_pick");
        if (sndId >= 0)
        {
            audio_play_sound(sndId, 4, false);
        }
        else
        {
            audio_play_sound(1312, 4, false);
        }
    }

    return totalCrafted;
}
