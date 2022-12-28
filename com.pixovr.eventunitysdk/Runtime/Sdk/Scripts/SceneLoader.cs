using System;
using System.Collections;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Core.Fade;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixoVR.Event
{
    public class SceneLoader : MonoBehaviour
    {
        private Scene _currentScene;

        private FadeEffect _fadeEffect;

        private void Start()
        {
            _fadeEffect = ServiceLocator.Resolve<FadeEffect>();
        }

        public void LoadScene(Scene scene)
        {
            ServiceLocator.UnregisterAll();

            _fadeEffect.Fade(FadeAction.FadeIn, () =>
            {
                SceneManager.LoadScene($"{scene}");
            });

            _currentScene = scene;
        }    

        public void RestartScene()
        {
            ServiceLocator.UnregisterAll();

            _fadeEffect.Fade(FadeAction.FadeIn, () =>
            {
                SceneManager.LoadScene($"{_currentScene}");
            });
        }
    }

    public enum Scene
    {
        Scenario,
        Lobby
    }
}