using JetBrains.Annotations;
using UnityEngine;

namespace PixoVR.Audio
{
    [System.Serializable]
    public class VoiceOverInfo
    {
        public string id;
        public AudioClip voiceOver;
        public string voiceOverText;
        public bool isGuided = true;
        public bool UseSpatialSoundSettings;
        [CanBeNull] public SpatialSoundSettings spatialSoundSettings;
    }
}