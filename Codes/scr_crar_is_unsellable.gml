function scr_crar_is_unsellable()
{
    var objIdx = argument0;
    switch (objIdx)
    {
        case o_inv_crar_charredtip_arrows:
        case o_inv_crar_charredtip_bolts:
        case o_inv_crar_fragile_leafshaped_arrows:
        case o_inv_crar_fragile_broadhead_arrows:
        case o_inv_crar_fragile_bodkin_arrows:
        case o_inv_crar_fragile_hammer_arrows:
        case o_inv_crar_fragile_leafshaped_bolts:
        case o_inv_crar_fragile_broadhead_bolts:
        case o_inv_crar_fragile_bodkin_bolts:
        case o_inv_crar_fragile_hammer_bolts:
            return true;
    }
    return false;
}
