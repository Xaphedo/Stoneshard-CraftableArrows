event_inherited();
if (object_exists(inv_object))
{
    event_perform_object(inv_object, ev_create, 0);
}
need_perform = false;
