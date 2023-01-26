using _Project.Scripts.InteractableObjects.Common;
using _Project.Scripts.InteractableObjects.Keys;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class StarterKeyInteractable : InteractableClass
    {
        [SerializeField] private ItemsEnum _turnOffState;
        [SerializeField] private ItemsEnum _turnONState;
        [SerializeField] private ItemsEnum _engineStarted;

        [SerializeField] private StarterKey _starterKey;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private string _clipKeyTurnedOn;
        [SerializeField] private string _clipStartEngine;
        [SerializeField] private string _clipEngineWork;

        [SerializeField] private string _airAlarmFx;

        [SerializeField] private ObjectAxisRotator _airNeedle;
        private float _currentPSIValue;

        private void Awake()
        {
            _starterKey.OnKeyInIgnitionPosition += KeyTurnedOn;
            _starterKey.OnKeyOnOffPosition += KeyTurnedOff;
            // _starterKey.OnKeyOnStartEnginePosition += StartedEngine;
            _starterKey.OnStartEngineSuccessfully += StartedEngine;
            _starterKey.OnStartEngineUnsuccessfully += StartingEngine;
            _starterKey.OnStopGrabKeyReleased += StopFX;
        }

        private void OnDestroy()
        {
            _starterKey.OnKeyInIgnitionPosition -= KeyTurnedOn;
            _starterKey.OnKeyOnOffPosition -= KeyTurnedOff;
            // _starterKey.OnKeyOnStartEnginePosition -= StartedEngine;
            _starterKey.OnStartEngineSuccessfully -= StartedEngine;
            _starterKey.OnStartEngineUnsuccessfully -= StartingEngine;
            _starterKey.OnStopGrabKeyReleased -= StopFX;
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        private void StopFX()
        {
            if (!_starterKey.engineWorking)
            {
                _audioService.StopAllFx();
            }
        }

        private void StartedEngine()
        {
            Debug.Log("StartedEngine");
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _engineStarted
            });

            _airNeedle.SetValue(80);

            _audioService.PlayFX(_clipEngineWork);
        }

        private void Update()
        {
           _currentPSIValue = _airNeedle.GetValue();

           if(_currentPSIValue == 65)
            {
                _audioService.StopFx(_airAlarmFx);
            }
        }

        private void StartingEngine()
        {
            Debug.Log("StartingEngine");
            _audioService.PlayFX(_clipStartEngine);
        }

        private void KeyTurnedOn()
        {
            Debug.Log("KeyTurnedOn");
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _turnONState
            });

            _audioService.PlayFX(_clipKeyTurnedOn);
        }

        private void KeyTurnedOff()
        {
            Debug.Log("KeyTurnedOff");
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _turnOffState
            });
            _audioService.StopAllFx();
            _audioService.PlayFX(_clipKeyTurnedOn);
        }
    }
}