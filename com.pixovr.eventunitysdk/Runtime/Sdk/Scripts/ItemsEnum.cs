namespace PixoVR.Event
{
    /// <summary>
    /// Represents a list of ID for interactable objects
    /// </summary>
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
        
        WHEEL_CHOCKS_MANAGER = 141,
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
        LeverTurnSignalFOWARDS = 410,
        LeverTurnSignalClick = 270,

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
        
        
        //InVehicle
        STEERING_WHEEL_FREE_PLAY_TEST = 201,
        STEERING_WHEEL_FREE_PLAY_TEST_STARTED = 202,
        STEERING_WHEEL_FREE_PLAY_TEST_FINISHED = 203,
        
        WINDSHIELD_CLEANING = 210,
        WINDSHIELD_CLEANING_STARTED = 211,
        WINDSHIELD_CLEANING_FINISHED = 212,
        
        COMPARTMENT_DOOR = 213,
        COMPARTMENT_DOOR_OPEN = 214,
        COMPARTMENT_DOOR_CLOSED = 215,
        COMPARTMENT_DOOR_HANDLE = 216,
        COMPARTMENT_DOOR_HANDLE_PULLED = 230,
        
        COMPARTMENT_ELEMENTS = 217,
        
        DRIVERS_SEAT = 225,
        
        WINDOWS_CONTROLLER = 227,

        LEFT_SIDE_WINDOW = 226,
        RIGHT_SIDE_WINDOW = 229,

        LEFT_SIDE_WINDOW_CONTROLLER = 232,
        RIGHT_SIDE_WINDOW_CONTROLLER = 233,
        LEFT_SIDE_WINDOW_INSPECTED = 260,
        RIGHT_SIDE_WINDOW_INSPECTED = 261,
        
        MIRRORS_CONTROLLER = 290,
        MIRRORS_SURFACE_CHECKER = 291,
        MIRRORS_CONTROLLER_LEFT_SELECTED = 292,
        MIRRORS_CONTROLLER_RIGHT_SELECTED = 293,
        MIRROR_LEFT = 294,
        MIRROR_RIGHT = 295,
        MIRROR_ROTATION_LEFT = 296,
        MIRROR_ROTATION_RIGHT = 297,
        MIRROR_ROTATION_ALL_INSPECTED = 298,

        DASHBOARD = 234,
        DASHBOARD_CLEANED = 235,
        DASHBOARD_CLEANER = 236,
        
        BLOWER_MOTOR = 238,
        BLOWER_MOTOR_KNOB = 239,
        BLOWER_MOTOR_KNOB_ON = 240,
        BLOWER_MOTOR_KNOB_OFF = 241,
        BLOWER_MOTOR_BROKEN = 273,

        TEMPERATURE_CONTROLLER = 244,
        TEMPERATURE_RISEN = 245,
        TEMPERATURE_RISEN_BROKEN = 403,
        TEMPERATURE_TURN_OFF = 246,
        
        HEATING_SELECTOR = 248,
        HEATING_WINDOW_FINISHED = 249,
        HEATING_SELECTOR_OFF = 247,
        
        FROST_ON_WINDOW = 231,
        
        CONTROLLERS_MANUAL = 242,
        CONTROLLERS_AUTOMATIC = 243,
        
        RED_BOX = 280,
        RED_BOX_CLICKED = 281,
        FUSE_ORGANIZER = 285,
        FUSE_ORGANIZER_CLICKED = 286,
        
        FIRE_EXTINGUISHER = 267,
        FIRE_EXTINGUISHER_LASER = 263,
        FIRE_EXTINGUISHER_GRAB = 266,
        FIRE_EXTINGUISHER_CHARGE = 264,
        FIRE_EXTINGUISHER_LABEL = 265,

        DOCUMENT_POUCH = 310,
        ANNUAL_REPORT_CHECKED = 311,
        REGISTRATION_CHECKED = 312,
        
        SEAT_BELT = 271,
        HORNS_CONTROLLER = 320,
        ELECTRIC_HORN = 321,
        AIR_HORN = 322,
        
        HAZARD_SWITCH = 330,
        DOME_LIGHT_SWITCH = 331,
        UTILITY_LIGHT_SWITCH = 332,
        
        INTERAXLE_DIFFERENTIAL = 360,
        FIFTH_WHEEL = 361,
        
        TURN_SIGNALS_INDICATORS_CONTROLLER = 370,
        TURN_SIGNALS_INDICATORS_CHECKED = 371,
        HIGH_BEAM_INDICATOR = 372,
        HIGH_BEAM_INDICATOR_CHECKED = 373,
        
        ABS_CHECK = 380,
        //Gauges
        OIL_PRESSURE_GAUGE = 350,
        COOLANT_TEMPERATURE_GAUGE = 351,
        TACHOMETER_GAUGE = 352,
        SPEEDOMETER_GAUGE = 353,
        FUEL_GAUGE = 354,
        AIR_PRESSURE_GAUGE = 355,
        VOLTMETER_GAUGE = 356,
        
        IV_SCORING_UI = 250,
        FINISHED_ALL_INSPECTION = 262,
        NON_LINEAR_CONTROLLER = 268,
        NON_LINEAR_BLOCK_FINISHED = 259,
        NON_LINEAR_CONTROLLER_2 = 269,
        NON_LINEAR_2_BLOCK_FINISHED = 272,
        IN_VEHICLE_FIRST_INSPECTION = 251,
        IN_VEHICLE_SECOND_INSPECTION = 252,
        IN_VEHICLE_THIRD_INSPECTION = 253,
        IN_VEHICLE_FOURTH_INSPECTION = 254,
        IN_VEHICLE_FIFTH_INSPECTION = 255,
        IN_VEHICLE_SIXTH_INSPECTION = 256,
        IN_VEHICLE_SEVENTH_INSPECTION = 257,
        IN_VEHICLE_EIGHTH_INSPECTION = 258,
        
        LEFT_WINDOW_GLASS = 333,
        RIGHT_WINDOW_GLASS = 334,
        
        FOOT_PEDALS_GARBAGE = 340,
        FOOT_PEDALS_TUG = 341,
        FOOT_PEDALS_TUG_TRANSMISSION = 346,
        FOOT_PEDALS_TUG_BRAKE = 347,
        FOOT_PEDALS_TUG_THROTTLE = 348,
        FOOT_THROTTLE_PEDAL_STATE_CHECK = 342,
        FOOT_BRAKE_PEDAL_STATE_CHECK = 343,
        FOOT_TRANSMISSION_PEDAL_STATE_CHECK = 344,
        FOOT_PEDALS_TUG_CLICK = 345,
        
        WAYPOINTS_INSIDE_CABIN = 390,
        WAYPOINTS_OUTSIDE_CABIN = 391,
        WAYPOINTS_OUTSIDE_NEAR_DOOR_CABIN = 392,
        WAYPOINTS_OUTSIDE_ON_FINISH = 393,
        
        STATIC_GUIDE_UI_ON_CAB = 394,
        
        FINISH_INSPECTION_REMINDER = 400,
        THROTTLE_AND_TACHOMETER = 401,
        
        
        WORKER_LEFT = 78,
        WORKER_RIGHT = 85,
        WORKER_HELPER_LIGHTS = 402,
        GAME_MENU = 84,
        TELEPORT_MARKER_NEAR_GAME_MENU = 86,
        TELEPORT_MARKER_CAB_DOOR = 93,
        TELEPORT_MARKER_COMPARTMENT_DOOR = 94,
        ALREADY_INSPECTED = 87,
        ItemLAST = 88
    }
}