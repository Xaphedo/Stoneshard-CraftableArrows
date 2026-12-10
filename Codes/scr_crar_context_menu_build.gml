function scr_crar_context_menu_build()
{
    var optArg = argument0;
    var menuInst = argument1;
    var targetInst = menuInst.interact_id;
    if (!instance_exists(targetInst))
    {
        return false;
    }

    if (optArg == "CrAr_Make_Charred_Arrows" || optArg == "CrAr_Make_Charred_Bolts")
    {
        var hasSticks = scr_crar_count_player_item(o_inv_stick_oak) > 0;
        var hideNoSticks = variable_global_exists("crar_hide_charred_no_sticks") ? global.crar_hide_charred_no_sticks : true;
        if (hideNoSticks && !hasSticks)
        {
            return true;
        }

        var labelKey = (optArg == "CrAr_Make_Charred_Arrows") ? "crar_ctx_make_charred_arrows" : "crar_ctx_make_charred_bolts";
        var labelTxt = ds_map_find_value_ext(global.color_hovers_text, labelKey, optArg);
        ds_list_add(menuInst.context_name, optArg, labelTxt);

        var hasBlade = scr_crar_has_blade();
        var hasFeathers = scr_crar_count_player_item(o_inv_crar_feathers) > 0;
        var isLit = targetInst.is_fire;

        if (!isLit)
        {
            var errFire = ds_map_find_value_ext(global.color_hovers_text, "crar_err_need_fire", "Needs a lit fire");
            ds_list_add(menuInst.context_desc, 0, errFire);
        }
        else if (!hasBlade || !hasSticks || !hasFeathers)
        {
            var errMsg = "";
            if (!hasBlade)
            {
                errMsg = ds_map_find_value_ext(global.color_hovers_text, "crar_err_need_blade", "Requires a bladed weapon");
            }
            if (!hasSticks)
            {
                var stTxt = ds_map_find_value_ext(global.color_hovers_text, "crar_err_need_sticks", "Requires oak sticks");
                errMsg = (errMsg == "") ? stTxt : (errMsg + "\n" + stTxt);
            }
            if (!hasFeathers)
            {
                var fTxt = ds_map_find_value_ext(global.color_hovers_text, "crar_err_need_feathers", "Requires a pile of feathers");
                errMsg = (errMsg == "") ? fTxt : (errMsg + "\n" + fTxt);
            }
            ds_list_add(menuInst.context_desc, 0, errMsg);
        }
        else
        {
            ds_list_add(menuInst.context_desc, 1, 0);
        }
        return true;
    }

    if (optArg == "CrAr_Glue_Arrows" || optArg == "CrAr_Glue_Bolts" || optArg == "CrAr_Glue_Fragile_Arrows" || optArg == "CrAr_Glue_Fragile_Bolts")
    {
        if (!instance_exists(o_inventory) || !scr_crar_is_available_owner(targetInst.owner))
        {
            return true;
        }
        if (!object_is_ancestor(targetInst.object_index, o_inv_crar_arrowheads_parent))
        {
            return true;
        }

        var hasGlue = scr_crar_count_player_item(o_inv_crar_hideglue) > 0;
        var hasGlueArr = scr_crar_count_player_item(o_inv_crar_gluetipped_arrows) > 0;
        var hasGlueBlt = scr_crar_count_player_item(o_inv_crar_gluetipped_bolts) > 0;
        var hasCharArr = scr_crar_count_player_item(o_inv_crar_charredtip_arrows) > 0;
        var hasCharBlt = scr_crar_count_player_item(o_inv_crar_charredtip_bolts) > 0;
        var anyArr = hasGlueArr || hasCharArr;
        var anyBlt = hasGlueBlt || hasCharBlt;

        var showOpt = false;
        var canDo = false;
        var lblKey = "";
        var shaftMissing = false;
        var needsGlue = true;

        if (optArg == "CrAr_Glue_Arrows")
        {
            lblKey = "crar_ctx_glue_arrows";
            showOpt = hasGlueArr || !anyArr;
            needsGlue = false;
            canDo = hasGlueArr;
            shaftMissing = !hasGlueArr;
        }
        else if (optArg == "CrAr_Glue_Bolts")
        {
            lblKey = "crar_ctx_glue_bolts";
            showOpt = hasGlueBlt || !anyBlt;
            needsGlue = false;
            canDo = hasGlueBlt;
            shaftMissing = !hasGlueBlt;
        }
        else if (optArg == "CrAr_Glue_Fragile_Arrows")
        {
            lblKey = "crar_ctx_glue_fragile_arrows";
            var supportsFragArr = (targetInst.crar_makes_fragile_arrows != -4);
            showOpt = hasCharArr && supportsFragArr;
            needsGlue = true;
            canDo = hasGlue && hasCharArr && supportsFragArr;
            shaftMissing = !hasCharArr;
        }
        else if (optArg == "CrAr_Glue_Fragile_Bolts")
        {
            lblKey = "crar_ctx_glue_fragile_bolts";
            var supportsFragBlt = (targetInst.crar_makes_fragile_bolts != -4);
            showOpt = hasCharBlt && supportsFragBlt;
            needsGlue = true;
            canDo = hasGlue && hasCharBlt && supportsFragBlt;
            shaftMissing = !hasCharBlt;
        }

        if (showOpt)
        {
            var gLbl = ds_map_find_value_ext(global.color_hovers_text, lblKey, optArg);
            ds_list_add(menuInst.context_name, optArg, gLbl);
            if (canDo)
            {
                ds_list_add(menuInst.context_desc, 1, 0);
            }
            else
            {
                var gErr = "";
                if (needsGlue && !hasGlue)
                {
                    gErr = ds_map_find_value_ext(global.color_hovers_text, "crar_err_need_glue", "Requires hide glue");
                }
                if (shaftMissing)
                {
                    var sTxt = ds_map_find_value_ext(global.color_hovers_text, "crar_err_need_shafts", "Requires glue-tipped or charred-tip shafts");
                    gErr = (gErr == "") ? sTxt : (gErr + "\n" + sTxt);
                }
                ds_list_add(menuInst.context_desc, 0, gErr);
            }
        }
        return true;
    }

    if (optArg == "CrAr_Strip_Tips")
    {
        if (!instance_exists(o_inventory) || !scr_crar_is_available_owner(targetInst.owner))
        {
            return true;
        }
        var metaArr = scr_crar_ammo_meta_get(object_get_name(targetInst.object_index));
        if (!metaArr[4])
        {
            return true;
        }

        var stripLbl = ds_map_find_value_ext(global.color_hovers_text, "crar_ctx_strip_tips", "Remove Arrowheads");
        ds_list_add(menuInst.context_name, optArg, stripLbl);
        if (scr_crar_has_blade())
        {
            ds_list_add(menuInst.context_desc, 1, 0);
        }
        else
        {
            var errBlade = ds_map_find_value_ext(global.color_hovers_text, "crar_err_need_blade", "Requires a bladed weapon");
            ds_list_add(menuInst.context_desc, 0, errBlade);
        }
        return true;
    }

    return false;
}
