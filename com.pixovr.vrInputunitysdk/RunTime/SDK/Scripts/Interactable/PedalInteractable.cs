using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PedalInteractable : InteractableClass
    {
        public Pedal _pedal;
      
        public void Awake()
        {
            _pedal.PedalSelected += PedalOnPedalSelected;
        }

        public void OnDestroy()
        {
            _pedal.PedalSelected -= PedalOnPedalSelected;
        }

        private void PedalOnPedalSelected()
        {
            Execute();
        }
    }
}
