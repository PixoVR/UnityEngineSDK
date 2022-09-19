using PicoVR.Event;
using PixoVR.Audio;
using PixoVR.Event;

namespace PicoVR.Event
{
    public static class StatesService
    {
        public static ScoreState ScoreState { private set; get; }
        public static StepsData StepsData { private set; get; }
        public static QuizState QuizState { private set; get; }

        public static void UpdateScoreState(ScoreState scoreState)
        {
            ScoreState = scoreState;
        }

        public static void UpdateStepsData(StepsData stepsdata)
        {
            StepsData = stepsdata;
        }

        public static void UpdateQuizState(QuizState quizState)
        {
            QuizState = quizState;
        }
    }

    public class ScoreState
    {
        public int MaxScore { get; set; }
        public int CurrentScore { get; set; }
    }

    public class StepsState
    {
        public StepsData CurrentStepsData { get; set; }
        public VoiceOverData CurrentVoiceOverData { get; set; }
    }

    
    public class QuizState
    {
        public QuizData CurrentQuizData;
    }
}