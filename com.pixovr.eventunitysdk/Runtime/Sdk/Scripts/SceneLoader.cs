using PixoVR.Core;
using PixoVR.Core.Fade;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixoVR.Event
{
    public class SceneLoader : MonoBehaviour
    {
        const string LOGIN_SCENE = "Login";
        const string LOBBY_SCENE = "LobbyRoom";
        const string SCENARIO_SCENE = "Scenario";
        
        private SceneType _currentSceneType;

        private FadeEffect _fadeEffect;

        private void Start()
        {
            _fadeEffect = ServiceLocator.Resolve<FadeEffect>();
        }

        public void LoadScene(SceneType sceneType)
        {
            ServiceLocator.UnregisterAll();

            _fadeEffect.Fade(FadeAction.FadeIn, () =>
            {
                SceneManager.LoadScene(GetSceneName(sceneType));
            });

            _currentSceneType = sceneType;
        }    

        public void RestartScene()
        {
            ServiceLocator.UnregisterAll();

            _fadeEffect.Fade(FadeAction.FadeIn, () =>
            {
                SceneManager.LoadScene(GetSceneName(_currentSceneType));
            });
        }

        private static string GetSceneName(SceneType sceneType)
        {
            return sceneType switch
            {
                SceneType.Login => LOGIN_SCENE,
                SceneType.Lobby => LOBBY_SCENE,
                SceneType.Scenario => SCENARIO_SCENE,
                _ => ""
            };
        }
    }

    public enum SceneType
    {
        Scenario,
        Lobby,
        Login
    }
}