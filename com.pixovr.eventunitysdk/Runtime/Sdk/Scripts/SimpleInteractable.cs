using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class SimpleInteractable : InteractableClass
    {
        public override void Interactive(bool state)
        {
            foreach (var item in model)
            {
                item.SetActive(state);
            }
        }

        
    }
}
