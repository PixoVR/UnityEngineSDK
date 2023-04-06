using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Login
{
    public enum Mode
    {
        Unknown,
        Offline,
        Online
    }

    public class LoginScreen : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _loginInputField;
        [SerializeField] private TMP_InputField _passwordInputField;
        [SerializeField] private Toggle _rememberMeToggle;
        [SerializeField] private GameObject _errorMessageGameObject;
        [SerializeField] private GameObject _OfflineModeMessageGameObject;
        [SerializeField] private TMP_Text _errorMessageText;
        [SerializeField] private Button _loginButton;

        public event Action<string, string> LoginButtonClicked;
        public event Action<bool> RememberMeToggleValueChanged;

        private void OnEnable()
        {
            _rememberMeToggle.onValueChanged.AddListener(OnRememberMeToggleValueChanged);
            _loginButton.onClick.AddListener(OnLoginButtonClicked);

            _loginInputField.onSelect.AddListener(OnLoginInputSelected);
            _loginInputField.onDeselect.AddListener(OnLoginInputDeselected);
            _passwordInputField.onSelect.AddListener(OnPasswordInputSelected);
            _passwordInputField.onDeselect.AddListener(OnPasswordInputDeselected);
            _loginInputField.onValueChanged.AddListener(OnLoginInputValueChanged);
            _passwordInputField.onValueChanged.AddListener(OnPasswordInputValueChanged);
        }
        
        private void OnDisable()
        {
            _rememberMeToggle.onValueChanged.RemoveListener(OnRememberMeToggleValueChanged);
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
            
            _loginInputField.onSelect.RemoveListener(OnLoginInputSelected);
            _loginInputField.onDeselect.RemoveListener(OnLoginInputDeselected);
            _passwordInputField.onSelect.RemoveListener(OnPasswordInputSelected);
            _passwordInputField.onDeselect.RemoveListener(OnPasswordInputDeselected);
            _loginInputField.onValueChanged.RemoveListener(OnLoginInputValueChanged);
            _passwordInputField.onValueChanged.RemoveListener(OnPasswordInputValueChanged);
        }

        private void Start()
        {
            _errorMessageGameObject.gameObject.SetActive(false);
        }
        
        private void OnPasswordInputDeselected(string message)
        {
            Debug.Log($"Password input deselected {message}");
        }

        private void OnLoginInputDeselected(string message)
        {
            Debug.Log($"Login input deselected {message}");
        }

        private void OnPasswordInputSelected(string message)
        {
            Debug.Log($"Password input selected {message}");
        }

        private void OnLoginInputSelected(string message)
        {
            Debug.Log($"Login input selected {message}");
        }
        
        private void OnLoginInputValueChanged(string message)
        {
            Debug.Log($"Login value change {message}");
        }
        
        private void OnPasswordInputValueChanged(string message)
        {
            Debug.Log($"Password value change {message}");
        }


        private void OnRememberMeToggleValueChanged(bool isToggleOn)
        {
            RememberMeToggleValueChanged?.Invoke(isToggleOn);
        }

        private void OnLoginButtonClicked()
        {
            if (string.IsNullOrEmpty(_loginInputField.text) || string.IsNullOrEmpty(_passwordInputField.text))
                return;

            LoginButtonClicked?.Invoke(_loginInputField.text, _passwordInputField.text);
        }

        public void ShowRememberedCredentials(string login, string password)
        {
            _loginInputField.text = login;
            _passwordInputField.text = password;
        }

        public void SetRememberMe(bool isOn)
        {
            _rememberMeToggle.SetIsOnWithoutNotify(isOn);
        }

        public void ShowErrorMessage(string message)
        {
            _errorMessageGameObject.SetActive(true);
            _errorMessageText.text = message;
        }

        public void SetOnlineMode(Mode mode)
        {
            _loginInputField.interactable = mode == Mode.Online;
            _passwordInputField.interactable = mode == Mode.Online;
            _rememberMeToggle.interactable = mode == Mode.Online;
            _OfflineModeMessageGameObject.SetActive(mode == Mode.Offline);
            _loginButton.interactable = mode == Mode.Online;
        }
    }
}