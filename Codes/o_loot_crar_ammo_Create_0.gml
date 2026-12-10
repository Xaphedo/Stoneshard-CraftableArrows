event_inherited();
var lootObjName = object_get_name(object_index);
if (string_pos("o_loot_", lootObjName) != 1)
{
    var parentIdx = object_get_parent(object_index);
    if (object_exists(parentIdx))
    {
        lootObjName = object_get_name(parentIdx);
    }
}
inv_object = __asset_get_index("o_inv_" + string_delete(lootObjName, 1, 7));
if (object_exists(inv_object))
{
    event_perform_object(inv_object, ev_create, 0);
}
