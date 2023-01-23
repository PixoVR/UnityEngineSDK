using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PixoVR.Vrinput
{
    public class WheelChockInteractable : InteractableClass
    {
        [SerializeField] private WheelChock _wheelChock;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private string _clipWheelChock;
        [SerializeField] private ItemsEnum _onCorrectPosition;
        [SerializeField] private ItemsEnum _onIncorrectPosition;

        public event Action OnWheelChockPlaced;

        private void Awake()
        {
            _wheelChock.OnWheelChockReleaseOnArea += WheelChockOnArea;
            _wheelChock.OnWheelChockReleaseOnGround += WheelChockOnGround;
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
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
            IsBroken = Random.Range(0, 100) >= percentBroke;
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
            if (isChockOnCorrectArea)
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = _onCorrectPosition
                });
                IsBroken = false;
                OnWheelChockPlaced?.Invoke();
            }
            else
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = _onIncorrectPosition
                });
                IsBroken = true;
                OnWheelChockPlaced?.Invoke();
                
            }

            _audioService.PlayFX(_clipWheelChock);
        }

        private void WheelChockOnGround()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _onIncorrectPosition
            });
            IsBroken = true;
            OnWheelChockPlaced?.Invoke();
        }
    }
}