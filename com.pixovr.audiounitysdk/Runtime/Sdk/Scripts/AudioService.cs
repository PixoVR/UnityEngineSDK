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
        private readonly List<int> _playingFxIDs = new List<int>();

        public RepeatableAudio LastPlayedRepeatableAudio { get; private set; }

        private const float _soundRepeatDelay = 30;

        private Coroutine _playRepeatableCoroutine;

        public event Action RepeatableAudioStopped;

        private Hellmade.Sound.Audio _lastStartedVO;

        public void InitCurrentVoiceOverdata(VoiceOverData voData)
        {
            voices = voData;
        }

        public VoiceOverInfo GetOverOverData(string voiceOverName)
        {
            var voiceOverData = voices.GetDataVO(voiceOverName);

            if (voiceOverData == null)
            {
                Debug.LogError("Voice over data is not exist");
            }

            return voiceOverData;
        }

        public void PlayFX(string fxName)
        {
            if (fxName == string.Empty) return;

            var clip = soundsFx.GetAudioClipVO(fxName);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + fxName);
                return;
            }

            var soundId = EazySoundManager.PlaySound(clip);

            _playingFxIDs.Add(soundId);
        }

        public void PlayFX(AudioClip clip)
        {
            if (clip == null)
            {
                Debug.LogError("audio clip not found ");
            }

            var soundId = EazySoundManager.PlaySound(clip);
            _playingFxIDs.Add(soundId);
        }

        public void PlayOnlyOneFX(string fxName)
        {
            if (fxName == string.Empty) return;

            StopAllFx();
            _playingFxIDs.Clear();
            var clip = soundsFx.GetAudioClipVO(fxName);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + fxName);
                return;
            }

            var soundId = EazySoundManager.PlaySound(clip);
            _playingFxIDs.Add(soundId);
        }

        public void StopPlaying()
        {
            _playingFxIDs.Clear();

            StopAllFx();
        }

        public void PlayOnlyOneFX(AudioClip clip)
        {
            _playingFxIDs.Clear();

            StopAllFx();

            var soundId = EazySoundManager.PlaySound(clip);
            _playingFxIDs.Add(soundId);
        }

        public void PlayVoice(string voiceOver)
        {
            if (voiceOver == string.Empty) return;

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
            var soundId = PlayMusicWithParams(clip);

            _lastStartedVO = EazySoundManager.GetAudio(soundId);

            _playingAudiosIDs.Add(soundId);
        }

        public void PlayRepeatable(string voiceOverName)
        {
            if (voiceOverName == string.Empty) return;

            if (LastPlayedRepeatableAudio != null)
            {
                if (LastPlayedRepeatableAudio.Name == voiceOverName)
                {
                    return;
                }
            }

            var voiceOverAudioClip = voices.GetAudioClipVO(voiceOverName);

            StopRepeatable();
            PlayRepeatable(voiceOverAudioClip, voiceOverName);
        }

        public void UpdateLastRepeatable(string voiceOverName)
        {
            if (voiceOverName == string.Empty) return;

            var voiceOverAudioClip = voices.GetAudioClipVO(voiceOverName);
            var soundId = EazySoundManager.PlayMusic(voiceOverAudioClip, 0.001f, false, false, 0f, 0f);
            var audio = EazySoundManager.GetAudio(soundId);

            LastPlayedRepeatableAudio = new RepeatableAudio()
            {
                Name = voiceOverName,
                Volume = 1f,
                Audio = audio
            };
        }

        public void PlayRepeatable(AudioClip clip, string voiceOverName)
        {
            if (clip == null)
            {
                Debug.Log("No Audio File");
                RepeatableAudioStopped?.Invoke();
                return;
            }

            LastPlayedRepeatableAudio = new RepeatableAudio()
            {
                Name = voiceOverName,
                Volume = 1f
            };

            var soundId = PlayMusicWithParams(clip);

            LastPlayedRepeatableAudio.Audio = EazySoundManager.GetAudio(soundId);

            LastPlayedRepeatableAudio.Audio.AudioStopped += OnRepeatableAudioStopped;
        }

        private void OnRepeatableAudioStopped(Hellmade.Sound.Audio audio)
        {
            RepeatableAudioStopped?.Invoke();
            LastPlayedRepeatableAudio.Audio.AudioStopped -= OnRepeatableAudioStopped;

            _playRepeatableCoroutine = StartCoroutine(PlayRepeatableCoroutine());
        }

        public void PlayLastRepeatable()
        {
            if (_lastStartedVO != null && _lastStartedVO.IsPlaying)
            {
                _lastStartedVO.Stop();
            }

            LastPlayedRepeatableAudio.Audio.Play();
            LastPlayedRepeatableAudio.Audio.SetVolume(LastPlayedRepeatableAudio.Volume);

            LastPlayedRepeatableAudio.Audio.AudioStopped += OnRepeatableAudioStopped;
        }

        public void StopRepeatable()
        {
            if (LastPlayedRepeatableAudio == null)
            {
                Debug.LogWarning("Repeatable sound is not exist");
                return;
            }

            LastPlayedRepeatableAudio.Audio.Stop();

            if (_playRepeatableCoroutine != null)
            {
                StopCoroutine(_playRepeatableCoroutine);
            }

            LastPlayedRepeatableAudio.Audio.AudioStopped -= OnRepeatableAudioStopped;
            LastPlayedRepeatableAudio = null;
        }

        public void StopRepeatableTemporarily()
        {
            if (LastPlayedRepeatableAudio == null)
            {
                Debug.LogWarning("Repeatable sound is not exist");
                return;
            }

            LastPlayedRepeatableAudio.Audio.Stop();

            if (_playRepeatableCoroutine != null)
            {
                StopCoroutine(_playRepeatableCoroutine);
            }

            LastPlayedRepeatableAudio.Audio.AudioStopped -= OnRepeatableAudioStopped;
            RepeatableAudioStopped?.Invoke();
        }

        public void StopAllVoiceOvers()
        {
            EazySoundManager.StopAllMusic();

            _playingAudiosIDs.Clear();
        }

        public void StopAllFx()
        {
            EazySoundManager.StopAllSounds();

            _playingFxIDs.Clear();
        }

        public void SetRepeatableSoundVolume(float volume)
        {
            LastPlayedRepeatableAudio.Volume = volume;

            LastPlayedRepeatableAudio.Audio.SetVolume(LastPlayedRepeatableAudio.Volume, 0, 0);
        }

        private IEnumerator PlayRepeatableCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(_soundRepeatDelay);

                if (_lastStartedVO is { IsPlaying: true })
                {
                    if (_playRepeatableCoroutine != null)
                    {
                        StopCoroutine(_playRepeatableCoroutine);
                        _playRepeatableCoroutine = StartCoroutine(PlayRepeatableCoroutine());
                    }
                }
                else
                {
                    _lastStartedVO = null;
                }

                LastPlayedRepeatableAudio.Audio.Play();
            }
        }

        private int PlayMusicWithParams(AudioClip clip)
        {
            return EazySoundManager.PlayMusic(clip, 1f, false, false, 0f, 0f);
        }
    }

    public class RepeatableAudio
    {
        public string Name { get; set; }
        public float Volume { get; set; }
        public Hellmade.Sound.Audio Audio { get; set; }
    }
}