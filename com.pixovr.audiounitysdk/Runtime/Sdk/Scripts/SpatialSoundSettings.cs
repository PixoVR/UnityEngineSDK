using System;
using JetBrains.Annotations;
using UnityEngine;

namespace PixoVR.Audio
{
    [Serializable]
    public class SpatialSoundSettings
    {
        public float maxDistance;
        public AudioRolloffMode audioRolloffMode;
        [CanBeNull] public AnimationCurve curve;
    }
}