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
                var random = UnityEngine.Random.Range(0, 100);
                int lowerLimit = -1;
                int upperBorder = 0;

                for (var i = 0; i < Breaks.Count; i++)
                {
                    var breakItem = Breaks[i];
                    upperBorder += breakItem.percentChance;

                    breakItem.IsActive = lowerLimit < random && upperBorder >= random;
                    
                    if (breakItem.IsActive)
                    {
                        BrokenId = i;
                        return;
                    }
                    
                    lowerLimit = upperBorder;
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