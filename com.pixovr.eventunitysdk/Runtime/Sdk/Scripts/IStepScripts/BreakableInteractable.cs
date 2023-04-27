using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixoVR.Event
{
    public class BreakableInteractable<TBreakType> : InteractableClass where TBreakType : Enum
    {
        [SerializeField] private List<Break<TBreakType>> _breaks;

        private void Start()
        {
            GenerateBreakdown(0);
        }

        protected List<Break<TBreakType>> Breaks
        {
            get => _breaks;
            set => _breaks = value;
        }

        public override void GenerateBreakdown(int percentage)
        {
            base.GenerateBreakdown(percentage);
            
            var isBrokenRandom = UnityEngine.Random.Range(0, 100);
            
            IsBroken = percentage >= isBrokenRandom;

            if (IsBroken)
            {
                foreach (var breakItem in Breaks)
                {
                    var random = UnityEngine.Random.Range(0, 100);

                    breakItem.IsActive = breakItem.percentChance >= random;
                }
            }
        }

        protected bool IsBreakdownExist(TBreakType breakType)
        {
            var breaks = Breaks.SingleOrDefault(x =>
                EqualityComparer<TBreakType>.Default.Equals(x.BrakeType, breakType));

            if (breaks == null) return false;

            if (!breaks.IsActive) return false;

            return true;
        }
    }
}