using PicoVR.Core.Fade;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixoVR.Core
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string nextScene;

        private string lastScene;
        [SerializeField] private Scenario scenario;

        public void LoadScene()
        {
            if (lastScene == nextScene)
                return;
            lastScene = nextScene;
            ServiceLocator.Resolve<FadeEffect>().Fade(FadeAction.FadeIn, () =>
            {
                ServiceLocator.UnregisterAll();
                StartCoroutine((PrepareLoad()));
            });
        }

        IEnumerator PrepareLoad()
        {
            yield return new WaitForSeconds(1);
            SceneManager.LoadScene(nextScene);
            PlayerPrefs.SetInt("scenario", (int)scenario);
            lastScene = "";
        }
    }

    public enum Scenario
    {
        CONTROLTEST = 0,
        PRACTICEMODE,
        EVALUATIONMODE
    }
}