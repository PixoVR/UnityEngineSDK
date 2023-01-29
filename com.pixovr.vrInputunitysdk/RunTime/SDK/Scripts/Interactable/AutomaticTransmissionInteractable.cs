using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.InteractableObjects.AutomaticTransmission;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class AutomaticTransmissionInteractable : InteractableClass
    {
        [SerializeField] private AutomaticTransmissionHandler _automaticTransmissionHandler; 
        [SerializeField] private string _clipFX;
        [SerializeField] private ItemsEnum gearShifterAutomaticDrive;
        [SerializeField] private ItemsEnum gearShifterAutomaticReverse;
        [SerializeField] private ItemsEnum gearShifterAutomaticParking;
        [SerializeField] private ItemsEnum gearShifterAutomaticNeutral;
        
        private AudioService _audioService;
        
        public override void Awake()
        {
            base.Awake();
            _automaticTransmissionHandler.OnRelease += TransmissionHandlerStateChanged;
        }
        
        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }
        
        private void OnDestroy()
        {
            _automaticTransmissionHandler.OnRelease -= TransmissionHandlerStateChanged;
        }
        
        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _automaticTransmissionHandler.SetInteractionStatus(state);
        }
        
        private void TransmissionHandlerStateChanged()
        {
            switch (_automaticTransmissionHandler.State)
            {
                case AutomaticTransmissionState.Drive:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterAutomaticDrive
                    });
                    
                    _audioService.PlayFX(_clipFX);
                    break;                
                case AutomaticTransmissionState.Reverse:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterAutomaticReverse
                    });
                    
                    _audioService.PlayFX(_clipFX);
                    break;
                case AutomaticTransmissionState.Neutral:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterAutomaticNeutral
                    });
                    
                    _audioService.PlayFX(_clipFX);
                    break;
                default:
                    break;
            }
        }

        public override void TurnOnOffState(bool turnOn)
        {
            foreach (var model in correctModels)
            {
                model.SetActive(turnOn);
            }
        }
    }
}
