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
        [SerializeField] private string clipKeyTurnedOn;
        [SerializeField] private string clipStartEngine;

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
            }
        }

        private void KeyturnedOn()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _turnONState
            });
        }

        private void KeyTurnedOff()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _turnOffState
            });
        }
    }
}