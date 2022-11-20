using System;
using PixoVR.Event;
using PixoVR.Audio;


namespace PixoVR.Event
{
    public static class StatesService
    {
        public static ScoreState ScoreState { private set; get; }
        public static StepsData StepsData { private set; get; }
        public static QuizData QuizData { private set; get; }
        public static Scenario CurrentScenario { private set; get; }
        
        public static VoiceOverData VoiceOverData { private set; get; }
        
        public static SessionState SessionState { private set; get; }

        public static void UpdateScoreState(ScoreState scoreState)
        {
            ScoreState = scoreState;
        }

        public static void UpdateStepsData(StepsData stepsdata)
        {
            StepsData = stepsdata;
        }

        public static void UpdateQuizState(QuizData quizState)
        {
            QuizData = quizState;
        }
        
        public static void UpdateVoiceOverData(VoiceOverData voiceOverData)
        {
            VoiceOverData = voiceOverData;
        }

        public static void UpdateCurrentScenario(Scenario scenario)
        {
            CurrentScenario = scenario;
        }
        
        public static void UpdateSessionState(SessionState sessionState)
        {
            SessionState = sessionState;
        }
    }

    public class ScoreState
    {
        public int MaxScore { get; set; }
        public int CurrentScore { get; set; }
    }

    public class SessionState
    {
        public  string UserName { get; set; }
        
        public  DateTime StartTime { get; set; }
    }
}