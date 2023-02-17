using System;
using System.Collections;
using UnityEngine;
namespace PixoVR.Event
{
    //TODO Rewrite this to correct behaviour, use right functions for this logic
    public class ScoreUI : InteractableClass
    {
        [Space]
        [SerializeField] private CanvasGroup canvasGroup;

        public event Action WindowInteracted;
        public event Action WindowTurnOn;

        public override void Interactive(bool isInteractive)
        {
            if (isInteractive)
            {
                WindowInteracted?.Invoke();
            }

            IsActive = isInteractive;
            canvasGroup.alpha = isInteractive ? 1 : 0;
            canvasGroup.blocksRaycasts = isInteractive;
            canvasGroup.interactable = isInteractive;
        }

        public override void TurnOnOffState(bool isTurnOn)
        {
            if (isTurnOn)
            {
                WindowTurnOn?.Invoke();
            }
        }
    }
}
