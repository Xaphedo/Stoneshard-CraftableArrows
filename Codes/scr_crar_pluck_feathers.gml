function scr_crar_pluck_feathers()
{
    var birdCells = floor(argument0);
    if (birdCells <= 0)
    {
        return 0;
    }

    var qty = irandom_range(birdCells, birdCells * 2);
    scr_crar_add_item_stacked(o_inv_crar_feathers, qty);
    return qty;
}
