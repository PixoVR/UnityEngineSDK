using System.Collections;
using System.Collections.Generic;
using Autohand.Demo;
using UnityEngine;

namespace PixoVR.Event
{
    public class CheatListener : MonoBehaviour
    {
        [SerializeField]
        private GameObject debugUI;

        [SerializeField] private InteractableDebug _interactableDebug;

        [SerializeField]
        private XRHandControllerLink leftHandControllerLink;

        [SerializeField]
        private List<CommonButton> _pressedButtons;

        private int counter = 0;
        private bool showDebugUI = false;
        private bool _secondaryButtonPressed = false;
        private bool _primaryButtonPressed = false;
        

        void Update()
        {
            if (showDebugUI) return;
            
            if (leftHandControllerLink.ButtonPressed(CommonButton.secondaryButton) && !_secondaryButtonPressed)
            {
                _secondaryButtonPressed = true;
                CheckCombination(CommonButton.secondaryButton);
            }
            
            if (!leftHandControllerLink.ButtonPressed(CommonButton.secondaryButton) && _secondaryButtonPressed)
            {
                _secondaryButtonPressed = false;
            }
        
            
            if (leftHandControllerLink.ButtonPressed(CommonButton.primaryButton) && !_primaryButtonPressed) 
            {
                _primaryButtonPressed = true;
                CheckCombination(CommonButton.primaryButton);
            }
            if (!leftHandControllerLink.ButtonPressed(CommonButton.primaryButton) && _primaryButtonPressed)
            {
                _primaryButtonPressed = false;
            }
        }

        private void CheckCombination(CommonButton button)
        {
            if (_pressedButtons[counter] == button)
            {
                ++counter;
                if (counter == _pressedButtons.Count)
                {
                    showDebugUI = true;
                    debugUI.SetActive(true);
                    _interactableDebug.CloseDebugUI += () =>
                    {
                        counter = 0;
                        showDebugUI = false;
                        debugUI.SetActive(false);
                    };
                }
            }
            else
            {
                counter = 0;
            }
        }
    }
}
