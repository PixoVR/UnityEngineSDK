using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class WaiterInteractable : InteractableClass
    {

        [SerializeField] private float _timeForWaite = 300;

        public override void TurnOnOffState(bool turnOn)
        {
            if (turnOn)
            {
                StartCoroutine(InvokeEvent());
            }
        }


        IEnumerator InvokeEvent()
        {
            yield return new WaitForSeconds(_timeForWaite);
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
        }
    }
}
