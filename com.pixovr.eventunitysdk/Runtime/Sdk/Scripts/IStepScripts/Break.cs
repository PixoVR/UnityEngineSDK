using System;
using UnityEngine;

namespace PixoVR.Event
{
    [Serializable]
    public class Break<TBreakType> where TBreakType : Enum
    {
        [SerializeField] private TBreakType brakeType;

        public TBreakType BrakeType { get; set; }

        public int percentChance;
        
        public bool IsActive { get; set; }
    }
}