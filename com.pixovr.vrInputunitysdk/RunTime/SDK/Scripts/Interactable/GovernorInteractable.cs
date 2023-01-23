using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class GovernorInteractable : InteractableClass
    {
        [SerializeField] private ObjectAxisRotator _airNeedle;
        [SerializeField] private float _airNeedleCorrect;
        [SerializeField] private float _airNeedleBroken;
        
        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                if (IsBroken)
                {
                    _airNeedle.SetValue(_airNeedleBroken);
                }
                else
                {
                
                    _airNeedle.SetValue(_airNeedleCorrect);
                }
            }
            else
            {
                _airNeedle.SetValue(0f);
            }
        }
        
    }
}
