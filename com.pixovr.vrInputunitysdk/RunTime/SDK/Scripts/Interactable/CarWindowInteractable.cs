using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class CarWindowInteractable : InteractableClass
    {
        public override void Interactive(bool state)
        {
            IsActive = state;
            foreach (var model in correctModels)
            {
                model.SetActive(state);
            }
            foreach (var model in brokenModels)
            {
                model.SetActive(!state);
            }
        }
    }
}
