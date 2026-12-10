function scr_crar_apply_runtime_settings()
{
    scr_crar_refresh_bolt_maps();

    var ahCount = instance_number(o_inv_crar_arrowheads_parent);
    var ahList = [];
    for (var idx = 0; idx < ahCount; idx++)
    {
        var ahInst = instance_find(o_inv_crar_arrowheads_parent, idx);
        if (instance_exists(ahInst))
        {
            array_push(ahList, ahInst);
        }
    }
    for (var j = 0; j < array_length(ahList); j++)
    {
        scr_crar_sync_arrowhead_flags(ahList[j]);
    }

    var charArrCount = instance_number(o_inv_crar_charredtip_arrows);
    for (var idxA = 0; idxA < charArrCount; idxA++)
    {
        var caInst = instance_find(o_inv_crar_charredtip_arrows, idxA);
        with (caInst)
        {
            scr_consum_attribute_simple_add("Weapon_Damage", global.crar_charred_dmg);
            scr_consum_attribute_simple_add("Armor_Piercing", global.crar_charred_ap);
        }
    }

    var charBltCount = instance_number(o_inv_crar_charredtip_bolts);
    for (var idxB = 0; idxB < charBltCount; idxB++)
    {
        var cbInst = instance_find(o_inv_crar_charredtip_bolts, idxB);
        with (cbInst)
        {
            scr_consum_attribute_simple_add("Weapon_Damage", global.crar_charred_dmg, true);
            scr_consum_attribute_simple_add("Armor_Piercing", global.crar_charred_ap, true);
        }
    }

    var glueArrCount = instance_number(o_inv_crar_gluetipped_arrows);
    for (var idxC = 0; idxC < glueArrCount; idxC++)
    {
        var gaInst = instance_find(o_inv_crar_gluetipped_arrows, idxC);
        with (gaInst)
        {
            scr_consum_attribute_simple_add("Weapon_Damage", global.crar_glue_dmg);
            scr_consum_attribute_simple_add("Hit_Chance", global.crar_glue_acc);
            scr_consum_attribute_simple_add("Armor_Piercing", global.crar_glue_ap);
        }
    }

    var glueBltCount = instance_number(o_inv_crar_gluetipped_bolts);
    for (var idxD = 0; idxD < glueBltCount; idxD++)
    {
        var gbInst = instance_find(o_inv_crar_gluetipped_bolts, idxD);
        with (gbInst)
        {
            scr_consum_attribute_simple_add("Weapon_Damage", global.crar_glue_dmg, true);
            scr_consum_attribute_simple_add("Hit_Chance", global.crar_glue_acc, true);
            scr_consum_attribute_simple_add("Armor_Piercing", global.crar_glue_ap, true);
        }
    }

    if (instance_exists(o_player))
    {
        with (o_player)
        {
            scr_atr_calc_combat();
        }
    }
}
