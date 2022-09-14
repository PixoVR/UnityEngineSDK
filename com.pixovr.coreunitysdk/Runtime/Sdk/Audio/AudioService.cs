using Hellmade.Sound;
using System;
using System.Collections;
using UnityEngine;

namespace PixoVR.Audio
{
    public class AudioService : MonoBehaviour
    {
        [SerializeField]
        private VoiceOverData voices;

        [SerializeField]
        private VoiceOverData soundsFx;

        private float _soundRepeatDelay = 20;

        public void PlayVoiceFX(string name)
        {
            EazySoundManager.PlaySound(soundsFx.GetVoiceOverByID(name));
        }

        public void PlayVoice(AudioClip clip)
        {
            EazySoundManager.PlaySound(clip);
        }

        public void PlayRepeatable(string voiceOver, Action action)
        {
            PlayRepeatable(voices.GetVoiceOverByID(voiceOver), action);
        }

        public void PlayRepeatable(AudioClip clip, Action action)
        {
            EazySoundManager.StopAll();

            var id = EazySoundManager.PlaySound(clip);

            var audio = EazySoundManager.GetAudio(id);

            audio.Play();

            audio.OnSoundStopped += Audio_OnSoundStopped;
        }

        private void Audio_OnSoundStopped(Hellmade.Sound.Audio audio)
        {
            audio.OnSoundStopped -= Audio_OnSoundStopped;
        }

        public void StopRepeatable()
        {
            
        }
    }
}
