using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace PixoVR.Login
{
    public class LoginScreen : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _loginInputField;
        [SerializeField] private TMP_InputField _passwordInputField;
        [SerializeField] private Toggle _rememberMeToggle;
        [SerializeField] private GameObject _errorMessageGameObject;
        [SerializeField] private TMP_Text _errorMessageText;
        [SerializeField] private Button _loginButton;

        public event Action<string, string> LoginButtonClicked;
        public event Action<bool> RememberMeToggleValueChanged;

        private void OnEnable()
        {
            _rememberMeToggle.onValueChanged.AddListener(OnRememberMeToggleValueChanged);
            _loginButton.onClick.AddListener(OnLoginButtonClicked);
        }

        private void OnDisable()
        {
            _rememberMeToggle.onValueChanged.RemoveListener(OnRememberMeToggleValueChanged);
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        private void Start()
        {
            _errorMessageGameObject.gameObject.SetActive(false);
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

        public void ShowErrorMessage(string message)
        {
            _errorMessageGameObject.SetActive(true);
            _errorMessageText.text = message;
        }
    }
}