function scr_crar_adjust_trade_price()
{
    var itemInst = argument0;
    var calcPrice = argument1;
    var stackMod = argument2;
    if (!instance_exists(itemInst))
    {
        return calcPrice;
    }

    var objIdx = itemInst.object_index;
    var qty = max(1, stackMod);
    var isBuyingFromMerchant = (instance_exists(itemInst.owner) && itemInst.owner.object_index == o_trade_inventory);

    if (isBuyingFromMerchant)
    {
        if (objIdx == o_inv_crar_gluetipped_arrows || objIdx == o_inv_crar_gluetipped_bolts)
        {
            return 3 * qty;
        }
        return calcPrice;
    }

    if (scr_crar_is_unsellable(objIdx))
    {
        return 0;
    }

    if (itemInst.image_alpha == 1)
    {
        if (objIdx == o_inv_crar_gluetipped_arrows || objIdx == o_inv_crar_gluetipped_bolts)
        {
            return 1 * qty;
        }
        if (itemInst.can_stack && itemInst.stack >= 1 && calcPrice < itemInst.stack)
        {
            return itemInst.stack;
        }
    }

    return calcPrice;
}
