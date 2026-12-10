event_inherited();
if (object_exists(inv_object))
{
    event_perform_object(inv_object, ev_create, 0);
}
need_perform = false;
if (stack <= 5)
{
    i_index = max(0, stack - 1);
}
else
{
    i_index = 5;
}
image_index = i_index;
