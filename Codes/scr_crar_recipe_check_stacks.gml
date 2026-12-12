function scr_crar_recipe_check_stacks()
{
    var recipeBtn = argument0;
    var pushItems = (argument_count > 1) ? argument1 : false;
    var returnBool = (argument_count > 2) ? argument2 : true;

    if (!instance_exists(recipeBtn))
    {
        return scr_crafting_recipe_components_check(recipeBtn, pushItems);
    }

    var compList = recipeBtn.check_components_list;
    var listSize = ds_list_size(compList);
    if (listSize <= 0)
    {
        return scr_crafting_recipe_components_check(recipeBtn, pushItems);
    }

    var hasStarSpec = false;
    for (var s = 0; s < listSize; s += 4)
    {
        var specCheck = ds_list_find_value(compList, s);
        if (is_string(specCheck) && string_pos("*", specCheck) > 0)
        {
            hasStarSpec = true;
            break;
        }
    }
    if (!hasStarSpec)
    {
        return scr_crafting_recipe_components_check(recipeBtn, pushItems);
    }

    if (!variable_instance_exists(recipeBtn, "crar_base_labels") || array_length(recipeBtn.crar_base_labels) != (listSize div 4))
    {
        var baseLabels = [];
        for (var b = 0; b < listSize; b += 4)
        {
            array_push(baseLabels, ds_list_find_value(compList, b + 1));
        }
        recipeBtn.crar_base_labels = baseLabels;
    }

    var menuInst = o_craftingMenu.id;
    var trayItems = [];
    var slotTotal = instance_number(o_inv_slot);
    for (var i = 0; i < slotTotal; i++)
    {
        var sInst = instance_find(o_inv_slot, i);
        if (!instance_exists(sInst) || sInst.owner != menuInst)
        {
            continue;
        }
        if (variable_instance_exists(sInst, "slotDestroyed") && sInst.slotDestroyed)
        {
            continue;
        }
        array_push(trayItems, sInst);
    }

    var reqTotal = 0;
    var reqMet = 0;
    var isWorkbench = (variable_instance_exists(menuInst, "workbench") && menuInst.workbench);
    var craftkitMissing = true;
    for (var ck = 0; ck < array_length(trayItems); ck++)
    {
        if (trayItems[ck].object_index == o_inv_craftkit)
        {
            craftkitMissing = false;
            break;
        }
    }

    for (var j = 0; j < listSize; j += 4)
    {
        var rawSpec = ds_list_find_value(compList, j);
        var isReq = ds_list_find_value(compList, j + 2);
        var baseLabel = recipeBtn.crar_base_labels[j div 4];
        ds_list_set(compList, j + 3, false);
        if (isReq)
        {
            reqTotal++;
        }

        var reqCount = 1;
        var altKeys = [];
        var remSpec = is_string(rawSpec) ? rawSpec : string(rawSpec);
        while (remSpec != "")
        {
            var commaPos = string_pos(",", remSpec);
            var partRaw = "";
            if (commaPos > 0)
            {
                partRaw = string_copy(remSpec, 1, commaPos - 1);
                remSpec = string_copy(remSpec, commaPos + 1, string_length(remSpec) - commaPos);
            }
            else
            {
                partRaw = remSpec;
                remSpec = "";
            }
            var trimmedPart = string_trim(partRaw);
            if (trimmedPart != "")
            {
                var starPos = string_pos("*", trimmedPart);
                if (starPos > 0)
                {
                    var countStr = string_digits(string_copy(trimmedPart, starPos + 1, string_length(trimmedPart) - starPos));
                    if (countStr != "")
                    {
                        reqCount = max(1, floor(real(countStr)));
                    }
                    trimmedPart = string_trim(string_copy(trimmedPart, 1, starPos - 1));
                }
                if (trimmedPart != "")
                {
                    array_push(altKeys, trimmedPart);
                }
            }
        }

        if (reqCount <= 1)
        {
            var foundSingle = false;
            if (j == 0 && isWorkbench && craftkitMissing && string_pos("workbench", string(rawSpec)) > 0)
            {
                ds_list_set(compList, j + 3, true);
                if (isReq)
                {
                    reqMet++;
                }
                foundSingle = true;
            }
            else
            {
                var altLen = array_length(altKeys);
                for (var aIdx = 0; aIdx < altLen && !foundSingle; aIdx++)
                {
                    var keyName = altKeys[aIdx];
                    var trayLen = array_length(trayItems);
                    for (var tIdx = 0; tIdx < trayLen; tIdx++)
                    {
                        var slotInst = trayItems[tIdx];
                        if (slotInst.idName == keyName || ds_list_find_index(slotInst.category, keyName) >= 0 || slotInst.additional_category == keyName)
                        {
                            if (pushItems)
                            {
                                array_push(menuInst.item_array, slotInst);
                            }
                            array_delete(trayItems, tIdx, 1);
                            ds_list_set(compList, j + 3, true);
                            if (isReq)
                            {
                                reqMet++;
                            }
                            foundSingle = true;
                            break;
                        }
                    }
                }
            }
            ds_list_set(compList, j + 1, baseLabel);
        }
        else
        {
            var haveTotal = 0;
            var matchedIndices = [];
            var altLenM = array_length(altKeys);
            var trayLenM = array_length(trayItems);
            for (var tIdxM = 0; tIdxM < trayLenM; tIdxM++)
            {
                var slotM = trayItems[tIdxM];
                var matchesKey = false;
                for (var aIdxM = 0; aIdxM < altLenM; aIdxM++)
                {
                    var keyM = altKeys[aIdxM];
                    if (slotM.idName == keyM || ds_list_find_index(slotM.category, keyM) >= 0 || slotM.additional_category == keyM)
                    {
                        matchesKey = true;
                        break;
                    }
                }
                if (matchesKey)
                {
                    var slotQty = (variable_instance_exists(slotM, "can_stack") && slotM.can_stack) ? max(1, slotM.stack) : 1;
                    haveTotal += slotQty;
                    array_push(matchedIndices, tIdxM);
                }
            }

            if (haveTotal >= reqCount)
            {
                ds_list_set(compList, j + 3, true);
                if (isReq)
                {
                    reqMet++;
                }
                if (pushItems)
                {
                    for (var pIdx = 0; pIdx < array_length(matchedIndices); pIdx++)
                    {
                        array_push(menuInst.item_array, trayItems[matchedIndices[pIdx]]);
                    }
                }
                for (var dIdx = array_length(matchedIndices) - 1; dIdx >= 0; dIdx--)
                {
                    array_delete(trayItems, matchedIndices[dIdx], 1);
                }
                ds_list_set(compList, j + 1, baseLabel + " " + string(haveTotal) + "/" + string(reqCount));
            }
            else if (haveTotal > 0)
            {
                ds_list_set(compList, j + 1, baseLabel + " ~r~" + string(haveTotal) + "~/~/" + string(reqCount));
            }
            else
            {
                ds_list_set(compList, j + 1, baseLabel + " 0/" + string(reqCount));
            }
        }
    }

    return returnBool ? (reqMet >= reqTotal) : reqMet;
}
