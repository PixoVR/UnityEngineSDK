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
        [SerializeField] private ItemsEnum _wheelChocksRemoved;
        
        public override void Awake()
        {
            base.Awake();
            _wheelChock1.OnWheelChockPlaced += CheckStatus;
            _wheelChock2.OnWheelChockPlaced += CheckStatus;
            _wheelChock2.OnWheelChockPlacedIncorrect += CheckStatusIncorrect;
            _wheelChock1.OnWheelChockPlacedIncorrect += CheckStatusIncorrect;
        }
        
        private void OnDestroy()
        {
            _wheelChock1.OnWheelChockPlaced -= CheckStatus;
            _wheelChock2.OnWheelChockPlaced -= CheckStatus;
            _wheelChock2.OnWheelChockPlacedIncorrect -= CheckStatusIncorrect;
            _wheelChock1.OnWheelChockPlacedIncorrect -= CheckStatusIncorrect;
        }
        
        public override void TurnOnOffState(bool turnOn)
        {
            if (turnOn) 
                CheckStatus();
        }

        private void CheckStatus()
        {
            if(_wheelChock1.IsGrabbing || _wheelChock2.IsGrabbing)
                return;
            
            if (!_wheelChock1.IsBroken && !_wheelChock2.IsBroken)
            {
                StartCoroutine(TriggerEventOfStatus(_wheelChocksCorrect));
            }
            else if (_wheelChock1.IsBroken && _wheelChock2.IsBroken)
            {
                StartCoroutine(TriggerEventOfStatus(_wheelChocksRemoved));
            }            
        }        
        
        private void CheckStatusIncorrect()
        {
            StartCoroutine(TriggerEventOfStatus(_wheelChocksIncorrect));
        }

        private IEnumerator TriggerEventOfStatus(ItemsEnum status)
        {
            yield return new WaitForSeconds(0.1f);
            WheelChocksOnArea(status);
        }

        private void WheelChocksOnArea(ItemsEnum status)
        {
            
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = status
            });
        }
    }
}
