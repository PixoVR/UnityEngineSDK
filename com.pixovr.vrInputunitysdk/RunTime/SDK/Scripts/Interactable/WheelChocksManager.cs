using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class WheelChocksManager : InteractableClass
    {
        [SerializeField] private WheelChockInteractable _wheelChock1;
        [SerializeField] private WheelChockInteractable _wheelChock2
            ;

        [SerializeField] private ItemsEnum _wheelChocksCorrect;
        [SerializeField] private ItemsEnum _wheelChocksIncorrect;
        
        private void Awake()
        {
            _wheelChock1.OnWheelChockPlaced += CheckStatus;
            _wheelChock2.OnWheelChockPlaced += CheckStatus;
        }
        
        private void OnDestroy()
        {
            _wheelChock1.OnWheelChockPlaced -= CheckStatus;
            _wheelChock2.OnWheelChockPlaced -= CheckStatus;
        }
        
        public override void TurnOnOffState(bool turnOn)
        {
            if (turnOn)
            {
                if (!_wheelChock1.IsBroken && !_wheelChock2.IsBroken)
                {
                    StartCoroutine(TriggerEventOfStatus());
                }
                else if (_wheelChock1.IsBroken || _wheelChock2.IsBroken)
                {
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = _wheelChocksIncorrect
                    });
                }
            }
        }

        private void CheckStatus()
        {
            if (!_wheelChock1.IsBroken && !_wheelChock2.IsBroken)
            {
                StartCoroutine(TriggerEventOfStatus());
            }
        }

        private IEnumerator TriggerEventOfStatus()
        {
            yield return new WaitForSeconds(0.2f);
            WheelChocksOnArea();
        }

        private void WheelChocksOnArea()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _wheelChocksCorrect
            });
        }
    }
}
