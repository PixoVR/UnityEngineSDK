using System;

namespace PixoVR.Event
{
    /// <summary>
    /// A list of functions ID that are used by the step manager to call specific methods
    /// </summary>
    [Serializable]
    public enum Function
    {
        NONE = -1,
        ACTIVATE_OBJECT = 0,
        DEACTIVATE_OBJECT = 12,
        HIGHLIGHT_OBJECTS = 1,
        TURN_OFF_HIGHLIGHT_OBJECT = 7,
        ACTIVATE_AND_HIGHLIGHT = 2,
        DEACTIVATE_AND_HIGHLIGHT_OFF = 3,
        PLAY_VOICE_OVER = 4,
        SHOW_MODEL = 5,
        HIDE_MODEL = 16,
        GRABLE_OR_INTERACT_OBJECT = 6,
        TELEPORT_TO_POSITION = 9,
        TRANSIT_TO_SCENE = 10,
        WAITING_FOR_CHOICE = 11, //function which waiting for result of user action with item state after action
        START_PLAY_ANIMATION = 13,
        START_REVERSE_ANIMATION = 14,
        OPEN_INSPECTION_MENU_FOR_ITEM = 15,
        SET_ADDITIONAL_PARAMS_FOR_ITEM = 29,
        PREPARE_INSPECTION_REPORT = 20,
        GENERATE_BREAKDOWN = 17,
        TURN_OFF_OBJECTS = 18,
        TURN_ON_OBJECTS = 19,
        SET_DEFAULT_STATE = 21,
        HIGHLIGHT_ON_SELECTION = 22,
        DELAY = 23,
        SET_VOICE_OVER_VOLUME = 24,
        SET_FX_VOLUME = 25,
        CHECK_ALREADY_INSPECTION = 26,
        SET_TIMER = 27,
        STOP_TIMER = 28
    }
}