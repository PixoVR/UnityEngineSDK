namespace PixoVR.Event
{
    [System.Serializable]
    public enum ItemsEnum
    {
        NONE = -1,
     
        LEFT_TURN_SIGNAL_NEXT = 89,
        RIGHT_TURN_SIGNAL_NEXT = 90,
        HIGH_BEAM_NEXT = 91,
        STOP_LIGHTS_NEXT = 92,
        
        SKIP_STEP = 200,
        START_POSITION = 0,
        TELEPORT_MARKER_DOOR01 = 3,
        DOOR_CABIN = 29,
        DOOR01_HANDLE_OUTSIDE = 4,
        DOOR01_HANDLE_INSIDE = 6,
        
        WHEEL_CHOCK_1 = 101,
        WHEEL_CHOCK_2 = 102,
        
        WHEEL_CHOCKS_CORRECT = 142,
        WHEEL_CHOCKS_INCORRECT = 143,
        WHEEL_CHOCKS_REMOVED = 157,
        
        TRAILER_AIR_SUPPLY = 105,
        TRAILER_AIR_SUPPLY_IN = 106,
        TRAILER_AIR_SUPPLY_OUT = 107,
        TRAILER_AIR_SUPPLY_UI = 147,
        
        PARKING_BRAKE = 108,
        PARKING_BRAKE_IN = 109,
        PARKING_BRAKE_OUT = 110,
        PARKING_BRAKE_UI = 148,
        BUTTON_POP_OUT_CHECKER = 151,
        BUTTON_POP_OUT_CHECKER_BROKEN = 152,
        BUTTON_POP_OUT_CHECKER_CORRECT = 153,
        
        KEY_SWITCH = 111,
        KEY_SWITCH_OF = 112,
        KEY_SWITCH_ON = 113,
        KEY_SWITCH_ENGINE_ON = 114,
        
        BRAKE_FOOT_PEDAL = 115,
        BRAKE_FOOT_PEDAL_PUSH_IN = 116,
        BRAKE_FOOT_PEDAL_PUMP = 117,
        BRAKE_FOOT_PEDAL_RELEASE = 118,
        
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
        
        TRANSMISSION_PEDAL = 136,
        TRANSMISSION_PEDAL_PUSH_IN = 137,
        TRANSMISSION_PEDAL_PARTIALLY_ENGAGE = 138,
        TRANSMISSION_PEDAL_RELEASE = 139,
        
        QUESTION_ICON = 144,
        
        AIR_BRAKES = 145,
        CHECK_GOVERNOR_CUTOUT = 146,
        DRIVERS_SIDE_WINDOW = 149,
        LOW_AIR_ALARM = 150,
        LOW_AIR_60_PSI = 161,
        LOW_AIR_40_PSI = 162,
        BUILDUP_CHECK = 159,
        
        TIMER = 154,
        TIMER_STOP = 155,

        REPORT_UI = 23,
        INSPECTION_UI = 44,
        TRUCK = 156,
        LEGS = 158,
        WAITER = 160,
        
        AIR_ARROWS_BUTTONS_HANDLER_INTERACTABLE = 300,
        AIR_ARROWS_PEDALS_HANDLER_INTERACTABLE = 301,

        //--Lights Inspection--//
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
        SCORE_UI = 22,
        SCORING_PASS = 81,
        SCORING_FAIL = 82,
        SCORING_NOT_FULL = 83,
        

        
        CheckmarkHeadLight = 24,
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
        
        SteeringWheel_FreePlayTest = 201,
        SteeringWheel_FreePlayTestStarted = 202,
        SteeringWheel_FreePlayTestFinished = 203,
        
        Windshield_Cleaning = 210,
        Windshield_CleaningStarted = 211,
        Windshield_CleaningFinished = 212,
        
        
        WORKER_LEFT = 78,
        WORKER_RIGHT = 85,
        GAME_MENU = 84,
        TELEPORT_MARKER_NEAR_GAME_MENU = 86,
        ALREADY_INSPECTED = 87,
        ItemLAST = 88
    }
}