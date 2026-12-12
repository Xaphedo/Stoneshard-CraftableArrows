#nullable enable

namespace CraftableArrows;

internal static class ModConstants
{
    public const string ModTag = "CrAr";
    public const string ModTagLower = "crar";

    public const string SettingsIniFile = "crar_settings.ini";
    public const string SettingsIniSection = "CraftableArrows";

    public static readonly string[] StoneshardLocaleOrder =
    {
        "ru-RU",
        "en-US",
        "zh-CN",
        "de-DE",
        "es-419",
        "fr-FR",
        "it-IT",
        "pt-BR",
        "pl-PL",
        "tr-TR",
        "ja-JP",
        "ko-KR",
    };

    public static readonly string[] ItemIds =
    {
        "crar_hideglue",
        "crar_feathers",
        "crar_arrowheads_leafshaped",
        "crar_arrowheads_broadhead",
        "crar_arrowheads_bodkin",
        "crar_arrowheads_hammer",
        "crar_arrowheads_rondel",
        "crar_arrowheads_sawtooth",
        "crar_charredtip_arrows",
        "crar_charredtip_bolts",
        "crar_gluetipped_arrows",
        "crar_gluetipped_bolts",
        "crar_fragile_leafshaped_arrows",
        "crar_fragile_broadhead_arrows",
        "crar_fragile_bodkin_arrows",
        "crar_fragile_hammer_arrows",
        "crar_fragile_leafshaped_bolts",
        "crar_fragile_broadhead_bolts",
        "crar_fragile_bodkin_bolts",
        "crar_fragile_hammer_bolts",
        "crar_hammer_arrows",
        "crar_hammer_bolts",
        "crar_rondel_arrows",
        "crar_rondel_bolts",
        "crar_sawtooth_arrows",
        "crar_sawtooth_bolts",
    };

    public static readonly string[] LogKeys =
    {
        "crar_log_craft_ammo",
        "crar_log_strip_tips",
    };

    public static readonly string[] GuiKeys =
    {
        "crar_ctx_make_charred_arrows",
        "crar_ctx_make_charred_bolts",
        "crar_ctx_glue_arrows",
        "crar_ctx_glue_bolts",
        "crar_ctx_glue_fragile_arrows",
        "crar_ctx_glue_fragile_bolts",
        "crar_ctx_strip_tips",
        "crar_err_need_fire",
        "crar_err_need_blade",
        "crar_err_need_sticks",
        "crar_err_need_feathers",
        "crar_err_need_glue",
        "crar_err_need_shafts",
        "crar_err_missing_prefix",
        "crar_recipe_glue_qty_note",
        "crar_recipe_hideglue_note",
        "crar_set_header",
        "crar_set_easy_sell",
        "crar_set_easy_sell_tip",
        "crar_set_in_purses",
        "crar_set_in_purses_tip",
        "crar_set_t3_ammo_gated",
        "crar_set_t3_ammo_gated_tip",
        "crar_set_char_arr_min",
        "crar_set_char_arr_max",
        "crar_set_char_blt_min",
        "crar_set_char_blt_max",
        "crar_set_char_dmg",
        "crar_set_char_ap",
        "crar_set_glue_arr_min",
        "crar_set_glue_arr_max",
        "crar_set_glue_blt_min",
        "crar_set_glue_blt_max",
        "crar_set_glue_dmg",
        "crar_set_glue_ap",
        "crar_set_glue_acc",
        "crar_set_glue_dmgtype",
        "crar_set_fragile_div",
        "crar_set_reg_tip_drop",
        "crar_set_frag_tip_drop",
        "crar_dmg_blunt",
        "crar_dmg_piercing",
        "crar_dmg_slashing",
        "crar_dmg_rending",
        "crar_set_show_adv",
        "crar_set_hide_adv",
        "crar_set_toggle_adv_tip",
        "crar_set_hide_charred_no_sticks",
        "crar_set_hide_charred_no_sticks_tip",
    };
}

internal static class VanillaSymbols
{
    // Tables
    public const string TableItems = "gml_GlobalScript_table_items";
    public const string TableItemsStats = "gml_GlobalScript_table_items_stats";
    public const string TableRecipesCraft = "gml_GlobalScript_table_recipes_craft";
    public const string TableLog = "gml_GlobalScript_table_log";
    public const string TableGui = "gml_GlobalScript_table_gui";

