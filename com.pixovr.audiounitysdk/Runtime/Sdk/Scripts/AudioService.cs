using Hellmade.Sound;
using System;
using System.Collections;
using UnityEngine;

namespace PixoVR.Audio
{
    /// <summary>
    /// Main logic for playing fxs and voice overs
    /// </summary>
    public class AudioService : MonoBehaviour
    {
        [SerializeField] private VoiceOverData voices;
        [SerializeField] private VoiceOverData soundsFx;
        [SerializeField] private SpatialSoundSettings defaultSpatialSoundSettings;

        public RepeatableAudio LastPlayedRepeatableAudio { get; private set; }
        public RepeatableAudio PlayOnceAudio { get; private set; }

        private const float _soundRepeatDelay = 30;
        private const float _mutedVolume = 0.001f;
        private bool _isSoundMuted = false;

        private Coroutine _playRepeatableCoroutine;

        public event Action RepeatableAudioStopped;
        public event Action<string> OnceTimeAudioStopped;

        private Hellmade.Sound.Audio _lastStartedVO;

        private void Start()
        {
            EazySoundManager.AudioStopped += OnAudioStopped;
        }

        private void OnDestroy()
        {
            EazySoundManager.AudioStopped -= OnAudioStopped;
        }

        /// <summary>
        /// Init current voiceover data
        /// </summary>
        /// <param name="voData"></param>
        public void InitCurrentVoiceOverdata(VoiceOverData voData)
        {
            voices = voData;
        }

        /// <summary>
        /// Get voice over data Info by name
        /// If VO data is missing from the data, it will return an error
        /// </summary>
        /// <param name="voiceOverName">id to search for a clip in the VO data </param>
        /// <returns></returns>
        public VoiceOverInfo GetOverOverData(string voiceOverName)
        {
            var voiceOverData = voices.GetDataVO(voiceOverName);

            if (voiceOverData == null)
            {
                Debug.LogError("Voice over data is not exist");
            }

            return voiceOverData;
        }

        /// <summary>
        /// If the clip is missing from the data, it will return an error
        /// </summary>
        /// <param name="fxName">id to search for a clip in the VO data </param>
        /// <returns></returns>
        public bool IsPlaying(string fxName)
        {
            var clip = soundsFx.GetAudioClipVO(fxName);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + fxName);
                return false;
            }

