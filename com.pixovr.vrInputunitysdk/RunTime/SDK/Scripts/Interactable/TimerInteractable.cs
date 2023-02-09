using System;
using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.InteractableObjects.PanelTiming;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TimerInteractable : InteractableClass
    {
        [SerializeField] private PanelTimer _panelTimer;
        [SerializeField] private ItemsEnum _timerStoped;        
        [SerializeField] private CanvasGroup _canvasGroup;
        public override void Interactive(bool state)
        {
            _panelTimer.StopTimer();
            _panelTimer.Clean();
            IsActive = state;
            _canvasGroup.alpha = state ? 1 : 0;
            _canvasGroup.blocksRaycasts = state;
            _canvasGroup.interactable = state;
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
                _panelTimer.StopTimer();
                _panelTimer.Clean();
                if (state)
                {
                    _panelTimer.StartTimer(60, OnComplete);
                }
            }
            else
            {
                _panelTimer.StopTimer();
                _panelTimer.Clean();
            }
        }

        public void StopTimer()
        {
            _panelTimer.StopTimer();
        }

        private void OnComplete()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _timerStoped
            });
            _panelTimer.StopTimer();
        }
    }
}
