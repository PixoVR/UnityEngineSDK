using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class ButtonWithBackground : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        [SerializeField]
        private Image _backgroundImage;

        public void OnSelect(BaseEventData eventData)
        {
            _backgroundImage.gameObject.SetActive(true);   
        }

        public void OnDeselect(BaseEventData eventData)
        {
            _backgroundImage.gameObject.SetActive(false);
        }
    }
}
