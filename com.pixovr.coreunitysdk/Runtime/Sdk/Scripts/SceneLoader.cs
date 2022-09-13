using PicoVR.Core.Fade;
using PixoVR.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PicoVR.Vrinput
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string nextScene;

        private string lastScene;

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
            lastScene = "";
        }
    }
}