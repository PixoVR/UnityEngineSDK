using System;
using System.Collections.Generic;
using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class LeverTurnSignalInteractable : InteractableClass
    {
        [SerializeField] private TurnSignal _turnSignal;
        public List<LeverStates> leverStates;
        [SerializeField] private StepManager _stepManager;
        [SerializeField] private string clipTurnSignal;
        [SerializeField] private string clipAlreadyInspected;
        [SerializeField] private AudioService audioService;
        [SerializeField] private Grabbable grabable;

        private void Awake()
        {
            _turnSignal.HandleOnDown += TurnSignalOnHandleOnDown;
            _turnSignal.HandleOnBack += TurnSignalOnHandleOnToward;
            _turnSignal.HandleOnUp += TurnSignalOnHandleOnUp;
            _turnSignal.HandleOnForward += TurnSignalOnHandleOnForward;
            _turnSignal.HandleOnDefault += TurnSignalOnHandleOnDefault;
        }

        private void Start()
        {
            audioService = ServiceLocator.Resolve<AudioService>();
        }

        private void OnDestroy()
        {
            _turnSignal.HandleOnDown -= TurnSignalOnHandleOnDown;
            _turnSignal.HandleOnBack -= TurnSignalOnHandleOnToward;
            _turnSignal.HandleOnUp -= TurnSignalOnHandleOnUp;
            _turnSignal.HandleOnForward -= TurnSignalOnHandleOnForward;
            _turnSignal.HandleOnDefault -= TurnSignalOnHandleOnDefault;
        }

        private void TurnSignalOnHandleOnDefault()
        {
            ActivateState(LeverTurnSignalStates.NONE);
            audioService.StopAllFx();
        }

        public override void SetDefaultState()
        {
            _turnSignal.HandleOnDefault -= TurnSignalOnHandleOnDefault;
            _turnSignal.ResetRotation();
            var state = LeverTurnSignalStates.NONE;
            foreach (var leverState in leverStates)
            {
                bool setItemState = leverState.LeverState == state;

                foreach (var item in leverState.Items)
                {
                    _stepManager.GetGameObjectByID(item).Interactive(setItemState);
                }
            }

            _turnSignal.HandleOnDefault += TurnSignalOnHandleOnDefault;
        }

        private void TurnSignalOnHandleOnDown()
        {
            ActivateState(LeverTurnSignalStates.DOWN);
            audioService.StopPlaying();
            audioService.PlayFX(clipTurnSignal);
        }

        private void TurnSignalOnHandleOnForward()
        {
            ActivateState(LeverTurnSignalStates.FORWARD);
            audioService.StopPlaying();
        }

        private void TurnSignalOnHandleOnUp()
        {
            ActivateState(LeverTurnSignalStates.UP);
            audioService.StopPlaying();
            audioService.PlayFX(clipTurnSignal);
        }

        private void TurnSignalOnHandleOnToward()
        {
            ActivateState(LeverTurnSignalStates.TOWARD);
            audioService.StopPlaying();
        }

        public void ActivateState(LeverTurnSignalStates state)
        {
            bool isComplete = false;

            foreach (var leverState in leverStates)
            {
                bool setItemState = leverState.LeverState == state;

                foreach (var item in leverState.Items)
                {
                    _stepManager.GetGameObjectByID(item).Interactive(setItemState);
                    if (setItemState && !isComplete)
                    {
                        isComplete = _stepManager.GetGameObjectByID(item).isInspected;
                    }
                }

                if (setItemState)
                {
                    if (!isComplete)
                    {
                        EventBetter.Raise(new TriggeredItemEvent()
                        {
                            item = leverState.LeverItem
                        });
                    }
                    else
                    {
                        EventBetter.Raise(new TriggeredItemEvent()
                        {
                            item = ItemsEnum.ALREADY_INSPECTED
                        });
                        
                        PlayVoiceOver(clipAlreadyInspected);
                    }
                }
            }
        }

        private void PlayVoiceOver(string idVo)
        {
            var voiceOverData = audioService.GetOverOverData(idVo);

            if (!StatesService.GuideModeState.IsModeActive)
            {
                if (voiceOverData.isGuided)
                {
                    audioService.UpdateLastRepeatable(idVo);
                }
                else
                {
                    audioService.PlayRepeatable(idVo);
                }
            }
            else
            {
                EventBetter.Raise(new GuideVoiceOverPlayEvent()
                {
                    VoiceOverName = idVo
                });

                audioService.PlayRepeatable(idVo);
            }
        }
        
        public override void Interactive(bool state)
        {
            IsActive = state;
            grabable.enabled = state;
            if (!state)
            {
                _turnSignal.SetInteractive(false);
            }
        }
    }

    [Serializable]
    public enum LeverTurnSignalStates
    {
        NONE = 0,
        DOWN = 1,
        UP = 2,
        FORWARD = 3,
        TOWARD = 4
    }

    [Serializable]
    public struct LeverStates
    {
        public LeverTurnSignalStates LeverState;
        public ItemsEnum LeverItem;
        public ItemsEnum[] Items;
    }
}