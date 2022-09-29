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
        private SceneLoader _sceneLoader;

        private long timeDuration;
        private bool isRememberCredentials;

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
            _sceneLoader = GetComponent<SceneLoader>();

            TryGetRememberedCredentials();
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

            ApexSystem.Login(login,password);
        }

        public void JoinSession()
        {
            ApexSystem.Instance.OnJoinSessionSuccess.AddListener(OnJoinSessionSuccess);
            ApexSystem.Instance.OnJoinSessionFailed.AddListener(OnJoinSessionFailed);

            timeDuration = DateTime.Now.ToFileTime();
            Extension contextExtension = new Extension();
            contextExtension.AddSimple("TimeJoined", DateTime.Now.ToString());
            ApexSystem.JoinSession();
        }

        public void CompleteSession(float score, float minScore, float maxScore, bool isComplete, bool isSuccess)
        {
            float scaled = 100;

            TimeSpan finalTiming = DateTime.Now - DateTime.FromFileTime(timeDuration);
            int duration = finalTiming.Hours * 360 + finalTiming.Minutes * 60 + finalTiming.Seconds;

            var resultExtension = new Extension();
            resultExtension.Add("https://apexurldemo.com/xapi/extension/score_average", "99.99");
            resultExtension.AddSimple("expected_score_prediction", score.ToString());
            ApexSystem.CompleteSession(
                new SessionData(score, scaled, minScore, maxScore, duration, isComplete,
                    isSuccess));
        }

        private void OnLoginSuccess(LoginResponseContent info)
        {
            Debug.Log("OnLoginSuccess " + info);

            JoinSession();
        }

        private void OnLoginError(FailureResponse info)
        {
            Debug.Log("OnLoginError " + info.Message);

            _loginScreen.ShowErrorMessage(info.Message);
        }

        private void OnJoinSessionFailed(FailureResponse failureResponse)
        {
            Debug.Log("OnJoinSessionFailed " + failureResponse.Message);

            _loginScreen.ShowErrorMessage(failureResponse.Message);
        }

        private void OnJoinSessionSuccess(HttpResponseMessage httpResponseMessage)
        {
            Debug.Log("OnJoinSessionSuccess ");

            _sceneLoader.LoadNextScene();
        }
    }
}