function scr_crar_add_slider()
{
    var parentCont = argument0;
    var barWidth = argument1;
    var uiDepth = argument2;
    var kindIdx = argument3;
    var labelKey = argument4;
    var minVal = argument5;
    var maxVal = argument6;
    var stepsCnt = argument7;
    var curVal = argument8;

    var labelColor = make_colour_rgb(149, 121, 106);
    var labelTxt = ds_map_find_value_ext(global.color_hovers_text, labelKey, labelKey);
    var grp = scr_guiCreateContainer(parentCont, o_guiContainerEmpty, uiDepth, 0, 0, 2);
    scr_guiContainerChildrenSpaceUpdate(grp, 0, 1);
    scr_guiCreateText(grp, uiDepth - 1, 0, 0, labelTxt, labelColor);

    var barRow = scr_guiCreateContainer(grp, o_guiContainerEmpty, uiDepth, 0, 0);
    scr_guiSizeUpdate(barRow, barWidth, 14);
    var barInst = scr_guiCreateContainer(barRow, o_music_bar, uiDepth - 1, 0, 0);
    var sliderInst = scr_guiCreateInteractive(barInst, o_slider_crar_setting, uiDepth - 2);
    barInst.slider = sliderInst;
    sliderInst.settingKind = kindIdx;
    sliderInst.valueMin = minVal;
    sliderInst.valueMax = maxVal;
    sliderInst.fixed = true;
    sliderInst.fixedSteps = stepsCnt;
    var span = max(1, maxVal - minVal);
    sliderInst.positionPercent = (clamp(curVal, minVal, maxVal) - minVal) / span;
    with (sliderInst)
    {
        event_user(1);
        crarReady = true;
    }
}
