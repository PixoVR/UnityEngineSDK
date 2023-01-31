using _Project.Scripts.InteractableObjects.ManualTransmission;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class ManualTransmissionInteractable : InteractableClass
    {
        [SerializeField] private ManualTransmissionHandler _manualTransmissionHandler;
        [SerializeField] private string _clipFX;
        
        [SerializeField] private ItemsEnum gearShifterManualN;
        [SerializeField] private ItemsEnum gearShifterManualR;
        [SerializeField] private ItemsEnum gearShifterManual1;
        [SerializeField] private ItemsEnum gearShifterManual2;
        [SerializeField] private ItemsEnum gearShifterManual3;
        [SerializeField] private ItemsEnum gearShifterManual4;
        [SerializeField] private ItemsEnum gearShifterManual5;
        
        private AudioService _audioService;
        
        public override void Awake()
        {
            base.Awake();
            _manualTransmissionHandler.OnRelease += TransmissionHandlerStateChanged;
        }
        
        public override void Start()
        {
            base.Start();
            _audioService = ServiceLocator.Resolve<AudioService>();
        }
        
        private void OnDestroy()
        {
            _manualTransmissionHandler.OnRelease -= TransmissionHandlerStateChanged;
        }
        
        public override void Interactive(bool state)
        {
            base.Interactive(state);
            _manualTransmissionHandler.SetInteractionStatus(state);
        }
        
        private void TransmissionHandlerStateChanged()
        {
            switch (_manualTransmissionHandler.State)
            {
                case ManualTransmissionState.Neutral:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterManualN
                    });
                    _audioService.PlayFX(_clipFX);
                    break;                
                case ManualTransmissionState.Reverse:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterManualR
                    });
                    _audioService.PlayFX(_clipFX);
                    break;
                case ManualTransmissionState.First:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterManual1
                    });
                    _audioService.PlayFX(_clipFX);
                    break;                
                case ManualTransmissionState.Second:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterManual2
                    });
                    _audioService.PlayFX(_clipFX);
                    break;                
                case ManualTransmissionState.Third:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterManual3
                    });
                    _audioService.PlayFX(_clipFX);
                    break;                
                case ManualTransmissionState.Fours:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterManual4
                    });
                    _audioService.PlayFX(_clipFX);
                    break;                
                case ManualTransmissionState.Fives:
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = gearShifterManual5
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
