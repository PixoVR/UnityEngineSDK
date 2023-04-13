using System;

namespace PixoVR.Event
{
    [Serializable]
    public enum Function
    {
        None = -1,
        ActivateObject = 0,
        DeactivateObject = 12,
        HighlightObjects = 1,
        TurnOffHighlightObject = 7,
        ActivateAndHighlight = 2,
        DeactivateAndHighlightOff = 3,
        PlayVoiceOver = 4,
        OpenTheDoor = 5,
        GrableOrInteractObject = 6,
        TeleportToPosition = 9,
        TransitToScene = 10,
        WaitingForChoice = 11, //function which waiting for result of user action with item state after action
        StartPlayAnimation = 13,
        StartReverseAnimation = 14,
        OpenInspectionMenuForItem = 15,
        PrepareInspectionReport = 20,
        OpenInteractionMenuForItem = 16,
        GenerateBreakdown = 17,
        TurnOffObjects = 18,
        TurnOnObjects = 19,
        SetDefaultState = 21,
        HighlightOnSelection = 22,
        Delay = 23,
        SetVoiceOverVolume = 24,
        SetFxVolume = 25
    }
}