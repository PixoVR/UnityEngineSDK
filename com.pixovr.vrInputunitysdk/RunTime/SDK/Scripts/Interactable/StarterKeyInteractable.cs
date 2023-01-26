using _Project.Scripts.InteractableObjects.Common;
using _Project.Scripts.InteractableObjects.Keys;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using System.Collections;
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

        private int _firstPSIRange = 65;

        private int _psiRange = 80;

        private bool _isExpectedPSIValueReached;

        private void Awake()
        {
            _starterKey.OnKeyInIgnitionPosition += KeyTurnedOn;
            _starterKey.OnKeyOnOffPosition += KeyTurnedOff;
            _starterKey.OnStartEngineSuccessfully += StartedEngine;
            _starterKey.OnStartEngineUnsuccessfully += StartingEngine;
            _starterKey.OnStopGrabKeyReleased += StopFX;
        }

        private void OnDestroy()
        {
            _starterKey.OnKeyInIgnitionPosition -= KeyTurnedOn;
            _starterKey.OnKeyOnOffPosition -= KeyTurnedOff;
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

            _airNeedle.SetValue(_psiRange);

            StartCoroutine(MoveByPSIRanges());

            _audioService.PlayFX(_clipEngineWork);
        }


        //ADD AFTER VALUE ADDING IN ROTATOR
        private void Update()
        {
            return;

           _currentPSIValue = _airNeedle.GetValue();

            if (_isExpectedPSIValueReached) return;

           if(_currentPSIValue == _firstPSIRange)
            {
                _audioService.StopFx(_airAlarmFx);

                _isExpectedPSIValueReached = true;
            }
        }

        //TODO REMOVE AFTER VALUE ADDING IN ROTATOR
        private IEnumerator MoveByPSIRanges()
        {
            yield return new WaitForSeconds(_airNeedle.MaxAnimationTime);

            _audioService.StopFx(_airAlarmFx);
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