using Hellmade.Sound;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Audio
{
    public class AudioService : MonoBehaviour
    {
        [SerializeField] private VoiceOverData voices;
        [SerializeField] private VoiceOverData soundsFx;

        private readonly List<int> _playingAudiosIDs = new List<int>();

        private Hellmade.Sound.Audio _repeatableAudio;

        private const float _soundRepeatDelay = 30;

        private string _lastVoiceName;
        private Coroutine _playRepeatableCoroutine;

        public event Action RepeatableAudioStopped;

        public void InitCurrentVoiceOverdata(VoiceOverData voData)
        {
            voices = voData;
        }

        public void PlayOnlyOneVoiceFX(string fxName)
        {
            var clip = soundsFx.GetAudioClipVO(fxName);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + fxName);

                return;
            }

            var soundId = EazySoundManager.PlaySound(clip);

            _playingAudiosIDs.Add(soundId);
        }

        public void PlayOnlyOneVoiceFX(AudioClip clip)
        {
            _playingAudiosIDs.Clear();

            StopAllSounds();

            var soundId = EazySoundManager.PlaySound(clip);

            _playingAudiosIDs.Add(soundId);
        }

        public void PlayVoice(string voiceOver)
        {
            var clip = voices.GetAudioClipVO(voiceOver);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + voiceOver);

                return;
            }

            PlayVoice(clip);
        }

        public void PlayVoice(AudioClip clip)
        {
            var soundId = MusicWithSetParams(clip);

            _playingAudiosIDs.Add(soundId);
        }
        
        public int  MusicWithSetParams(AudioClip clip)
        {
            return EazySoundManager.PlayMusic(clip,1f,false,false,0f,0f);
        }

        public void PlayRepeatable(string voiceOverName, bool isGuided = false)
        {
            if (_lastVoiceName == voiceOverName)
            {
                return;
            }

            _lastVoiceName = voiceOverName;
            StopRepeatable();
            PlayRepeatable(voices.GetAudioClipVO(voiceOverName));
        }

        public void PlayRepeatable(AudioClip clip)
        {
            if (clip == null)
            {
                Debug.Log("No Audio File");
                RepeatableAudioStopped?.Invoke();
                return;
            }

            _lastVoiceName = string.Empty;

            var soundId = MusicWithSetParams(clip);

            _repeatableAudio = EazySoundManager.GetAudio(soundId);

            _repeatableAudio.AudioStopped += OnRepeatableAudioStopped;
        }

        private void OnRepeatableAudioStopped(Hellmade.Sound.Audio audio)
        {
            RepeatableAudioStopped.Invoke();
            _repeatableAudio.AudioStopped -= OnRepeatableAudioStopped;

            _playRepeatableCoroutine = StartCoroutine(PlayRepeatableCoroutine());
        }

        public void StopRepeatable()
        {
            if (_repeatableAudio == null)
            {
                Debug.LogWarning("Repeatable sound is not exist");
                return;
            }

            _repeatableAudio.Stop();

            if (_playRepeatableCoroutine != null)
            {
                StopCoroutine(_playRepeatableCoroutine);
            }

            _repeatableAudio.AudioStopped -= OnRepeatableAudioStopped;
            _repeatableAudio = null;
        }

        public void StopAllSounds()
        {
            EazySoundManager.StopAllSounds();

            _playingAudiosIDs.Clear();
        }

        private IEnumerator PlayRepeatableCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(_soundRepeatDelay);

                _repeatableAudio.Play();
            }
        }
    }
}