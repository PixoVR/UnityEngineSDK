using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class StepSkipper : InteractableClass
    {
        [SerializeField] private Button _skipButton;
        
        private void OnEnable()
        {
            _skipButton.onClick.AddListener(OnSkipClic);
        }

        private void OnSkipClic()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemsEnum.SKIP_STEP
            });
        }

        private void OnDisable()
        {
            _skipButton.onClick.RemoveListener(OnSkipClic);
        }

    }
}
