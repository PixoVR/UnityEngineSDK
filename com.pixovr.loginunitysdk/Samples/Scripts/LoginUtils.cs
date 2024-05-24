using System;
using UnityEngine;

namespace PixoVR.Login.Samples
{
    public class LoginUtils
    {
        private static string HUB_APP_PACKAGE = "com.PixoVR.PixoHub";

        public static bool CheckHubInstalled()
        {
            AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject ca = up.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject packageManager = ca.Call<AndroidJavaObject>("getPackageManager");

            AndroidJavaObject launchIntent = null;
            try
            {
                launchIntent = packageManager.Call<AndroidJavaObject>("getLaunchIntentForPackage", HUB_APP_PACKAGE);
            }
            catch (Exception ex)
            {
                return false;
            }
            
            Debug.Log($"HUB_APP: Hub App installed: {launchIntent != null}");

            return launchIntent != null;
        }
    }
}