event_inherited();
if (stack <= 0)
{
    scr_item_destroy();
    exit;
}
var ratio = stack / max(1, stack_limit);
if (ratio <= 0.1)
{
    i_index = 0;
}
else if (ratio <= 0.2)
{
    i_index = 1;
}
else if (ratio <= 0.5)
{
    i_index = 2;
}
else if (ratio <= 0.6)
{
    i_index = 3;
}
else if (ratio <= 0.9)
{
    i_index = 4;
}
else
{
    i_index = 5;
}
