function scr_crar_on_trader_restocked()
{
    var infoKey = argument0;
    var infoVal = argument1;

    if (infoKey != "is_restock" || infoVal != false)
    {
        return 0;
    }

    if (!instance_exists(o_trade_inventory))
    {
        return 0;
    }

    var tradeInv = instance_find(o_trade_inventory, 0);
    if (!instance_exists(tradeInv))
    {
        return 0;
    }
    if (tradeInv.owner != id)
    {
        return 0;
    }

    var npcObj = object_index;
    var stockScale = Stock_Size;
    var equipTierMax = variable_instance_exists(id, "Equipment_Tier_Max") ? Equipment_Tier_Max : 1;
    random_set_seed(scr_globaltile_seed_get("Trade_Seed") + real(npcObj) + xstart + ystart);
    scr_crar_trader_stock(npcObj, stockScale, tradeInv, equipTierMax);
    randomize();

    with (tradeInv)
    {
        __dsDebuggerListClear(loot_list);
        event_user(1);
        event_user(5);
    }
}
