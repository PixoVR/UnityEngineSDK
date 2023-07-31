namespace PixoVR.Event
{
    public enum Scenario
    {
        UNKNOWN = -1,
        CONTROLTEST = 0,
        PRACTICEMODE = 1,
        EVALUATIONMODE = 2,


        // Break inspection

        CONTROLTEST_MANUAL = 3,
        PRACTICEMODE_MANUAL = 4,
        EVALUATIONMODE_MANUAL = 5,

        CONTROLTEST_AUTOMATIC = 6,
        PRACTICEMODE_AUTOMATIC = 7,
        EVALUATIONMODE_AUTOMATIC = 8,
        
        PRACTICEMODE_AUTOMATIC_WHEEL_LOCK = 9,
        EVALUATIONMODE_AUTOMATIC_WHEEL_LOCK = 10,
        
        PRACTICEMODE_MANUAL_WHEEL_LOCK = 11,
        EVALUATIONMODE_MANUAL_WHEEL_LOCK = 12,
    }
}