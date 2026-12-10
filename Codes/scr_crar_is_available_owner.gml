function scr_crar_is_available_owner()
{
    var ownerInst = argument0;
    if (!instance_exists(ownerInst))
    {
        return false;
    }
    var ownerObj = ownerInst.object_index;
    if (ownerObj == o_trade_inventory || ownerObj == o_craftingMenu)
    {
        return false;
    }
    if (ownerObj == o_stash_inventory_right && scr_caravanPositionGetDistance() != 0)
    {
        return false;
    }
    return true;
}
