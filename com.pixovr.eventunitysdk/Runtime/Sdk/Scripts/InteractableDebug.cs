using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixoVR.Event
{
    public class InteractableDebug : MonoBehaviour
    {
        
        
        [SerializeField] private Toggle _isActive;
        [SerializeField] private Toggle _isBroken;
        [SerializeField] private Toggle _isInspected;
        [SerializeField] private Button _applyButton;
        [SerializeField] private Button _activateButton;
        [SerializeField] private Button _deactivateButton;
        [SerializeField] private Button _highlightOnButton;
        [SerializeField] private Button _highlightOffButton;
        [SerializeField] private Button _turnOnButton;
        [SerializeField] private Button _turnOffButton;
        [SerializeField] private Dropdown _dropdown;
        
        private bool isActive;
        private bool isBroken;
        private bool isInspected;
        private StepManager _stepManager;

        private Dictionary<ItemsEnum, InteractableClass> _ItemsDictionary;

        void Start()
        {
            _stepManager = ServiceLocator.Resolve<StepManager>();
            StartCoroutine(StartInit());
            _applyButton.onClick.AddListener(ApplyChanges);
            
            _activateButton.onClick.AddListener(ActivateObject);
            _deactivateButton.onClick.AddListener(DeactivateObject);
            
            _highlightOnButton.onClick.AddListener(HighlightOnObject);
            _highlightOffButton.onClick.AddListener(HighlightOffObject);
            
            _turnOnButton.onClick.AddListener(TurnOnObject);
            _turnOffButton.onClick.AddListener(TurnOffObject);
        }

        private void TurnOffObject()
        {
            var item = _stepManager.GetGameObjectByID(ItemsEnum.GAME_MENU);
            item.TurnOnOffState(false);
        }

        private void TurnOnObject()
        {
            var item = _stepManager.GetGameObjectByID(ItemsEnum.GAME_MENU);
            item.TurnOnOffState(true);
        }

        private void HighlightOffObject()
        {
            var item = _stepManager.GetGameObjectByID(ItemsEnum.GAME_MENU);
            item.Highlight(false);
        }

        private void HighlightOnObject()
        {
            var item = _stepManager.GetGameObjectByID(ItemsEnum.GAME_MENU);
            item.Highlight(true);
        }

        public void InitDebugUI()
        {
            _ItemsDictionary = _stepManager.GetDictionary();
            _dropdown.options.Clear();

            foreach (var item in _ItemsDictionary)
            {
                var itemName = item.Key.ToString();
                var option = new Dropdown.OptionData(itemName, null);
                _dropdown.options.Add(option);
            }
        }

        public void ApplyChanges()
        {
            var item = _stepManager.GetGameObjectByID(ItemsEnum.GAME_MENU);
            item.IsActive = _isActive.isOn;
            item.IsBroken = _isBroken.isOn;
            item.isInspected = _isInspected.isOn;
        }

        private void ActivateObject()
        {
            var item = _stepManager.GetGameObjectByID(ItemsEnum.GAME_MENU);
            item.Active(true);
        }
        
        private void DeactivateObject()
        {
            var item = _stepManager.GetGameObjectByID(ItemsEnum.GAME_MENU);
            item.Active(false);
        }

        IEnumerator StartInit()
        {
            yield return new WaitForSeconds(2f);
            InitDebugUI();
        }
    }
}
