using _Project.Scripts.InteractableObjects.Keys;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class StarterKeyInteractable : InteractableClass
    {
        [SerializeField] private StarterKey _starterKey;
        [SerializeField] private ItemsEnum _turnOffState;
        [SerializeField] private ItemsEnum _turnONState;
        [SerializeField] private ItemsEnum _engineStarted;

        [SerializeField] private string _clipKeyTurnedOn;
        [SerializeField] private string _clipStartEngine;
        [SerializeField] private string _clipEngineWork;

        private AudioService _audioService;
        public bool IsEngineWorking => _starterKey.engineWorking;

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

        private void StartedEngine(StartEngineType obj)
        {
            if (obj == StartEngineType.Successfully)
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = _engineStarted
                });
                _audioService.PlayFX(_clipEngineWork);
            }
            else
            {
                _audioService.PlayFX(_clipStartEngine);
            }
        }

        private void StartedEngine()
        {
            Debug.Log("StartedEngine");
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _engineStarted
            });
            _audioService.PlayFX(_clipEngineWork);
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

        public override void Interactive(bool state)
        {
            base.Interactive(state);

            _starterKey.SetInteractive(state);
        }
    }
}