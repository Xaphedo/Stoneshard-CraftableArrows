function scr_crar_calc_survival_chance()
{
    var lootObj = argument0;
    var baseChance = argument1;
    if (baseChance <= 0 || !object_exists(lootObj))
    {
        return baseChance;
    }

    var metaArr = scr_crar_ammo_meta_get(object_get_name(lootObj));
    var fixedDiv = metaArr[6];
    if (fixedDiv > 0)
    {
        return baseChance / max(0.01, fixedDiv);
    }

    if (metaArr[0])
    {
        var divisor = variable_global_exists("crar_fragile_break_divisor") ? global.crar_fragile_break_divisor : 4.0;
        return baseChance / max(0.01, divisor);
    }

    return baseChance;
}
