using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class QuestionIcon : InteractableClass
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button button;
        

        private void OnEnable()
        {
            button.onClick.AddListener(Execute);
           
        }
        
        private void OnDisable()
        {
            button.onClick.RemoveListener(Execute);
           
        }
        
        public override void Interactive(bool state)
        {
            IsActive = state;
            canvasGroup.alpha = state ? 1 : 0;
            canvasGroup.blocksRaycasts = state;
            canvasGroup.interactable = state;
        }
        
        public override void Execute()
        {
            Interactive(false);
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
        }
    }
}
