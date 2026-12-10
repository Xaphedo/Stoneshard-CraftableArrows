function scr_crar_ammo_meta_get()
{
    // Returns [isFragile, tipLootObj, tipInvObj, isGlueTipped, isStrippable, isBolt, breakDivisorOverride, tipDropOverride]
    // breakDivisorOverride: 0 = default (use fragile divisor if isFragile, else 1.0); >0 = fixed divisor
    // tipDropOverride: -1 = default (use regular/fragile slider); 0..100 = fixed % chance on break
    var keyName = argument0;
    if (!is_string(keyName))
    {
        return [false, -4, -4, false, false, false, 0, -1];
    }

    switch (keyName)
    {
        case "o_inv_arrows":
        case "o_loot_arrows":
            return [false, o_loot_crar_arrowheads_leafshaped, o_inv_crar_arrowheads_leafshaped, false, true, false, 0, -1];

        case "o_inv_broadhead_arrows":
        case "o_loot_broadhead_arrows":
            return [false, o_loot_crar_arrowheads_broadhead, o_inv_crar_arrowheads_broadhead, false, true, false, 0, -1];

        case "o_inv_bodkin_arrows":
        case "o_loot_bodkin_arrows":
            return [false, o_loot_crar_arrowheads_bodkin, o_inv_crar_arrowheads_bodkin, false, true, false, 0, -1];

        case "o_inv_leafshaped_bolts":
        case "o_loot_leafshaped_bolts":
            return [false, o_loot_crar_arrowheads_leafshaped, o_inv_crar_arrowheads_leafshaped, false, true, true, 0, -1];

        case "o_inv_broadhead_bolts":
        case "o_loot_broadhead_bolts":
            return [false, o_loot_crar_arrowheads_broadhead, o_inv_crar_arrowheads_broadhead, false, true, true, 0, -1];

        case "o_inv_bodkin_bolts":
        case "o_loot_bodkin_bolts":
            return [false, o_loot_crar_arrowheads_bodkin, o_inv_crar_arrowheads_bodkin, false, true, true, 0, -1];

        case "o_inv_crar_fragile_leafshaped_arrows":
        case "o_loot_crar_fragile_leafshaped_arrows":
            return [true, o_loot_crar_arrowheads_leafshaped, o_inv_crar_arrowheads_leafshaped, false, true, false, 0, -1];

        case "o_inv_crar_fragile_broadhead_arrows":
        case "o_loot_crar_fragile_broadhead_arrows":
            return [true, o_loot_crar_arrowheads_broadhead, o_inv_crar_arrowheads_broadhead, false, true, false, 0, -1];

        case "o_inv_crar_fragile_bodkin_arrows":
        case "o_loot_crar_fragile_bodkin_arrows":
            return [true, o_loot_crar_arrowheads_bodkin, o_inv_crar_arrowheads_bodkin, false, true, false, 0, -1];

        case "o_inv_crar_fragile_leafshaped_bolts":
        case "o_loot_crar_fragile_leafshaped_bolts":
            return [true, o_loot_crar_arrowheads_leafshaped, o_inv_crar_arrowheads_leafshaped, false, true, true, 0, -1];

        case "o_inv_crar_fragile_broadhead_bolts":
        case "o_loot_crar_fragile_broadhead_bolts":
            return [true, o_loot_crar_arrowheads_broadhead, o_inv_crar_arrowheads_broadhead, false, true, true, 0, -1];

        case "o_inv_crar_fragile_bodkin_bolts":
        case "o_loot_crar_fragile_bodkin_bolts":
            return [true, o_loot_crar_arrowheads_bodkin, o_inv_crar_arrowheads_bodkin, false, true, true, 0, -1];

        case "o_inv_crar_hammer_arrows":
        case "o_loot_crar_hammer_arrows":
            return [false, o_loot_crar_arrowheads_hammer, o_inv_crar_arrowheads_hammer, false, true, false, 0, 100];

        case "o_inv_crar_hammer_bolts":
        case "o_loot_crar_hammer_bolts":
            return [false, o_loot_crar_arrowheads_hammer, o_inv_crar_arrowheads_hammer, false, true, true, 0, 100];

        case "o_inv_crar_fragile_hammer_arrows":
        case "o_loot_crar_fragile_hammer_arrows":
            return [true, o_loot_crar_arrowheads_hammer, o_inv_crar_arrowheads_hammer, false, true, false, 0, 100];

        case "o_inv_crar_fragile_hammer_bolts":
        case "o_loot_crar_fragile_hammer_bolts":
            return [true, o_loot_crar_arrowheads_hammer, o_inv_crar_arrowheads_hammer, false, true, true, 0, 100];

        case "o_inv_crar_rondel_arrows":
        case "o_loot_crar_rondel_arrows":
            return [false, o_loot_crar_arrowheads_rondel, o_inv_crar_arrowheads_rondel, false, true, false, 0, -1];

        case "o_inv_crar_rondel_bolts":
        case "o_loot_crar_rondel_bolts":
            return [false, o_loot_crar_arrowheads_rondel, o_inv_crar_arrowheads_rondel, false, true, true, 0, -1];

        case "o_inv_crar_sawtooth_arrows":
        case "o_loot_crar_sawtooth_arrows":
            return [false, o_loot_crar_arrowheads_sawtooth, o_inv_crar_arrowheads_sawtooth, false, true, false, 2.0, 0];

        case "o_inv_crar_sawtooth_bolts":
        case "o_loot_crar_sawtooth_bolts":
            return [false, o_loot_crar_arrowheads_sawtooth, o_inv_crar_arrowheads_sawtooth, false, true, true, 2.0, 0];

        case "o_inv_crar_charredtip_arrows":
        case "o_loot_crar_charredtip_arrows":
            return [true, -4, -4, false, false, false, 0, -1];

        case "o_inv_crar_charredtip_bolts":
        case "o_loot_crar_charredtip_bolts":
            return [true, -4, -4, false, false, true, 0, -1];

        case "o_inv_crar_gluetipped_arrows":
        case "o_loot_crar_gluetipped_arrows":
            return [false, -4, -4, true, false, false, 0, -1];

        case "o_inv_crar_gluetipped_bolts":
        case "o_loot_crar_gluetipped_bolts":
            return [false, -4, -4, true, false, true, 0, -1];
    }

    return [false, -4, -4, false, false, false, 0, -1];
}
