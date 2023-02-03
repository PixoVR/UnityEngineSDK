using System;
using _Project.Scripts.InteractableObjects.Truck.WheelChocks;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class WheelChockInteractable : InteractableClass
    {
        [SerializeField] private WheelChock _wheelChock;
        [SerializeField] private WheelChockArea _correctArea;
        [SerializeField] private WheelChockArea _brokenArea;

        public event Action OnWheelChockPlaced;
        public event Action OnWheelChockPlacedIncorrect;

        public bool IsGrabbing => _wheelChock.IsGrabbing;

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
            _wheelChock.SetGrabbableStatus(state);
        }

        public override void GenerateBreakdown(int percentBroke)
        {
            base.GenerateBreakdown(percentBroke);
            if (IsBroken)
            {
                _brokenArea.SetWheelChock(_wheelChock);
            }
            else
            {
                _correctArea.SetWheelChock(_wheelChock);
            }
        }

        public override void RepairElement()
        {
            IsBroken = false;
            isInspected = true;
            _correctArea.SetWheelChock(_wheelChock);            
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
                OnWheelChockPlacedIncorrect?.Invoke();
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