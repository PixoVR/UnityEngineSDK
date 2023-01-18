using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PanelShowInteractable : InteractableClass
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        private void Awake()
        {
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
            }
        }

        public override void Interactive(bool state)
        {
            IsActive = state;
            _canvasGroup.alpha = state ? 1 : 0;
            _canvasGroup.blocksRaycasts = state;
            _canvasGroup.interactable = state;

        }
    }
}
