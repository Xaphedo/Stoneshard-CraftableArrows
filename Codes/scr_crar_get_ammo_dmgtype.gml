function scr_crar_get_ammo_dmgtype()
{
    var ammoName = argument0;
    if (!is_string(ammoName) || ammoName == "")
    {
        return "";
    }

    if (ammoName == "o_inv_crar_gluetipped_arrows" || ammoName == "o_inv_crar_gluetipped_bolts")
    {
        return variable_global_exists("crar_glue_damage_type") ? global.crar_glue_damage_type : "Blunt_Damage";
    }

    if (ammoName == "o_inv_crar_hammer_arrows"
        || ammoName == "o_inv_crar_hammer_bolts"
        || ammoName == "o_inv_crar_fragile_hammer_arrows"
        || ammoName == "o_inv_crar_fragile_hammer_bolts")
    {
        return "Blunt_Damage";
    }

    if (ammoName == "o_inv_crar_sawtooth_arrows" || ammoName == "o_inv_crar_sawtooth_bolts")
    {
        return "Rending_Damage";
    }

    return "";
}
