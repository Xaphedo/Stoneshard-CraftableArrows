function scr_crar_has_blade()
{
    var bladeTypes = ["dagger", "sword", "axe", "2hsword", "2haxe"];
    var arrLen = array_length(bladeTypes);
    for (var idx = 0; idx < arrLen; idx++)
    {
        var wType = bladeTypes[idx];
        if (scr_is_weapon_type_any_hand(wType))
        {
            return true;
        }
        if (scr_instance_exists_item(wType, "count", true, 8) > 0)
        {
            return true;
        }
    }
    return false;
}
