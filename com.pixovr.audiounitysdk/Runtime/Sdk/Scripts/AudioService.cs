using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioService : MonoBehaviour
    {
        [SerializeField]
        protected AudioSource audiosource;
        [SerializeField]
        AudioSource audiosourceFx;
        [SerializeField]
        VoiceFxData sounds;

        float delayRepeat = 20;
        float isRepeat;
        AudioClip _lastclip;
        private void Awake()
        {
            Setup();
        }
        public void Setup()
        {
            transform.SetParent(Camera.main.transform, false);
            if (audiosource == null)
            {
                audiosource = GetComponent<AudioSource>();
            }
        }
        public void StopVoiceFX()
        {
            audiosourceFx.Stop();
        }    
            public void PlayVoiceFX(string name)
        {
            audiosourceFx.Stop();
            audiosourceFx.clip = sounds.GetVoiceOverByID(name);
            audiosourceFx.Play();
        }
        public void PlayVoice(AudioClip clip)
        {
            audiosource.Stop();
            audiosource.clip = clip;
            audiosource.Play();
        }

        public void PlayRepeatable(string voiceOver, Action  action)
        {
            PlayRepeatable(sounds.GetVoiceOverByID(voiceOver),action);
        }

        public void PlayRepeatable(AudioClip clip,  Action  action)
        {
            isRepeat = 0;
            audiosource.Stop();
            if (clip == null)
            {
                Debug.Log("Now Audio File");
                action?.Invoke();
                return;
            }
            audiosource.clip = clip;
            audiosource.Play();
            StartCoroutine(WaitUntilRepeatableClipIsOver(action));
        }

        public void StopRepeatable()
        {
            isRepeat = 9999;
        }

        private IEnumerator WaitUntilRepeatableClipIsOver(Action action)
        {

            while (audiosource.isPlaying)
                yield return null;
            //yield return new WaitForSeconds(delayRepeat);
            isRepeat = delayRepeat;
            action?.Invoke();
        }
        // void Update()
        // {
        //     isRepeat -= Time.deltaTime;
        //     if (isRepeat < 0)
        //     {
        //         isRepeat = 9999;
        //         // PlayRepeatable(null);
        //     }
        // }
    }
}
