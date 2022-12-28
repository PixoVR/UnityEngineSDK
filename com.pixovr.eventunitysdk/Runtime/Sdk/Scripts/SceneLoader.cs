using System;
using System.Collections;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Core.Fade;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixoVR.Event
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string nextScene;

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

            ServiceLocator.UnregisterAll();

            fadeeffect.Fade(FadeAction.FadeIn, () =>
            {
                StartCoroutine((PrepareLoad()));
            });
        }

        public void LoadScene(string sceneName)
        {
            nextScene = sceneName;
            lastScene = sceneName;

            ServiceLocator.UnregisterAll();

            fadeeffect.Fade(FadeAction.FadeIn, () =>
            {
                StartCoroutine((PrepareLoad()));
            });
        }

        public void RestartCurrentScene()
        {
            ServiceLocator.UnregisterAll();

            fadeeffect.Fade(FadeAction.FadeIn, () =>
            {
                StartCoroutine((ReloadRestart()));
            });
        }

        private IEnumerator PrepareLoad()
        {
            yield return new WaitForSeconds(1);

            if (scenariosData != null)
            {
                StatesService<ScenarioState>.SaveState(new ScenarioState()
                {
                    CurrentScenario = scenario
                });

                StatesService<StepsData>.SaveState(scenariosData.ListOfScenarios[(int)scenario].StepsDataLink);
                StatesService<QuizData>.SaveState(scenariosData.ListOfScenarios[(int)scenario].QuizData);
                StatesService<VoiceOverData>.SaveState(scenariosData.ListOfScenarios[(int)scenario].VoiceOverData);
            }

            SceneManager.LoadScene(nextScene);
            lastScene = string.Empty;
        }

        private IEnumerator ReloadRestart()
        {
            yield return new WaitForSeconds(1);
            SceneManager.LoadScene(Scenes.Scenario00);
        }
    }

    public enum Scenario
    {
        CONTROLTEST_AUTOMATIC = 0,
        CONTROLTEST_MANUAL = 1,
        PRACTICEMODE,
        EVALUATIONMODE
    }

    public class Scenes
    {
        public const string LobbyRoom = "Lobby";
        public const string Scenario00 = "Scenario";
    }
}