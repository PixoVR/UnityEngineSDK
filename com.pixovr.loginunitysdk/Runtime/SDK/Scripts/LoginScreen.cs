using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
namespace PixoVR.Login
{
    public class LoginScreen : MonoBehaviour
    {
        [SerializeField] public TMP_InputField login;
        [SerializeField] public TMP_InputField pass;
        [SerializeField] public Toggle passIsCrypted;
        [SerializeField] public Toggle exit;
        [SerializeField] public GameObject warning;
        [SerializeField] public Button loginButton;

        public void Awake()
        {
            warning.SetActive(false);
            passIsCrypted.onValueChanged.AddListener(delegate
            {
                RestoreLastLogin(passIsCrypted.isOn);
            });
            int restorePass = PlayerPrefs.GetInt("saveLogin", 0);
            if (restorePass == 1)
            {
                passIsCrypted.isOn = true;
                login.text = PlayerPrefs.GetString("login", "");
                pass.text = PlayerPrefs.GetString("pass", "");
            }
        }
        public void HideWarning()
        {
            warning.SetActive(false);

        }
        public void OnLoginFail()
        {
            warning.SetActive(true);
        }
        public void RestoreLastLogin(bool state)
        {

            PlayerPrefs.SetInt("saveLogin", (state) ? 1 : 0);
            if (!state)
            {
                PlayerPrefs.SetString("login", "");
                PlayerPrefs.SetString("pass", "");
            }
        }
    }
}