    // Table section end markers
    public const string ConsumNameEndMarker = ";consum_name_end;";
    public const string ConsumMidEndMarker = ";consum_mid_end;";
    public const string ConsumDescEndMarker = ";consum_desc_end;";
    public const string TableTextEndMarker = ";text_end;";
    public const string TableRecipesOtherHeader = ";;;;;;OTHER;;;;;";

    // Vanilla scripts
    public const string ScriptDsInit = "gml_GlobalScript_scr_ds_init";
    public const string ScriptAtrCalcCombat = "gml_GlobalScript_scr_atr_calc_combat";
    public const string ScriptCreateContextMenu = "gml_GlobalScript_scr_create_context_menu";
    public const string ScriptCraftingRecipeGetComponentsData = "gml_GlobalScript_scr_crafting_recipe_get_components_data";
    public const string ScriptNpcSetGlobalInfo = "gml_GlobalScript_scr_npc_set_global_info";
    public const string ScriptUnitDeathMorale = "gml_GlobalScript_scr_unit_death_morale";
    public const string ScriptLootChickencoop = "gml_GlobalScript_scr_loot_chickencoop";
    public const string ScriptItemCanAddToContainer = "gml_GlobalScript_scr_item_can_add_to_container";
    public const string ScriptInvFindFreeCell = "gml_GlobalScript_scr_inv_find_free_cell";
    public const string ScriptIsBuying = "gml_GlobalScript_scr_is_buying";

    // Vanilla object events
    public const string ObjectDataLoaderOther10 = "gml_Object_o_dataLoader_Other_10";
    public const string ObjectQuiverParentCreate0 = "gml_Object_o_inv_quiver_parent_Create_0";
    public const string ObjectBoltQuiverParentCreate0 = "gml_Object_o_inv_bolt_quiver_parent_Create_0";
    public const string ObjectCampfireParentMouse5 = "gml_Object_o_campfire_parent_Mouse_5";
    public const string ObjectInvSlotMouse5 = "gml_Object_o_inv_slot_Mouse_5";
    public const string ObjectInvSlotStep0 = "gml_Object_o_inv_slot_Step_0";
    public const string ObjectSplitStackSliderOther10 = "gml_Object_o_split_stack_slider_Other_10";
    public const string ObjectContextButtonMouse4 = "gml_Object_o_context_button_Mouse_4";
    public const string ObjectPlayerOther17 = "gml_Object_o_player_Other_17";
    public const string ObjectArrowOther10 = "gml_Object_o_arrow_Other_10";
    public const string ObjectArrowOther11 = "gml_Object_o_arrow_Other_11";
    public const string ObjectCraftingConsumsMenuOther13 = "gml_Object_o_craftingConsumsMenu_Other_13";
    public const string ObjectCraftingConsumsMenuOther14 = "gml_Object_o_craftingConsumsMenu_Other_14";
    public const string ObjectCraftingMenuRecipeButtonOther10 = "gml_Object_o_craftingMenuRecipeButton_Other_10";
    public const string ObjectCraftingFoodMenuOther13 = "gml_Object_o_craftingFoodMenu_Other_13";
    public const string ObjectHoverRecipeOther20 = "gml_Object_o_hoverRecipe_Other_20";
    public const string ObjectHoverRecipeOther21 = "gml_Object_o_hoverRecipe_Other_21";
    public const string ObjectContainerOther13 = "gml_Object_c_container_Other_13";
    public const string ObjectContainerDestroy0 = "gml_Object_c_container_Destroy_0";
    public const string ObjectSettingsTabOther10 = "gml_Object_o_settings_tab_Other_10";
    public const string ObjectSettingsTabOther11 = "gml_Object_o_settings_tab_Other_11";
    public const string ObjectBirdParentCreate0 = "gml_Object_o_bird_parent_Create_0";
    public const string ObjectVillageChickenCreate0 = "gml_Object_o_villagechicken_Create_0";
    public const string ObjectVillageChicken2Create0 = "gml_Object_o_villagechicken2_Create_0";
    public const string ObjectInteractiveHarvestOther10 = "gml_Object_o_interactive_harvest_Other_10";
}
