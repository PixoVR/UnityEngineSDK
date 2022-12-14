namespace PixoVR.Event
{
    [System.Serializable]
    public enum ItemsEnum
    {
        None = -1,
        StartPosition = 0,
        TeleportMarkerDoor01 = 3,
        DoorCabin = 29,
        Door01HandleOutside = 4,
        Door01HandleInside = 6,

        //---//
        LeverTurnSignal = 5,
        LeverTurnSignalDOWN = 31,
        LeverTurnSignalUP = 32,
        LeverTurnSignalTOWARDS = 33,

        //---//
        TeleportInsideCabine = 26,
        TeleportMarkerTruckLB = 7, //Left Back
        TeleportMarkerTruckLF = 41, //Left Forward
        TeleportMarkerTruckRB = 42, //Right Back
        TeleportMarkerTruckRF = 43, //Right Forward
        TeleportMarkerTrailerLB = 59, //Trailer Left Back
        TeleportMarkerTrailerRB = 60, //Trailer Right Back

        //----//
        RightHighBeamIndicator = 14,
        LampTowardsHighBeamLeft = 15,
        LampTowardsHighBeamRight = 16,
        BulbLampTowardsHighBeamLeft = 51,
        BulbLampTowardsHighBeamRight = 52,

        // ----- //
        LeftTurnSignalIndicator = 8,
        LeftTurnSignalLampFront = 9,
        BulbLeftTurnSignalLampFront = 47,
        LeftTurnSignalTruckLampBack = 10, //Truck
        BulbLeftTurnSignalTruckLampBack = 49,
        LeftTurnSignalTrailerLampBack = 74, //Trailer
        BulbLeftTurnSignalTrailerLampBack = 61,

        // ----- //
        RightTurnSignalIndicator = 11,
        RightTurnSignalLampFront = 12,
        BulbRightTurnSignalLampFront = 48,
        RightTurnSignalTruckLampBack = 13, //Truck
        BulbRightTurnSignalTruckLampBack = 50,
        RightTurnSignalTrailerLampBack = 73, //Trailer
        BulbRightTurnSignalTrailerLampBack = 62,

        // --- //
        BrakeHandle = 19,
        BrakeHandleOn = 38,
        BrakeHandleOff = 39,
        BrakeHandleInndicator = 77,
        BrakeTruckLightLeft = 20,
        BulbBrakeTruckLightLeft = 55,
        BrakeTruckLightRight = 21,
        BulbBrakeTruckLightRight = 56,
        BrakeLightTrailerLeft = 75,
        BrakeLightTrailerRight = 76,
        BulbBrakeLightTrailerLeft = 63,
        BulbBrakeLightTrailerRight = 64,
        BrakePanel = 40,

        // --- //
        FrontLightLeft = 79,
        FrontLightRight = 80,
        SideLightLeft = 17,
        SideLightRight = 18,
        TrailerSideLightLeft = 53,
        TrailerSideLightRight = 54,

        // -- --
        ScoreUI = 22,
        ScoringPass = 81,
        ScoringFail = 82,
        ScoringNotFull = 83,
        CheckmarkHeadLight = 24,
        ReportUI = 23,
        InspectionUI = 44,
        TransitToScene_01 = 25,
        TransitToScene_02 = 27,
        TransitToScene_03 = 28,
        Nothing = 35,
        UserSatDown = 45,
        UserGotUp = 46,
        AnimationLeftTurnSignalLampFront = 65,
        AnimationRightTurnSignalLampFront = 66,
        AnimationLeftTurnSignalTruckLampBack = 67,
        AnimationRightTurnSignalTruckLampBack = 68,
        AnimationLeftTurnSignalTrailerLampBack = 69,
        AnimationRightTurnSignalTrailerLampBack = 70,
        AngleHighBeamLampLeft = 71,
        AngleHighBeamLampRight = 72,
        RightAnswer = 57,
        WrongAnswer = 58,
        LaserToolRh = 1, //right hand
        LaserToolLh = 2,
        DoorOpened = 36,
        UIHideIndicators = 34,
        WORKER_LEFT = 78,
        WORKER_RIGHT = 85,
        GameMenu = 84,
        TeleportMarkerNearGameMenu = 86,
        ALREADY_INSPECTED = 87,
        ItemLAST = 88
    }
}