using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixoVR.UI.Widget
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

        private Color32 normal = new Color32(230, 144, 18, 255);
        private Color32 selected = new Color32(149, 205, 6, 255);
        private Color32 normalCurrent = new Color32(230, 100, 18, 255);
        private Color32 selectedCurrent = new Color32(112, 156, 0, 255);

        private UnityEvent onYesClick = new UnityEvent();
        private UnityEvent onNoClick = new UnityEvent();

        [SerializeField]
        private bool isMultiple;
        public Toggle[] Buttons { get => buttons; set => buttons = value; }

        protected void Awake()
        {
            foreach (var button in buttons)
            {
                button.onValueChanged.AddListener((value) =>
                {
                    ColorOnClick(button, value);
                });
            }

            if (isMultiple)
            {
                SetMultyMode();
            }
        }

        public void SetMultyMode()
        {
            foreach (var button in buttons)
            {
                button.group = null;
            }

            singleText.text = "(Select a multiple options)";
        }

        protected void ColorOnClick(Toggle _toggle, bool state)
        {
            ColorBlock cb = _toggle.colors;
            cb.normalColor = ((_toggle.isOn) ? selected : normal);
            cb.selectedColor = ((_toggle.isOn) ? selectedCurrent : normalCurrent);
            cb.highlightedColor = ((_toggle.isOn) ? selected : normal);
            _toggle.colors = cb;
        }

        public void ChangeTitle(string locText)
        {
            titleText.text = locText;
        }

        public void ChangeInfoText(string locText)
        {
            infoText.text = locText;
        }

        protected void OnYesButtonClick(bool state)
        {
            
        }
        protected void OnNoButtonClick(bool state)
        {
          
        }

        public VariantDialog SetupYesNoHandler(UnityEvent onYesClick, UnityEvent onNoClick)
        {
            this.onYesClick = onYesClick;
            this.onNoClick = onNoClick;
            return this;
        }

        public void ChangeYesText(string locText)
        {
            yesText.text = locText;
        }

        public void ChangeNoText(string locText)
        {
            noText.text = locText;
        }

        public void CloseDialog()
        {
            OnNoButtonClick(false);
        }
    }
}
