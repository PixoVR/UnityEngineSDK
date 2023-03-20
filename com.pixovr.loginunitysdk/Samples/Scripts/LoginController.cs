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
            ApexSystem.Instance.OnPingFailed.AddListener(OnApexPingFailed);
            ApexSystem.Instance.OnPingSuccess.AddListener(OnApexPingSucceeded);
            
            ApexSystem.Ping();
            _loginScreen.SetOnlineMode(Mode.Unknown);
            _loginScreen.LoginButtonClicked += OnLoginButtonClicked;
            _loginScreen.RememberMeToggleValueChanged += OnRememberMeToggleValueChanged;
        }

        private void OnDisable()
        {
            ApexSystem.Instance.OnPingFailed.RemoveListener(OnApexPingFailed);
            ApexSystem.Instance.OnPingSuccess.RemoveListener(OnApexPingSucceeded);
            
            _loginScreen.LoginButtonClicked -= OnLoginButtonClicked;
            _loginScreen.RememberMeToggleValueChanged -= OnRememberMeToggleValueChanged;
        }

        private void Start()
        {
            TryGetRememberedCredentials();

            _sceneLoader = GetComponent<SceneLoader>();
        }

        private void OnApexPingFailed(HttpResponseMessage info)
        {
            _loginScreen.SetOnlineMode(Mode.Offline);
        }

        private void OnApexPingSucceeded(HttpResponseMessage info)
        {
            _loginScreen.SetOnlineMode(Mode.Online);
        }

        private void TryGetRememberedCredentials()
        {
            var login = PlayerPrefs.GetString("login", string.Empty);
            var password = PlayerPrefs.GetString("password", string.Empty);

            Debug.Log($"SavedCredsTest::TryGetRememberedCredentials login {login} password {!string.IsNullOrEmpty(password)}");
            
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password)) return;

            _loginScreen.ShowRememberedCredentials(login, password);
        }


        private void OnRememberMeToggleValueChanged(bool isToggleOn)
        {
            isRememberCredentials = isToggleOn;
            Debug.Log($"SavedCredsTest::OnRememberMeToggleValueChanged isRememberCredentials {isRememberCredentials}");
        }

        private void OnLoginButtonClicked(string login, string password)
        {
            ApexSystem.Instance.OnLoginSuccess.AddListener(OnLoginSuccess);
            ApexSystem.Instance.OnLoginFailed.AddListener(OnLoginError);

            Debug.Log($"SavedCredsTest::OnLoginButtonClicked isRememberCredentials {isRememberCredentials}");
            
            if (isRememberCredentials)
            {
                PlayerPrefs.SetString("login", login);
                PlayerPrefs.SetString("password", password);
                
                //for testing only, remove when remember me is fixed
                var savedLogin = PlayerPrefs.GetString("login", string.Empty);
                var savedPassword = PlayerPrefs.GetString("password", string.Empty);
                Debug.Log($"SavedCredsTest::OnLoginButtonClicked " +
                          $"savedLogin {savedLogin} savedPassword {!string.IsNullOrEmpty(savedPassword)}");
            }

            StatesService.SaveState(new ApexSessionState());

            ApexSystem.Login(login, password);
        }

        private void OnLoginSuccess(LoginResponseContent info)
        {
            Debug.Log("OnLoginSuccess " + info);

            var apexSessionState = StatesService.GetState<ApexSessionState>();

            apexSessionState.IsLoggedIn = true;
            apexSessionState.Email = info.Email;
            apexSessionState.UserName = info.First + " " + info.Last;

            StatesService.SaveState(apexSessionState);

            _sceneLoader.LoadScene(SceneType.Lobby);
        }

        private void OnLoginError(FailureResponse info)
        {
            Debug.Log("OnLoginError " + info.Message);

            _loginScreen.ShowErrorMessage(info.Message);
        }
    }
}