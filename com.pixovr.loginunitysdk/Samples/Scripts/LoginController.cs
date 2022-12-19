using PixoVR.Apex;
using PixoVR.Apex.XAPI;
using PixoVR.Event;
using System;
using System.Net.Http;
using UnityEngine;

namespace PixoVR.Login.Samples
{
    public class LoginController : MonoBehaviour
    {
        [SerializeField] private LoginScreen _loginScreen;

        private bool isRememberCredentials;

        private SceneLoader _sceneLoader;

        private void OnEnable()
        {
            _loginScreen.LoginButtonClicked += OnLoginButtonClicked;
            _loginScreen.RememberMeToggleValueChanged += OnRememberMeToggleValueChanged;
        }

        private void OnDisable()
        {
            _loginScreen.LoginButtonClicked -= OnLoginButtonClicked;
            _loginScreen.RememberMeToggleValueChanged -= OnRememberMeToggleValueChanged;
        }

        private void Start()
        {
            TryGetRememberedCredentials();

            _sceneLoader = GetComponent<SceneLoader>();
        }

        private void TryGetRememberedCredentials()
        {
            var login = PlayerPrefs.GetString("login", string.Empty);
            var password = PlayerPrefs.GetString("password", string.Empty);

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password)) return;

            _loginScreen.ShowRememberedCredentials(login, password);
        }


        private void OnRememberMeToggleValueChanged(bool isToggleOn)
        {
            isRememberCredentials = isToggleOn;
        }

        private void OnLoginButtonClicked(string login, string password)
        {
            ApexSystem.Instance.OnLoginSuccess.AddListener(OnLoginSuccess);
            ApexSystem.Instance.OnLoginFailed.AddListener(OnLoginError);

            if (isRememberCredentials)
            {
                PlayerPrefs.SetString("login", login);
                PlayerPrefs.SetString("password", password);
            }

            StatesServiceNew<ApexSessionState>.SaveState(new ApexSessionState());

            ApexSystem.Login(login, password);
        }

        private void OnLoginSuccess(LoginResponseContent info)
        {
            Debug.Log("OnLoginSuccess " + info);

            var apexSessionState = StatesServiceNew<ApexSessionState>.GetState();

            apexSessionState.IsLoggedIn = true;
            apexSessionState.Email = info.Email;
            apexSessionState.UserName = info.First + " " + info.Last;

            StatesServiceNew<ApexSessionState>.SaveState(apexSessionState);

            _sceneLoader.LoadNextScene();
        }

        private void OnLoginError(FailureResponse info)
        {
            Debug.Log("OnLoginError " + info.Message);

            _loginScreen.ShowErrorMessage(info.Message);
        }
    }
}