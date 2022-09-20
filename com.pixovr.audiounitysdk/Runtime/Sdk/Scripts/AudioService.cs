using System;
using System.Collections;
using UnityEngine;

namespace PixoVR.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioService : MonoBehaviour
    {
        [SerializeField] protected AudioSource audiosource;
        [SerializeField] private AudioSource audiosourceFx;
        [SerializeField] private VoiceOverData voices;
        [SerializeField] private VoiceOverData soundsFx;
        private int debug;
        private float delayRepeat = 20;

        private void Awake()
        {
            Setup();
        }

        public void InitCurrentVoiceOverdata(VoiceOverData voData)
        {
            voices = voData;
        }

        private void Setup()
        {
            transform.SetParent(Camera.main.transform, true);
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
            if (name.Trim() == "")
            {
                audiosourceFx.Stop();
                return;
            }

            audiosourceFx.clip = soundsFx.GetVoiceOverByID(name);
            audiosourceFx.Play();
        }
        
        public void PlayVoiceFX(AudioClip clip)
        {
            audiosourceFx.Stop();
            audiosourceFx.clip = clip;
            audiosourceFx.Play();
        }

        public void PlayVoice(string voiceOver)
        {
            var clip = voices.GetVoiceOverByID(voiceOver);
            if (clip != null)
            {
                PlayVoice(clip);
            }
            else
            {
                Debug.LogError("audio clip not found "+voiceOver); 
                // StopRepeatable();
                // audiosource.Stop();
            }
        }

        public void PlayVoice(AudioClip clip)
        {
            StopRepeatable();
            audiosource.Stop();
            audiosource.clip = clip;
            audiosource.Play();
        }

        private string lastVoice;
        public void PlayRepeatable(string voiceOver, Action action = null)
        {
            if (lastVoice == voiceOver)
                return;
            lastVoice = voiceOver;
            StopRepeatable();
            PlayRepeatable(voices.GetVoiceOverByID(voiceOver), action);
        }

        IEnumerator WaitDublicates()
        {
            yield return new WaitForSeconds(2);
            lastVoice = "";
        }
        public void PlayRepeatable(AudioClip clip, Action action = null)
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
            while (audiosource.isPlaying)
                yield return null;
            action?.Invoke();
            while (true)
            {
                yield return new WaitForSeconds(delayRepeat);
                while (audiosource.isPlaying)
                    yield return null;
                Debug.Log("repeat " + debug);
            }
        }
    }
}