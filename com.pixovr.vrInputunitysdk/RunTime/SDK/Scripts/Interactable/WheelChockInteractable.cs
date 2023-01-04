using System.Collections;
using System.Collections.Generic;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class WheelChockInteractable : InteractableClass
    {
        [SerializeField] private WheelChock _wheelChock;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private string _clipWheelChock;
        [SerializeField] private ItemsEnum _onRightPosition;
        
        private void Awake()
        {
            _wheelChock.OnWheelChockReleaseOnArea += WheelChockOnArea;
        }
        
        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }
        
        private void OnDestroy()
        {
            _wheelChock.OnWheelChockReleaseOnArea -= WheelChockOnArea;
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
        
        private void WheelChockOnArea()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _onRightPosition
            });
            
            _audioService.PlayFX(_clipWheelChock);
        }
    }
}
