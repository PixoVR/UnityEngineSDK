using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public class SimpleInteractable : InteractableClass
    {
        [ContextMenu("light ON")]
        private void lightOn()
        {
            Interactive(true);
        }

        [ContextMenu("light OFF")]
        private void lightOFF()
        {
            Interactive(false);
        }

        private void Awake()
        {
            if (correctModels.Length < 2)
            {
                Debug.LogError("simple one model", this);
            }

            Interactive(false);
        }

        public override void Interactive(bool state)
        {
            if (state)
            {
                if (IsBroken)
                    correctModels[1].SetActive(state);
                else
                {
                    correctModels[0].SetActive(state);
                }
            }
            else
            {
                foreach (var item in correctModels)
                {
                    item.SetActive(false);
                }
            }
        }
    }
}