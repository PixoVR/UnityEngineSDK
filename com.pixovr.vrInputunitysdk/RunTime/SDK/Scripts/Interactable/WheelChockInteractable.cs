using System;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class WheelChockInteractable : InteractableClass
    {
        [SerializeField] private WheelChock _wheelChock;
        [SerializeField] private ItemsEnum _onCorrectPosition;
        [SerializeField] private ItemsEnum _onIncorrectPosition;

        public event Action OnWheelChockPlaced;

        public override void Awake()
        {
            base.Awake();
            _wheelChock.OnWheelChockReleaseOnArea += WheelChockOnArea;
            _wheelChock.OnWheelChockReleaseOnGround += WheelChockOnGround;
        }

        private void OnDestroy()
        {
            _wheelChock.OnWheelChockReleaseOnArea -= WheelChockOnArea;
            _wheelChock.OnWheelChockReleaseOnGround -= WheelChockOnGround;
        }

        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _wheelChock.SetInteractiveStatus(state);
        }

        public override void GenerateBreakdown(int percentBroke)
        {
            base.GenerateBreakdown(percentBroke);
            if (IsBroken)
            {
                _wheelChock.SetBrokenPosition();
            }
            else
            {
                _wheelChock.SetCorrectPosition();
            }
        }

        public override void RepairElement()
        {
            IsBroken = false;
            isInspected = true;
            _wheelChock.SetCorrectPosition();
        }

        private void WheelChockOnArea(bool isChockOnCorrectArea)
        {
                //TODO  
                // please let this comment stay now
                // we don't need event from wheelChocks separately
                //in this module
                //we interested in state of two wheelChocks  
            if (isChockOnCorrectArea) 
            {
                // EventBetter.Raise(new TriggeredItemEvent()
                // {
                //     item = _onCorrectPosition
                // });
                IsBroken = false;
                OnWheelChockPlaced?.Invoke();
            }
            else
            {
                // EventBetter.Raise(new TriggeredItemEvent()
                // {
                //     item = _onIncorrectPosition
                // });
                IsBroken = true;
                OnWheelChockPlaced?.Invoke();
                
            }
        }

        private void WheelChockOnGround()
        {
            // EventBetter.Raise(new TriggeredItemEvent()
            // {
            //     item = _onIncorrectPosition
            // });
            IsBroken = true;
            OnWheelChockPlaced?.Invoke();
        }
    }
}