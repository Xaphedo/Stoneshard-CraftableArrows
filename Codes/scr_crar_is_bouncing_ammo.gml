function scr_crar_is_bouncing_ammo()
{
    var lootObj = argument0;
    if (!object_exists(lootObj))
    {
        return false;
    }

    return (lootObj == o_loot_crar_hammer_arrows
        || lootObj == o_loot_crar_hammer_bolts
        || lootObj == o_loot_crar_fragile_hammer_arrows
        || lootObj == o_loot_crar_fragile_hammer_bolts);
}
