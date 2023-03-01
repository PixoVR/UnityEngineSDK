using System;
using JetBrains.Annotations;
using UnityEngine;

namespace PixoVR.Audio
{
    [Serializable]
    public class SpatialSoundSettings
    {
        public float minDistance;
        public float maxDistance;
        public AudioRolloffMode audioRolloffMode;
    }
}