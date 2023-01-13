using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class WheelChocksManager : InteractableClass
    {
        [SerializeField] private InteractableClass wheelChock1;
        [SerializeField] private InteractableClass wheelChock2;
        
        public override void TurnOnOffState(bool turnOn)
        {
            if (turnOn)
            {
                if (wheelChock1.IsBroken && wheelChock2.IsBroken)
                {
                    
                }
            }
        }
    }
}
