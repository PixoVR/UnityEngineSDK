using System;
using System.Collections;
using UnityEngine;
namespace PixoVR.Event
{
    public class ScoreUI : InteractableClass
    {
        [Space] 
        [SerializeField] private CanvasGroup canvasGroup;
        public event Action OnWindowActivate;
        public event Action OnWindowRecalculation;

        public override void Interactive(bool state)
        {
            if (state)
            {
                OnWindowActivate?.Invoke();
            }

            IsActive = state;
            canvasGroup.alpha = state ? 1 : 0;
            canvasGroup.blocksRaycasts = state;
            canvasGroup.interactable = state;
        }

        IEnumerator InvokeEvent()
        {
            yield return new WaitForSeconds(0.5f);
            OnWindowRecalculation?.Invoke();
        }


        public override void TurnOnOffState(bool turnOn)
        {
            if (turnOn)
            {
                StartCoroutine(InvokeEvent());
            }
        }
    }
}
