using System;
using System.Collections;
using UnityEngine;

namespace PixoVR.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioService : MonoBehaviour
    {
        [SerializeField]
        protected AudioSource audiosource;
        [SerializeField]
        private AudioSource audiosourceFx;
        [SerializeField]
        private VoiceOverData voices;
        [SerializeField]
        private VoiceOverData soundsFx;
        private int debug;
        private float delayRepeat = 20;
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
            audiosourceFx.clip = soundsFx.GetVoiceOverByID(name);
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
            PlayRepeatable(voices.GetVoiceOverByID(voiceOver),action);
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
            int _debug = 0;
            while (true)
            {
                _debug++;
                Debug.Log(_debug);
                while (audiosource.isPlaying)
                    yield return null;
                if (_debug == 1)
                {
                    action?.Invoke();
                }
                yield return new WaitForSeconds(delayRepeat);
                Debug.Log("repeat " + debug);
 
            }
        }
    }
}
