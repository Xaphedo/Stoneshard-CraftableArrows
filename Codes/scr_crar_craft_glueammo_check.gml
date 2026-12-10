function scr_crar_craft_glueammo_check()
{
    var recipeBtn = argument0;
    var menuInst = o_craftingMenu.id;
    var compList = recipeBtn.check_components_list;
    var isWorkbench = o_craftingMenu.workbench;

    var kitInst = -4;
    var bushInst = -4;
    var featherSum = 0;
    var glueSum = 0;

    var slotCount = instance_number(o_inv_slot);
    for (var idx = 0; idx < slotCount; idx++)
    {
        var sInst = instance_find(o_inv_slot, idx);
        if (!instance_exists(sInst) || sInst.slotDestroyed || sInst.owner != menuInst)
        {
            continue;
        }
        if (sInst.object_index == o_inv_craftkit && !instance_exists(kitInst))
        {
            kitInst = sInst;
        }
        else if (sInst.object_index == o_inv_campfire_kit && !instance_exists(bushInst))
        {
            bushInst = sInst;
        }
        else if (sInst.object_index == o_inv_crar_feathers)
        {
            featherSum += max(0, sInst.stack);
        }
        else if (sInst.object_index == o_inv_crar_hideglue)
        {
            glueSum += max(0, sInst.stack);
        }
    }

    var hasTool = isWorkbench || instance_exists(kitInst);
    var hasBush = instance_exists(bushInst);
    var hasFeathers = (featherSum >= 10);
    var hasGlue = (glueSum >= 10);

    var compLen = ds_list_size(compList);
    if (compLen >= 16)
    {
        ds_list_set(compList, 3, hasTool);
        ds_list_set(compList, 7, hasBush);
        ds_list_set(compList, 11, hasFeathers);
        ds_list_set(compList, 15, hasGlue);

        var fLbl = ds_list_find_value(compList, 9);
        if (is_string(fLbl) && string_pos("x10", fLbl) == 0)
        {
            ds_list_set(compList, 9, fLbl + " x10");
        }
        var gLbl = ds_list_find_value(compList, 13);
        if (is_string(gLbl) && string_pos("x10", gLbl) == 0)
        {
            ds_list_set(compList, 13, gLbl + " x10");
        }
    }

    return hasTool && hasBush && hasFeathers && hasGlue;
}
