using System;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class WheelChockInteractable : InteractableClass
    {
        [SerializeField] private WheelChock _wheelChock;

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