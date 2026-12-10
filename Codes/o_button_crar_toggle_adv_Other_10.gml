var curShow = variable_global_exists("crar_show_advanced") ? global.crar_show_advanced : false;
global.crar_show_advanced = !curShow;
audio_play_sound(snd_gui_accept_choose_click, 2, false);
with (o_settings_tab)
{
    if (object_get_name(object_index) == "o_msl_menu_mod")
    {
        event_user(0);
    }
}
