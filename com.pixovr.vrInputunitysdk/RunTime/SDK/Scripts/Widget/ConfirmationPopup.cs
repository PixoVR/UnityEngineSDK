using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

namespace PixoVR.Vrinput
{
    public class ConfirmationPopup : MonoBehaviour
    {
        [SerializeField]
        private Button _yesButton;

        [SerializeField]
        private Button _noButton;

        [SerializeField]
        private CanvasGroup _canvasGroup;
        
        [SerializeField]
        private TMP_Text popupHeader;

        private void Start()
        {
            HidePopup();
        }

        public void ShowPopup(Action onYesCallback = null, Action onNoCallback = null, string header = "")
        {
             _canvasGroup.DOFade(1f,1f);
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.interactable = true;

            if (header != string.Empty)
            {
                popupHeader.text = header;
            }

            _yesButton.onClick.AddListener(() =>
            {
                onYesCallback.Invoke();
            });

            _noButton.onClick.AddListener(() =>
            {
                onNoCallback.Invoke();
            });
        }

        public void HidePopup()
        {
            _yesButton.onClick.RemoveAllListeners();
            _noButton.onClick.RemoveAllListeners();
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;
            _canvasGroup.DOFade(0f, 1f);
        }
    }
}
