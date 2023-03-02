using System;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class WheelChockInteractable : InteractableClass
    {
        [SerializeField] private WheelChock _wheelChock;

        public event Action OnWheelChockPlaced;
        
        public bool IsGrabbing => _wheelChock.IsGrabbing;
        public ChockAreaParam ChockParameter => _wheelChock.ChockAreaParam;
        

        public override void Awake()
        {
            base.Awake();
            _wheelChock.OnWheelChockReleaseOnGround += WheelChockOnGround;
            _wheelChock.OnWheelChockReleaseOnAreaNew += WheelChockOnAreaParam;
        }

        private void OnDestroy()
        {
            _wheelChock.OnWheelChockReleaseOnGround -= WheelChockOnGround;
            _wheelChock.OnWheelChockReleaseOnAreaNew -= WheelChockOnAreaParam;
        }


        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _wheelChock.SetGrabbableStatus(state);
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

        private void WheelChockOnAreaParam(ChockAreaParam areaParam)
        {
            if (areaParam == ChockAreaParam.BACK_OF_DRIVE_WHEEL 
                || areaParam == ChockAreaParam.FRONT_OF_DRIVE_WHEEL)
            {
                IsBroken = false;
                OnWheelChockPlaced?.Invoke();
            }
            else
            {
                IsBroken = true;
                OnWheelChockPlaced?.Invoke();
            }
        }
        
        private void WheelChockOnArea(bool isChockOnCorrectArea, bool isChockNearWheel)
        {
            if (isChockNearWheel && isChockOnCorrectArea)
            {
                IsBroken = false;
                OnWheelChockPlaced?.Invoke();
            }
            else if (isChockNearWheel) 
            {
                IsBroken = true;
                // OnWheelChockPlacedIncorrect?.Invoke();
            }
            else
            {
                IsBroken = true;
                OnWheelChockPlaced?.Invoke();
            }
        }

        private void WheelChockOnGround()
        {
            IsBroken = true;
            OnWheelChockPlaced?.Invoke();
        }
    }
}