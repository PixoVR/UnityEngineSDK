using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PixoVR.Login
{
    public class ControllKeys : MonoBehaviour, IPointerDownHandler
    {
        //[SerializeField]
        // private KeyboardController keyboardController;
        private const float doubleClickTime = 0.5f;
        private static GameObject lastPointerObject = null;

        public void OnPointerDown(PointerEventData eventData)
        {
            float timeSinceLastClick = Time.unscaledTime - eventData.clickTime;
            bool bSameObjectClicked = lastPointerObject == eventData.pointerCurrentRaycast.gameObject;

            if (timeSinceLastClick < doubleClickTime && bSameObjectClicked)
            {
                KeyboardController.capsShifted = true;
            }
            else
            {
                KeyboardController.capsShifted = false;
            }

            lastPointerObject = eventData.pointerCurrentRaycast.gameObject;
        }
        public void OnShift()
        {
            KeyboardController.Shifted = !KeyboardController.Shifted;
            if (KeyboardController.capsShifted)
            {
                KeyboardController.Shifted = true;
            }
            // KeyboardController.capsShifted = false;
        }
        public void OnEnter()
        {

        }
        public void OnBackSpace()
        {
            KeyboardController.Back();
        }
    }
}