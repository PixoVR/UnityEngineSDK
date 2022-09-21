using PixoVR.Apex;
using PixoVR.Apex.XAPI;
using PixoVR.Core;
using PixoVR.Login;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace PixoVR.Login.Samples
{
    public class LoginController : MonoBehaviour
    {
        [SerializeField] private LoginScreen loginscreen;
        private long timeDuration;
        [SerializeField] private UnityEvent onSuccess;

        [ContextMenu("Debug Complete Session")]
        private void DebugCompleteSession()
        {
            CompleteSession(95, 0, 100, true, true);
        }

        void Start()
        {
            loginscreen.loginButton.onClick.AddListener(OnLogin);
        }

        private void Awake()
        {
            ServiceLocator.Register(this);
        }

        private void OnDestroy()
        {
            loginscreen.loginButton.onClick.RemoveListener(OnLogin);
            ServiceLocator.Unregister(this);
        }

        private void OnLogin()
        {
            ApexSystem.Instance.OnLoginSuccess.AddListener(OnLoginSuccess);
            ApexSystem.Instance.OnLoginFailed.AddListener(OnLoginError);
            ApexSystem.Login(loginscreen.login.text, loginscreen.pass.text);
        }

        private void OnLoginSuccess(LoginResponseContent info)
        {
            Debug.Log("OnLoginSuccess");
            PlayerPrefs.SetString("login", loginscreen.login.text);
            PlayerPrefs.SetString("pass", loginscreen.pass.text);
            JoinSession();
            onSuccess?.Invoke();
        }

        private void OnLoginError(FailureResponse info)
        {
            Debug.Log("OnLoginError");
            loginscreen.warning.SetActive(true);
        }

        public void JoinSession()
        {
            timeDuration = System.DateTime.Now.ToFileTime();
            Extension contextExtension = new Extension();
            //contextExtension.Add(new Uri("https://apexurldemo.com/xapi/extension/extra_context_extension"), "This is a test!");
            //contextExtension.Add("https://apexurldemo.com/xapi/extension/extra_context_extension", "This is a test!");
            contextExtension.AddSimple("TimeJoined", DateTime.Now.ToString());
            ApexSystem.JoinSession(); // contextExtension: contextExtension);
        }

        public void CompleteSession(float score, float minScore, float maxScore, bool isComplete, bool isSuccess)
        {
            float raw = score;
            float scaled = 100;

            TimeSpan finalTiming = DateTime.Now - DateTime.FromFileTime(timeDuration);
            int duration = finalTiming.Hours * 360 + finalTiming.Minutes * 60 + finalTiming.Seconds;

            Extension resultExtension = new Extension();
            resultExtension.Add("https://apexurldemo.com/xapi/extension/score_average", "99.99");
            resultExtension.AddSimple("expected_score_prediction", score.ToString());
            ApexSystem.CompleteSession(
                new SessionData(raw, scaled, minScore, maxScore, duration, isComplete,
                    isSuccess)); //, resultExtension: resultExtension);
        }
    }
}