            var audio = EazySoundManager.GetAudio(clip);
            return audio != null ? audio.IsPlaying : false;
        }

        /// <summary>
        /// Play FX by fx name
        /// </summary>
        /// <param name="fxName">id to search for a clip in the VO data </param>
        /// <returns>Will return -1 if no clip is found in VO data</returns>
        public int PlayFX(string fxName)
        {
            var clip = soundsFx.GetAudioClipVO(fxName);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + fxName);
                return -1;
            }

            return EazySoundManager.PlaySound(clip, fxName);
        }

        /// <summary>
        /// Play FX by fx name
        /// If the clip is missing from the data, it will return an error
        /// </summary>
        /// <param name="fxName">id to search for a clip in the VO data </param>
        /// <param name="loop"></param>
        public void PlayFX(string fxName, bool loop)
        {
            var clip = soundsFx.GetAudioClipVO(fxName);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + fxName);
                return;
            }

            EazySoundManager.PlaySound(clip, fxName, loop);
        }

        /// <summary>
        /// Play FX by fx name
        /// If the clip is missing from the data, it will return an error
        /// </summary>
        /// <param name="fxName">id to search for a clip in the VO data </param>
        /// <param name="volume"></param>
        /// <param name="loop"></param>
        public void PlayFX(string fxName, float volume, bool loop)
        {
            var clip = soundsFx.GetAudioClipVO(fxName);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + fxName);
                return;
            }

            EazySoundManager.PlaySound(clip, fxName, volume, loop);
        }


        /// <summary>
        /// Play 3d FX by fx name
        /// If the clip is missing from the data, it will return an error
        /// </summary>
        /// <param name="fxName">id to search for a clip in the VO data </param>
        /// <param name="volume"></param>
        /// <param name="loop"></param>
        public int PlaySpatiallyFX(string fxName, float volume, bool loop, Transform sourceTransform)
        {
            Debug.Log($"TestAudio PlaySpatiallyFX {fxName}");
            var fxInfo = soundsFx.GetDataVO(fxName);

            if (fxInfo == null)
            {
                Debug.LogError("voice over info not found " + fxName);
                return -1;
            }

            var audioId = EazySoundManager.PlaySound(fxInfo.voiceOver, fxName, volume, loop, sourceTransform);

            var spatialSoundSettings = GetSpatialSoundSettings(fxInfo);

            if (spatialSoundSettings == null) return -1;

            ConfigureAudioSource(EazySoundManager.GetAudio(audioId), spatialSoundSettings);

            return audioId;
        }

        private void ConfigureAudioSource(Hellmade.Sound.Audio audio, SpatialSoundSettings spatialSoundSettings)
        {
            audio.RolloffMode = spatialSoundSettings.audioRolloffMode;
            audio.Max3DDistance = spatialSoundSettings.maxDistance;
            audio.Min3DDistance = spatialSoundSettings.minDistance;
            audio.SpatialBlend = 1f;
        }

        private SpatialSoundSettings GetSpatialSoundSettings(VoiceOverInfo voiceOverInfo)
        {
            if (voiceOverInfo.UseSpatialSoundSettings)
            {
                if (voiceOverInfo.spatialSoundSettings != null)
                    return voiceOverInfo.spatialSoundSettings;
                else
                {
                    Debug.LogError("Can't use SpatialSoundSettings because it is null");
                    return null;
                }
            }
            else
            {
                if (defaultSpatialSoundSettings != null)
                    return defaultSpatialSoundSettings;
                else
                {
                    Debug.LogError("defaultSpatialSoundSettings is null");
                    return null;
                }
            }
        }

        /// <summary>
        /// Set fx volume by audio id
        /// </summary>
        /// <param name="audioID"></param>
        /// <param name="volume"></param>
        public void SetSfxVolume(int audioID, float volume)
        {
            EazySoundManager.GetAudio(audioID)?.SetVolume(volume);
        }

        /// <summary>
        /// Set sfx volume
        /// If the clip is missing from the data, it will return an warning
        /// </summary>
        /// <param name="name">id to search for a clip in the VO data </param>
        /// <param name="volume"></param>
        public void SetSfxVolume(string name, float volume)
        {
            var fx = EazySoundManager.GetAudio(name);

            if (fx == null)
            {
                Debug.LogWarning("Fx not found");

                return;
            }

            fx.SetVolume(volume);
        }


        /// <summary>
        /// Set sfx pitch by audio id
        /// </summary>
        /// <param name="audioID"></param>
        /// <param name="pitch"></param>
        public void SetSfxPitch(int audioID, float pitch)
        {
            Hellmade.Sound.Audio audioInstance = EazySoundManager.GetAudio(audioID);
            if (audioInstance != null)
            {
                audioInstance.Pitch = pitch;
            }
        }

        /// <summary>
        /// Stop fx by name
        /// If the clip is missing from the data, it will return an error
        /// </summary>
        /// <param name="fxName">id to search for a clip in the VO data </param>
        public void StopFx(string fxName)
        {
            var clip = soundsFx.GetAudioClipVO(fxName);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + fxName);
                return;
            }

            var audio = EazySoundManager.GetAudio(clip);

            if (audio != null)
            {
                audio.Stop();
            }
        }

        /// <summary>
        /// Stop fx by id
        /// If the clip is missing from the data, it will return an warning
        /// </summary>
        /// <param name="fxId">id to search for a clip in the VO data </param>
        public void StopFxById(int fxId)
        {
            var audio = EazySoundManager.GetSoundAudio(fxId);

            if (audio == null)
            {
                Debug.LogWarning($"Fx id - {fxId} is not exist");

                return;
            }

            audio.Stop();
        }

        /// <summary>
        /// Play fx by name and stop the others that are playing
        /// </summary>
        /// <param name="fxName">id to search for a clip in the VO data </param>
        public void PlayOnlyOneFX(string fxName)
        {
            StopAllFx();

            var clip = soundsFx.GetAudioClipVO(fxName);

            if (clip == null)
            {
                Debug.LogError("audio clip not found " + fxName);
                return;
            }

            EazySoundManager.PlaySound(clip, fxName);
        }

        /// <summary>
        /// Stop all fxs
        /// </summary>
        public void StopPlaying()
        {
            StopAllFx();
        }

        /// <summary>
        /// Play voice over by id
        /// If the clip is missing from the data, it will return an error
        /// </summary>
        /// <param name="voiceOver">id to search for a clip in the VO data </param>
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

        /// <summary>
        /// Play voice over audio clip
        /// </summary>
        /// <param name="clip"></param>
        public void PlayVoice(AudioClip clip)
        {
            var soundId = PlayMusicWithParams(clip);

            _lastStartedVO = EazySoundManager.GetAudio(soundId);
        }

        /// <summary>
        /// Play voice repeating it at a certain time intervals
        /// </summary>
        /// <param name="voiceOverName">id to search for a clip in the VO data</param>
        public void PlayRepeatable(string voiceOverName)
        {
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

        /// <summary>
        /// Play once time by voice over name
        /// </summary>
        /// <param name="voiceOverName">id to search for a clip in the VO data</param>
        public void PlayOnceTime(string voiceOverName)
        {
            var voiceOverAudioClip = voices.GetAudioClipVO(voiceOverName);

            PlayOnceTime(voiceOverAudioClip, voiceOverName);
        }

        /// <summary>
        /// Update last repeatable
        /// Used to restore the last played audio
        /// </summary>
        /// <param name="voiceOverName">id to search for a clip in the VO data</param>
        public void UpdateLastRepeatable(string voiceOverName)
        {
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

        /// <summary>
        /// Play repeatable voice over
        /// 
        /// </summary>
        /// <param name="clip"></param>
        /// <param name="voiceOverName">id to search for a clip in the VO data </param>
        public void PlayRepeatable(AudioClip clip, string voiceOverName)
        {
            if (clip == null)
            {
                Debug.LogError("No Audio File");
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
        }

        /// <summary>
        /// Play once time audio clip
        /// </summary>
        /// <param name="clip"></param>
        /// <param name="voiceOverName">id to search for a clip in the VO data </param>
        public void PlayOnceTime(AudioClip clip, string voiceOverName)
        {
            if (clip == null)
            {
                Debug.LogError("No Audio File");
                string idVO = LastPlayedRepeatableAudio.Name;
                LastPlayedRepeatableAudio = null;
                OnceTimeAudioStopped?.Invoke(idVO);
                return;
            }

            PlayOnceAudio = new RepeatableAudio()
            {
                Name = voiceOverName,
                Volume = 1f
            };

            var soundId = PlayMusicWithParams(clip);

            PlayOnceAudio.Audio = EazySoundManager.GetAudio(soundId);
        }

        private void OnAudioStopped(Hellmade.Sound.Audio audio)
        {
            if (LastPlayedRepeatableAudio == null) return;
            if (PlayOnceAudio?.Audio == audio)
            {
                string idVO = LastPlayedRepeatableAudio.Name;
                LastPlayedRepeatableAudio = null;
                OnceTimeAudioStopped?.Invoke(idVO);
                PlayOnceAudio.Name = null;
                PlayOnceAudio = null;
                return;
            }

            if (LastPlayedRepeatableAudio.Audio != audio) return;

            RepeatableAudioStopped?.Invoke();

            if (_playRepeatableCoroutine != null)
            {
                StopCoroutine(_playRepeatableCoroutine);
            }

            _playRepeatableCoroutine = StartCoroutine(PlayRepeatableCoroutine());
        }

        /// <summary>
        /// Play last played repeatable voice over from the moment it stopped
        /// </summary>
        public void PlayLastRepeatable()
        {
            if (_lastStartedVO != null && _lastStartedVO.IsPlaying)
            {
                _lastStartedVO.Stop();
            }

            LastPlayedRepeatableAudio.Audio.Play();
            LastPlayedRepeatableAudio.Audio.SetVolume(LastPlayedRepeatableAudio.Volume);
        }


        /// <summary>
        /// Stop currently playing repeatable voice over and remove its state
        /// Used for hard manual stop without notifying of the step manager
        /// </summary>
        public void StopRepeatable()
        {
            if (LastPlayedRepeatableAudio == null) return;

            LastPlayedRepeatableAudio.Audio.Stop();

            if (_playRepeatableCoroutine != null)
            {
                StopCoroutine(_playRepeatableCoroutine);
            }

            LastPlayedRepeatableAudio = null;
            _playRepeatableCoroutine = null;
        }

        /// <summary>
        /// Pause currently playing repeatable voice over and save its state
        /// Stop currently playing repeatable and saving the moment at which the music ended without notifying of the step manager
        /// </summary>
        public void PauseRepeatable()
        {
            if (LastPlayedRepeatableAudio == null) return;

            LastPlayedRepeatableAudio.Audio.Stop();

            if (_playRepeatableCoroutine != null)
            {
                StopCoroutine(_playRepeatableCoroutine);
            }

            _playRepeatableCoroutine = null;
        }

        /// <summary>
        /// Temporarily stop currently playing repeatable voice over
        /// Stop currently playing repeatable  and saving the moment at which the music ended with notifying of the step manager
        /// </summary>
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

            RepeatableAudioStopped?.Invoke();
        }

        /// <summary>
        ///  Stop currently playing voice over
        /// </summary>
        public void StopOnceTimeTemporarily()
        {
            if (PlayOnceAudio == null)
            {
                Debug.LogWarning("PlayOnceAudio sound is not exist");
                return;
            }

            PlayOnceAudio.Audio.Stop();
            PlayOnceAudio = null;
        }

        public void CleanOnceTimeVO()
        {
            if (PlayOnceAudio == null)
            {
                Debug.LogWarning("PlayOnceAudio sound is not exist");
                return;
            }

            PlayOnceAudio = null;
        }

        /// <summary>
        /// Stop all voice overs
        /// </summary>
        public void StopAllVoiceOvers()
        {
            Debug.Log("TestAudio StopAllVoiceOvers");
            EazySoundManager.StopAllMusic();
        }

        /// <summary>
        /// Stop all fxs
        /// </summary>
        public void StopAllFx()
        {
            Debug.Log("TestAudio StopAllFx");
            EazySoundManager.StopAllSounds();
        }

        /// <summary>
        /// Set repeatable sound volume
        /// </summary>
        /// <param name="volume"></param>
        public void SetRepeatableSoundVolume(float volume)
        {
            if (volume != _mutedVolume)
            {
                _isSoundMuted = false;
            }

            LastPlayedRepeatableAudio.Volume = volume;
            if (PlayOnceAudio != null)
                PlayOnceAudio.Volume = volume;

            LastPlayedRepeatableAudio.Audio.SetVolume(LastPlayedRepeatableAudio.Volume, 0, 0);
            PlayOnceAudio?.Audio.SetVolume(PlayOnceAudio.Volume, 0, 0);
        }

        /// <summary>
        /// Mute repeatable sound volume
        /// </summary>
        public void MuteRepeatableSound()
        {
            _isSoundMuted = true;
            LastPlayedRepeatableAudio.Audio.SetVolume(_mutedVolume, 0, 0);
            PlayOnceAudio?.Audio.SetVolume(_mutedVolume, 0, 0);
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
                if (_isSoundMuted)
                {
                    MuteRepeatableSound();
                }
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