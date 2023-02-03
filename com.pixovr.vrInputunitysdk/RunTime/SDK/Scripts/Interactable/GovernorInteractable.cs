using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class GovernorInteractable : InteractableClass
    {
        [SerializeField] private ObjectAxisRotator _primaryAirNeedle;
        [SerializeField] private ObjectAxisRotator _secondaryAirNeedle;
        [SerializeField] private float _airNeedleCorrect;
        [SerializeField] private float _airNeedleBroken;

        private const int SECONDARY_PSI_DIFFERENCE = 5;

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                if (IsBroken)
                {
                    _primaryAirNeedle.MaxAnimationTime = 120;
                    _secondaryAirNeedle.MaxAnimationTime = 120;

                    _primaryAirNeedle.SetValue(_airNeedleBroken);
                    _secondaryAirNeedle.SetValue(_airNeedleBroken - SECONDARY_PSI_DIFFERENCE);
                }
                else
                {
                    _primaryAirNeedle.MaxAnimationTime = 60;
                    _secondaryAirNeedle.MaxAnimationTime = 60;

                    _primaryAirNeedle.SetValue(_airNeedleCorrect);
                    _secondaryAirNeedle.SetValue(_airNeedleCorrect - SECONDARY_PSI_DIFFERENCE);
                }
            }

            else
            {
                _primaryAirNeedle.MaxAnimationTime = 1;
                _secondaryAirNeedle.MaxAnimationTime = 1;
            }
        } 
    }
}
