function scr_crar_context_menu_exec()
{
    var actionFunc = argument0;
    var targetInst = argument1;
    if (!instance_exists(targetInst))
    {
        return false;
    }

    if (actionFunc == "CrAr_Make_Charred_Arrows" || actionFunc == "CrAr_Make_Charred_Bolts")
    {
        var makeBolts = (actionFunc == "CrAr_Make_Charred_Bolts");
        with (targetInst)
        {
            if (scr_can_interract_posgrid(id, in_grid))
            {
                scr_crar_make_charred(makeBolts);
            }
            else
            {
                crar_pending_campfire_mode = makeBolts ? 2 : 1;
                interract_event = 90;
                if (!in_grid)
                {
                    scr_delay_move();
                }
                else
                {
                    scr_delay_move_grid();
                }
            }
        }
        return true;
    }

    if (actionFunc == "CrAr_Glue_Arrows")
    {
        scr_crar_glue_arrowheads(targetInst, o_inv_crar_gluetipped_arrows, targetInst.crar_makes_glue_arrows);
        return true;
    }
    if (actionFunc == "CrAr_Glue_Bolts")
    {
        scr_crar_glue_arrowheads(targetInst, o_inv_crar_gluetipped_bolts, targetInst.crar_makes_glue_bolts);
        return true;
    }
    if (actionFunc == "CrAr_Glue_Fragile_Arrows")
    {
        scr_crar_glue_arrowheads(targetInst, o_inv_crar_charredtip_arrows, targetInst.crar_makes_fragile_arrows);
        return true;
    }
    if (actionFunc == "CrAr_Glue_Fragile_Bolts")
    {
        scr_crar_glue_arrowheads(targetInst, o_inv_crar_charredtip_bolts, targetInst.crar_makes_fragile_bolts);
        return true;
    }

    if (actionFunc == "CrAr_Strip_Tips")
    {
        scr_crar_strip_tips(targetInst);
        return true;
    }

    return false;
}
