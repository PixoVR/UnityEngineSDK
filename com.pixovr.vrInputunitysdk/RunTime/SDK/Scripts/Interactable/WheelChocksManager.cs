using System.Collections;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class WheelChocksManager : InteractableClass
    {
        [SerializeField] private WheelChockInteractable _wheelChock1;
        [SerializeField] private WheelChockInteractable _wheelChock2;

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
                    StartCoroutine(TriggerEventOfStatus(true));
                }
                else if (_wheelChock1.IsBroken || _wheelChock2.IsBroken)
                {
                    StartCoroutine(TriggerEventOfStatus(false));
                }
            }
        }

        private void CheckStatus()
        {
            TurnOnOffState(true);
            // if (!_wheelChock1.IsBroken && !_wheelChock2.IsBroken)
            // {
            //     StartCoroutine(TriggerEventOfStatus(true));
            // }
        }

        private IEnumerator TriggerEventOfStatus(bool goodPositions)
        {
            yield return new WaitForSeconds(0.1f);
            WheelChocksOnArea(goodPositions);
        }

        private void WheelChocksOnArea(bool goodPositions)
        {
            
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item =goodPositions ?  _wheelChocksCorrect :_wheelChocksIncorrect
            });
        }
        
    }
}
