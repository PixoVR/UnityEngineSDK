using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixoVR.Vrinpit.Widget
{
    public class VariantDialog : MonoBehaviour
    {
        [SerializeField] private Toggle yesButton;
        [SerializeField] private Toggle noButton;
        [SerializeField] private TMP_Text yesText;
        [SerializeField] private TMP_Text noText;
        [SerializeField] protected TMP_Text titleText;
        [SerializeField] protected TMP_Text infoText;
        [SerializeField] private TMP_Text singleText;
        [SerializeField] protected Toggle[] buttons;
        private Color32 normal = new Color32(230, 144, 18, 255);//orange
        private Color32 selected = new Color32(149, 205, 6, 255);//green

        private Color32 normalCurrent = new Color32(230, 100, 18, 255);//orange
        private Color32 selectedCurrent = new Color32(112, 156, 0, 255);//green
        private UnityEvent onYesClick = new UnityEvent();
        private UnityEvent onNoClick = new UnityEvent();
        [SerializeField]
        bool multiple;
        public Toggle[] Buttons { get => buttons; set => buttons = value; }

        protected void Awake()
        {
         //   ToggleAutoListener buttonYesAutoListener = new ToggleAutoListener(yesButton, OnYesButtonClick);
         //   ToggleAutoListener buttonNoAutoListener = new ToggleAutoListener(noButton, OnNoButtonClick);
         //   buttonYesAutoListener.Subscribe();
         //   buttonNoAutoListener.Subscribe();

            for (int i = 0; i < buttons.Length; i++)
            {
                Toggle btn;
                btn = buttons[i];
                buttons[i].onValueChanged.AddListener((value) => { ColorOnClick(btn, value); });
            }
            if (multiple)
            {
                SetMultyMode();
            }
            
        }

        public void SetMultyMode()//bool isMulty)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                //if (isMulty)
                buttons[i].group = null;
            }
            singleText.text= "(Select a multiple options)";
        }
        protected void ColorOnClick(Toggle _toggle, bool state)
        {
           // Debug.Log("toggle "+_toggle + " " + state);
            ColorBlock cb = _toggle.colors;
            cb.normalColor = ((_toggle.isOn) ? selected : normal);
            cb.selectedColor= ((_toggle.isOn) ? selectedCurrent : normalCurrent);
            cb.highlightedColor = ((_toggle.isOn) ? selected : normal);
            _toggle.colors = cb;
              //  AudioController.Instance.Play(SoundFX.UI_Select);
            return;
         }
        public VariantDialog Title(string locText)
        {
            titleText.text=locText;
            return this;
        }
        public VariantDialog InfoText(string locText)
        {
            infoText.text=locText;
            return this;
        }
        protected void OnYesButtonClick(bool state)
        {
         /*   AudioController.Instance.Play(yesFx);
            onYesClick.SafeInvoke();*/
            Hide();
        }
        protected void OnNoButtonClick(bool state)
        {
          /*  AudioController.Instance.Play(SoundFX.UI_Close);
            onNoClick.SafeInvoke();*/
            Hide();
        }
        public void Hide()
        { 
        }
        public VariantDialog SetupYesNoHandler(UnityEvent onYesClick, UnityEvent onNoClick)
        {

            this.onYesClick = onYesClick;
            this.onNoClick = onNoClick;
            return this;
        }
        public VariantDialog YesText(string locText)
        {
           
            yesText.text=locText;
            return this;
        }
        public VariantDialog NoText(string locText)
        {
            noText.text=locText;
            return this;
        }
        public void CloseDialog()
        {
            OnNoButtonClick(false);
        }
    }
}
