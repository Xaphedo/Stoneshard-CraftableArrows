function scr_crar_loot_table_bonus()
{
    var tableKey = argument0;
    var locTier = argument1;
    if (locTier == undefined || locTier <= 0)
    {
        if (global.floor_counter == 0)
        {
            locTier = scr_globaltile_generation_get("spawnTier", global.playerGridX, global.playerGridY, 1);
        }
        else
        {
            locTier = scr_globaltile_dungeon_get("dungeon_tier", global.playerGridX, global.playerGridY, 1);
        }
    }
    locTier = max(1, locTier);
    var dropToGround = argument2;
    var containerInst = id;

    if (!is_string(tableKey) || tableKey == "")
    {
        return 0;
    }

    var chancePct = 0;
    var minQty = 2;
    var maxQty = 8;
    var charredChance = 0;

    if (string_pos("bastionChest", tableKey) == 1 || string_pos("genericChest", tableKey) == 1 || string_pos("ruinedManor", tableKey) == 1)
    {
        chancePct = 8;
        minQty = 3 + (locTier * 2);
        maxQty = 8 + (locTier * 5);
        charredChance = 6;
    }
    else if (string_pos("bastionNightstand", tableKey) == 1 || string_pos("bastionShelf", tableKey) == 1 || string_pos("villageGeneric", tableKey) == 1)
    {
        chancePct = 5;
        minQty = 1 + locTier;
        maxQty = 4 + (locTier * 3);
    }
    else if (string_pos("cryptTomb", tableKey) == 1 || string_pos("catacombs", tableKey) == 1 || string_pos("grave", tableKey) == 1 || string_pos("deadBody", tableKey) == 1)
    {
        chancePct = 7;
        minQty = 2 + locTier;
        maxQty = 6 + (locTier * 3);
    }
    else if (string_pos("weapon", tableKey) > 0 || string_pos("armor", tableKey) > 0)
    {
        chancePct = 10;
        minQty = 4 + locTier;
        maxQty = 10 + (locTier * 4);
        charredChance = 15;
    }

    if (chancePct > 0 && scr_chance_value(chancePct))
    {
        var headInv = o_inv_crar_arrowheads_leafshaped;
        var headLoot = o_loot_crar_arrowheads_leafshaped;
        var rollType = irandom(99);
        if (locTier >= 4)
        {
            if (rollType < 20)
            {
                headInv = o_inv_crar_arrowheads_leafshaped;
                headLoot = o_loot_crar_arrowheads_leafshaped;
            }
            else if (rollType < 60)
            {
                headInv = o_inv_crar_arrowheads_broadhead;
                headLoot = o_loot_crar_arrowheads_broadhead;
            }
            else
            {
                headInv = o_inv_crar_arrowheads_bodkin;
                headLoot = o_loot_crar_arrowheads_bodkin;
            }
        }
        else if (locTier >= 2)
        {
            if (rollType < 45)
            {
                headInv = o_inv_crar_arrowheads_leafshaped;
                headLoot = o_loot_crar_arrowheads_leafshaped;
            }
            else if (rollType < 72)
            {
                headInv = o_inv_crar_arrowheads_broadhead;
                headLoot = o_loot_crar_arrowheads_broadhead;
            }
            else
            {
                headInv = o_inv_crar_arrowheads_bodkin;
                headLoot = o_loot_crar_arrowheads_bodkin;
            }
        }
        else if (rollType >= 70)
        {
            headInv = choose(o_inv_crar_arrowheads_broadhead, o_inv_crar_arrowheads_bodkin);
            headLoot = (headInv == o_inv_crar_arrowheads_broadhead) ? o_loot_crar_arrowheads_broadhead : o_loot_crar_arrowheads_bodkin;
        }

        var qty = irandom_range(minQty, maxQty);
        if (dropToGround)
        {
            var gDrop = scr_loot_drop(containerInst.x, containerInst.y, headLoot);
            if (instance_exists(gDrop))
            {
                gDrop.stack = qty;
                gDrop.bstack = qty;
                gDrop.i_index = (qty <= 5) ? max(0, qty - 1) : 5;
            }
        }
        else
        {
            scr_inventory_add_item(headInv, containerInst, qty);
        }
    }

    if (charredChance > 0 && scr_chance_value(charredChance))
    {
        var isBoltDrop = choose(false, true);
        var charInv = isBoltDrop ? o_inv_crar_charredtip_bolts : o_inv_crar_charredtip_arrows;
        var charLoot = isBoltDrop ? o_loot_crar_charredtip_bolts : o_loot_crar_charredtip_arrows;
        var charQty = irandom_range(3, 8);
        if (dropToGround)
        {
            var cDrop = scr_loot_drop(containerInst.x, containerInst.y, charLoot);
            if (instance_exists(cDrop))
            {
                cDrop.stack = charQty;
                cDrop.bstack = charQty;
                cDrop.i_index = (charQty <= 5) ? max(0, charQty - 1) : 5;
            }
        }
        else
        {
            scr_inventory_add_item(charInv, containerInst, charQty);
        }
    }
}
