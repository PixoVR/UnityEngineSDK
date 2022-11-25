using System;
using System.Collections;
using PixoVR.Core;
using PixoVR.Core.Fade;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixoVR.Event
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string nextScene;
        [SerializeField] private bool reloadCurrentScene = false;
        private string lastScene;
        [SerializeField] private Scenario scenario;
        [SerializeField] private ScenariosData scenariosData;
        private FadeEffect fadeeffect;
        private void Start()
        {
            fadeeffect = ServiceLocator.Resolve<FadeEffect>();
        }

        public void LoadNextScene()
        {
            if (lastScene == nextScene)
                return;
            lastScene = nextScene;
            fadeeffect.Fade(FadeAction.FadeIn, () =>
            {
                ServiceLocator.UnregisterAll();
                StartCoroutine((PrepareLoad()));
            });
        }

        public void LoadScene(string sceneName)
        {
            nextScene = sceneName;
            lastScene = sceneName;

            fadeeffect.Fade(FadeAction.FadeIn, () =>
            {
                ServiceLocator.UnregisterAll();
                StartCoroutine((PrepareLoad()));
            });
        }
        
        public void RestartCurrentScene()
        {
            fadeeffect.Fade(FadeAction.FadeIn, () =>
            {
                ServiceLocator.UnregisterAll();
                StartCoroutine((PrepareLoad()));
            });
        }

        private IEnumerator PrepareLoad()
        {
            yield return new WaitForSeconds(1);

            if (scenariosData != null)
            {
                StatesService.UpdateCurrentScenario(scenario);
                StatesService.UpdateStepsData(scenariosData.ListOfScenarios[(int)scenario].StepsDataLink);
                StatesService.UpdateQuizState(scenariosData.ListOfScenarios[(int)scenario].QuizData);
                StatesService.UpdateVoiceOverData(scenariosData.ListOfScenarios[(int)scenario].VoiceOverData);
            }

            SceneManager.LoadScene(nextScene);
            lastScene = string.Empty;
        }
        
        private IEnumerator ReloadRestart()
        {
            yield return new WaitForSeconds(1);

            if (scenariosData != null)
            {
                StatesService.UpdateCurrentScenario(scenario);
                StatesService.UpdateStepsData(scenariosData.ListOfScenarios[(int)scenario].StepsDataLink);
                StatesService.UpdateQuizState(scenariosData.ListOfScenarios[(int)scenario].QuizData);
                StatesService.UpdateVoiceOverData(scenariosData.ListOfScenarios[(int)scenario].VoiceOverData);
            }

            SceneManager.LoadScene(lastScene);
            lastScene = string.Empty;
        }
    }

    public enum Scenario
    {
        CONTROLTEST = 0,
        PRACTICEMODE,
        EVALUATIONMODE
    }

    public class Scenes
    {
        public const string LobbyRoom = "LobbyRoom";
        public const string Scenario00 = "Scenario00";
    }
}