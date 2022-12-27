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
        // --- //
        
        WHEEL_CHOCK_1 = 101,
        WHEEL_CHOCK_2 = 102,
        WHEEL_CHOCK_1_CORRECT = 103,
        WHEEL_CHOCK_2_CORRECT = 104,
        
        TRAILER_SUPPLY = 105,
        TRAILER_SUPPLY_IN = 106,
        TRAILER_SUPPLY_OUT = 107,
        
        PARKING_BRAKE = 108,
        PARKING_BRAKE_IN = 109,
        PARKING_BRAKE_OUT = 110,
        
        KEY_SWITCH = 111,
        KEY_SWITCH_OF = 112,
        KEY_SWITCH_ON = 113,
        KEY_SWITCH_ENGINE_ON = 114,
        
        SERVICE_BRAKE_FOOT_PEDAL = 115,
        SERVICE_BRAKE_FOOT_PEDAL_PUSH_IN = 116,
        SERVICE_BRAKE_FOOT_PEDAL_PUMP = 117,
        SERVICE_BRAKE_FOOT_PEDAL_RELEASE = 118,
        
        FOOT_THROTTLE_PEDAL = 119,
        FOOT_THROTTLE_PEDAL_PUSH_IN = 120,
        FOOT_THROTTLE_PEDAL_PARTIALLY_ENGAGE = 121,
        FOOT_THROTTLE_PEDAL_RELEASE = 122,
        
        GEAR_SHIFTER_AUTOMATIC = 123,
        GEAR_SHIFTER_AUTOMATIC_DRIVE = 124,
        GEAR_SHIFTER_AUTOMATIC_REVERSE = 125,
        GEAR_SHIFTER_AUTOMATIC_PARKING = 126,
        GEAR_SHIFTER_AUTOMATIC_NEUTRAL = 127,
        
        GEAR_SHIFTER_MANUAL = 128,
        GEAR_SHIFTER_MANUAL_N = 129,
        GEAR_SHIFTER_MANUAL_R = 130,
        GEAR_SHIFTER_MANUAL_1 = 131,
        GEAR_SHIFTER_MANUAL_2 = 132,
        GEAR_SHIFTER_MANUAL_3 = 133,
        GEAR_SHIFTER_MANUAL_4 = 134,
        GEAR_SHIFTER_MANUAL_5 = 135,
        
        FOOT_THROTTLE = 136,
        FOOT_THROTTLE_PUSH_IN = 136,
        FOOT_THROTTLE_PARTIALLY = 137,
        FOOT_THROTTLE_RELEASE = 138,
        
        
        
        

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