using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class GameMenu : MonoBehaviour
    {
        [SerializeField] private Button _finishInspectionButton;
        [SerializeField] private GameObject _finishInspection;

        [SerializeField] private Button _restartButton;
        [SerializeField] private GameObject _restart;
        
        [SerializeField] private Button _returnToLobbyButton;
        [SerializeField] private GameObject _returnToLobby;

        [SerializeField] private ConfirmationPopup _confirmationPopup;

        [SerializeField] private InteractableClass _scoringUI;
        
        [SerializeField] private GameMenuInter _gameMenuInter;

        private SceneLoader _sceneLoader;
        

        private void Start()
        {
            _sceneLoader = ServiceLocator.Resolve<SceneLoader>();
        }

        private void OnEnable()
        {
            _restartButton.onClick.AddListener(OnRestartButtonClicked);
            _finishInspectionButton.onClick.AddListener(OnFinishInspectionButtonClicked);
            _returnToLobbyButton.onClick.AddListener(OnReturnToTheLobbyClicked);
        }
        
        private void OnDisable()
        {
            _restartButton.onClick.RemoveListener(OnRestartButtonClicked);
            _finishInspectionButton.onClick.RemoveListener(OnFinishInspectionButtonClicked);
            _returnToLobbyButton.onClick.AddListener(OnReturnToTheLobbyClicked);
        }
        
        private void OnReturnToTheLobbyClicked()
        {
            _confirmationPopup.ShowPopup(
                () =>
                {
                    _confirmationPopup.HidePopup();
                   _sceneLoader.LoadScene(Scene.Lobby);
                },
                () =>
                {
                    _confirmationPopup.HidePopup();
                }, "Do you want to exit to the lobby?");
        }

        private void OnRestartButtonClicked()
        {
            _confirmationPopup.ShowPopup(
                () =>
                {
                    _confirmationPopup.HidePopup();
                    _sceneLoader.RestartScene();
                },
                () =>
                {
                    _confirmationPopup.HidePopup();
                }, 
                "Do you want to restart the scenario?");
        }

        private void OnFinishInspectionButtonClicked()
        {
            _gameMenuInter.Highlight(false);
            // EventBetter.Raise(new FreezePlayerMovementEvent());
            _confirmationPopup.ShowPopup(
                () =>
                {
                    ShowScoreUI();
                    _gameMenuInter.Execute();
                    _gameMenuInter.TurnOffModel();
                    _scoringUI.TurnOnOffState(true);
                    _confirmationPopup.HidePopup();
                    _finishInspection.SetActive(false);
                    _restart.SetActive(true);
                    _returnToLobby.SetActive(true);
                },
                () =>
                {
                    // EventBetter.Raise(new EnablePlayerMovementEvent());
                    _confirmationPopup.HidePopup();
                },
                "Do you want to finish the inspection?");
        }

        public void ShowScoreUI()
        {
            _scoringUI.Interactive(true);
        }
    }
}