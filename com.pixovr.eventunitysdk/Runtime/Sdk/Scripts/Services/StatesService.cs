using PicoVR.Event;
using PixoVR.Audio;
using PixoVR.Event;

namespace PicoVR.Event
{
    public static class StatesService
    {
        public static ScoreState ScoreState { private set; get; }
        public static StepsData StepsData { private set; get; }
        public static QuizData QuizData { private set; get; }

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
    }

    public class ScoreState
    {
        public int MaxScore { get; set; }
        public int CurrentScore { get; set; }
    }
}