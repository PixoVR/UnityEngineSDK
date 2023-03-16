using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PanelShowInteractable : InteractableClass
    {
        [SerializeField] private GameObject panel;

        public override void Interactive(bool state)
        {
            IsActive = state;
            panel.SetActive(state);
        }
    }
}
