function scr_crar_enemy_loot_drop()
{
    var enemyObj = argument0;
    var dropX = argument1;
    var dropY = argument2;

    if (enemyObj == o_bandit_poacher || enemyObj == o_bandit_outlaw || enemyObj == o_bandit_ambusher || enemyObj == o_bandit_chapel02)
    {
        if (scr_chance_value(10))
        {
            var lowDrop = scr_loot(o_loot_crar_arrowheads_leafshaped, dropX, dropY, 100);
            if (instance_exists(lowDrop))
            {
                var lowQty = irandom_range(1, 5);
                lowDrop.stack = lowQty;
                lowDrop.bstack = lowQty;
                lowDrop.i_index = max(0, lowQty - 1);
            }
        }
        if (scr_chance_value(10))
        {
            var isBolt = (enemyObj == o_bandit_ambusher || enemyObj == o_bandit_chapel02);
            var charObj = isBolt ? o_loot_crar_charredtip_bolts : o_loot_crar_charredtip_arrows;
            var charDrop = scr_loot(charObj, dropX, dropY, 100);
            if (instance_exists(charDrop))
            {
                var charQty = irandom_range(3, 7);
                charDrop.stack = charQty;
                charDrop.bstack = charQty;
                charDrop.i_index = (charQty <= 5) ? max(0, charQty - 1) : 5;
            }
        }
        return 0;
    }

    var isAdvArcher = (enemyObj == o_bandit_marksman);
    var isAdvCrossbow = (enemyObj == o_bandit_arbalester || enemyObj == o_skeleton_crossbowman);
    var isHuntmaster = (enemyObj == o_bandit_huntmaster);

    if (isAdvArcher || isAdvCrossbow || isHuntmaster)
    {
        if (scr_chance_value(12))
        {
            var headObj = choose(o_loot_crar_arrowheads_leafshaped, o_loot_crar_arrowheads_broadhead, o_loot_crar_arrowheads_bodkin);
            var advDrop = scr_loot(headObj, dropX, dropY, 100);
            if (instance_exists(advDrop))
            {
                var advQty = irandom_range(3, 9);
                advDrop.stack = advQty;
                advDrop.bstack = advQty;
                advDrop.i_index = (advQty <= 5) ? max(0, advQty - 1) : 5;
            }
        }

        // Very rare (2%) schematic drops, matching vanilla o_bandit_scout's 2% recipe drop rate
        if ((isAdvArcher || isHuntmaster) && scr_chance_value(2) && !scr_consum_check_drop_once("recipe_crar_gluetipped_arrows"))
        {
            scr_loot(o_loot_recipe_crar_gluetipped_arrows, dropX, dropY, 100);
        }
        if ((isAdvCrossbow || isHuntmaster) && scr_chance_value(2) && !scr_consum_check_drop_once("recipe_crar_gluetipped_bolts"))
        {
            scr_loot(o_loot_recipe_crar_gluetipped_bolts, dropX, dropY, 100);
        }
        if (scr_chance_value(2) && !scr_consum_check_drop_once("recipe_crar_hideglue"))
        {
            scr_loot(o_loot_recipe_crar_hideglue, dropX, dropY, 100);
        }
    }
}
