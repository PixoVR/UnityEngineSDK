using TMPro;
using UnityEngine;

namespace PixoVR.Vrinput.VrInput_Unity_Sdk.RunTime.SDK.Scripts.Buttons
{
    public class ButtonUIPresenter : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        
        private const string PRESSED_STATE = "IN";
        private const string UNPRESSED_STATE = "OUT";

        public void SetState(bool isPressed)
        {
            if (isPressed)
                _text.text = PRESSED_STATE;
            else
                _text.text = UNPRESSED_STATE;
        }

        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }

        public void SetText(string text)
        {
            _text.text = text;
        }
    }
}