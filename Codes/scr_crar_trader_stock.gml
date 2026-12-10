function scr_crar_trader_stock()
{
    var npcObj = argument0;
    var stockScale = argument1;
    var tradeInvId = argument2;

    if (!instance_exists(tradeInvId))
    {
        return 0;
    }

    // 1. Any trader that sells arrows/bolts can sell our schematics (until learned)
    var isArrowSeller = false;
    var guaranteedSchematics = false;
    switch (npcObj)
    {
        case o_npc_carpenter_osbrook:
        case o_npc_carpenter_mannshire:
        case o_npc_vogt_carpenter01gq:
        case o_npc_quartermaster_brynn:
        case o_npc_leif_caravan:
            isArrowSeller = true;
            guaranteedSchematics = true;
            break;

        case o_npc_brigandleader:
        case o_npc_captain_denbrie:
        case o_npc_sergeant_kh:
        case o_npc_sergeant_so:
        case o_npc_sergeant_cb:
        case o_npc_rt_intendant:
        case o_npc_alda_caravan:
        case o_npc_darrel_caravan:
        case o_npc_hunter:
        case o_npc_hunter01_dw:
        case o_npc_hunter02_dw:
        case o_npc_ralph_brother03:
        case o_npc_worker03_swbridge:
        case o_npc_innkeeper_dw:
        case o_npc_ragpicker:
            isArrowSeller = true;
            break;
    }

    if (isArrowSeller)
    {
        var openedList = scr_atr("recipesConsumsOpened");
        var schemChance = guaranteedSchematics ? 100 : 35;
        if (ds_list_find_index(openedList, "crar_hideglue") < 0 && scr_chance_value(schemChance))
        {
            scr_crar_add_trade_stack(tradeInvId, o_inv_recipe_crar_hideglue, 1, 1, 1);
        }
        if (ds_list_find_index(openedList, "crar_gluetipped_arrows") < 0 && scr_chance_value(schemChance))
        {
            scr_crar_add_trade_stack(tradeInvId, o_inv_recipe_crar_gluetipped_arrows, 1, 1, 1);
        }
        if (ds_list_find_index(openedList, "crar_gluetipped_bolts") < 0 && scr_chance_value(schemChance))
        {
            scr_crar_add_trade_stack(tradeInvId, o_inv_recipe_crar_gluetipped_bolts, 1, 1, 1);
        }
    }

    // 2. Trader-specific partial stacks matching original CraftableArrows economy intent
    var handledNpc = true;
    switch (npcObj)
    {
        case o_npc_smith_osbrook:
        case o_npc_smith_mannshire:
        case o_npc_smith_so:
        case o_npc_vogt_smith01gq:
            var smithBias = irandom(3);
            if (smithBias == 0)
            {
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_leafshaped, 40, 65, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_broadhead, 5, 10, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_bodkin, 5, 10, stockScale);
            }
            else if (smithBias == 1)
            {
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_broadhead, 20, 45, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_bodkin, 5, 10, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_leafshaped, 10, 20, stockScale);
            }
            else if (smithBias == 2)
            {
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_bodkin, 20, 45, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_broadhead, 5, 10, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_leafshaped, 10, 20, stockScale);
            }
            else
            {
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_leafshaped, 10, 20, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_broadhead, 5, 10, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_bodkin, 5, 10, stockScale);
            }
            break;

        case o_npc_carpenter_osbrook:
        case o_npc_carpenter_mannshire:
        case o_npc_vogt_carpenter01gq:
        case o_npc_artisan_carpenter01gq:
        case o_npc_artisan_carpenter02gq:
        case o_npc_artisan_carpenter03gq:
        case o_npc_artisan_carpenter04gq:
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_charredtip_arrows, 15, 30, stockScale);
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_charredtip_bolts, 15, 30, stockScale);
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_hideglue, 10, 30, stockScale);
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_leafshaped, 2, 10, stockScale);
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_broadhead, 1, 5, stockScale);
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_bodkin, 1, 5, stockScale);
            break;

        case o_npc_apprentice_carpenter01gq:
        case o_npc_apprentice_carpenter02gq:
            var appPick = irandom(2);
            if (appPick == 0)
            {
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_charredtip_arrows, 15, 25, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_charredtip_bolts, 15, 25, stockScale);
            }
            else if (appPick == 1)
            {
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_hideglue, 10, 30, stockScale);
            }
            else
            {
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_leafshaped, 2, 10, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_broadhead, 1, 5, stockScale);
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_bodkin, 1, 5, stockScale);
            }
            break;

        case o_npc_vogt_tailor01gq:
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_hideglue, 300, 900, stockScale);
            break;

        case o_npc_tailor_osbrook:
        case o_npc_tailor_mannshire:
        case o_npc_artisan_tailor01gq:
        case o_npc_artisan_tailor02gq:
        case o_npc_artisan_tailor03gq:
        case o_npc_artisan_tailor04gq:
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_hideglue, 40, 160, stockScale);
            break;

        case o_npc_smith_son_mannshire:
        case o_npc_apprentice_tailor01gq:
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_hideglue, 5, 25, stockScale);
            break;

        case o_npc_trapperA:
        case o_npc_hunter:
        case o_npc_hunter01_dw:
        case o_npc_hunter02_dw:
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_charredtip_arrows, 3, 12, stockScale);
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_charredtip_bolts, 3, 12, stockScale);
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_hideglue, 5, 15, stockScale);
            break;

        case o_npc_drugdealer:
            if (scr_chance_value(50))
            {
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_hideglue, 5, 25, stockScale);
            }
            break;

        case o_npc_merchant_osbrook:
        case o_npc_merchant_mannshire:
        case o_npc_merchant_denbrie:
        case o_npc_merchant_fair:
        case o_npc_fence_brynn:
            if (scr_chance_value(30))
            {
                var rareHead = choose(o_inv_crar_arrowheads_broadhead, o_inv_crar_arrowheads_bodkin);
                scr_crar_add_trade_stack(tradeInvId, rareHead, 8, 15, stockScale);
            }
            break;

        case o_npc_quartermaster_brynn:
        case o_npc_brigandleader:
        case o_npc_captain_denbrie:
        case o_npc_leif_caravan:
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_leafshaped, 8, 18, stockScale);
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_broadhead, 4, 10, stockScale);
            scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_bodkin, 4, 10, stockScale);
            break;

        default:
            handledNpc = false;
            break;
    }

    if (!handledNpc)
    {
        if (string_pos("innkeeper", object_get_name(npcObj)) > 0)
        {
            var innHead = choose(o_inv_crar_arrowheads_leafshaped, o_inv_crar_arrowheads_broadhead, o_inv_crar_arrowheads_bodkin);
            var innMin = (innHead == o_inv_crar_arrowheads_leafshaped) ? 3 : 1;
            var innMax = (innHead == o_inv_crar_arrowheads_leafshaped) ? 8 : 4;
            scr_crar_add_trade_stack(tradeInvId, innHead, innMin, innMax, stockScale);
        }
        else if (object_is_ancestor(npcObj, o_npc_guard))
        {
            if (scr_chance_value(50))
            {
                var gHead = choose(o_inv_crar_arrowheads_leafshaped, o_inv_crar_arrowheads_broadhead, o_inv_crar_arrowheads_bodkin);
                scr_crar_add_trade_stack(tradeInvId, gHead, 2, 6, stockScale);
            }
        }
        else if (object_is_ancestor(npcObj, o_npc_peasant))
        {
            if (scr_chance_value(15))
            {
                scr_crar_add_trade_stack(tradeInvId, o_inv_crar_arrowheads_leafshaped, 2, 5, stockScale);
            }
        }
    }
}
