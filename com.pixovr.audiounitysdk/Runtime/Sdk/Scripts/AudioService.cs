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
        VoiceOverData voices;
        [SerializeField]
        VoiceOverData sounds;
        int debug;
        float delayRepeat = 20;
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
            StopRepeatable();
            audiosource.Stop();
            audiosource.clip = clip;
            audiosource.Play();
        }

        public void PlayRepeatable(string voiceOver, Action  action)
        {
            StopRepeatable();
            PlayRepeatable(sounds.GetVoiceOverByID(voiceOver),action);
        }

        public void PlayRepeatable(AudioClip clip,  Action  action)
        {
            audiosource.Stop();
            if (clip == null)
            {
                Debug.Log("No Audio File");
                action?.Invoke();
                return;
            }
            audiosource.clip = clip;
            audiosource.Play();
            StartCoroutine(WaitUntilRepeatableClipIsOver(action));
        }
        public void StopRepeatable()
        {
            StopCoroutine(WaitUntilRepeatableClipIsOver(null));
        }
        private IEnumerator WaitUntilRepeatableClipIsOver(Action action)
        {
            while (true)
            {
                debug++;
                Debug.Log(debug);
                while (audiosource.isPlaying)
                    yield return null;
                yield return new WaitForSeconds(delayRepeat);
                Debug.Log("repeat " + debug);
                action?.Invoke();
            }
        }
    }
}
