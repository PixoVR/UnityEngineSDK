using System.Collections;
using System.Collections.Generic;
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

        private void Awake()
        {
            _starterKey.OnKeyInIgnitionPosition += KeyturnedOn;
            _starterKey.OnKeyOnOffPosition += KeyTurnedOff;
            _starterKey.OnKeyOnStartEnginePosition += StartedEngine;
        }

        private void OnDestroy()
        {
            _starterKey.OnKeyInIgnitionPosition -= KeyturnedOn;
            _starterKey.OnKeyOnOffPosition -= KeyTurnedOff;
            _starterKey.OnKeyOnStartEnginePosition -= StartedEngine;
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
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

        private void KeyturnedOn()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _turnONState
            });
            
            _audioService.PlayFX(_clipKeyTurnedOn);
        }

        private void KeyTurnedOff()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _turnOffState
            });
            
            _audioService.PlayFX(_clipKeyTurnedOn);
        }
    }
}