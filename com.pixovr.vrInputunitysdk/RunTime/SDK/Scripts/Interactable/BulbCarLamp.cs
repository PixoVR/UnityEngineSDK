using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class BulbCarLamp : InteractableClass
    {
        [SerializeField] protected GameObject[] defaultCorrectModels;
        [SerializeField] protected GameObject[] defaultBrokenModels;

        public override void Interactive(bool state)
        {
            IsActive = state;
            ActivateModel(state);
            TurnOnOffState(state);
        }

        private void ActivateModel(bool state)
        {
            foreach (var model in correctModels)
            {
                model.SetActive(state);
            }

            SetModelsState(state);
        }

        public void SetModelsState(bool state)
        {
            foreach (var model in correctModels)
            {
                model.SetActive(state && !IsBroken);
            }
            
            foreach (var model in brokenModels)
            {
                model.SetActive(state && IsBroken);
            }

            TurnOnVisibleStatus();
        }

        private void TurnOnVisibleStatus()
        {
            foreach (var model in defaultCorrectModels)
            {
                model.SetActive(!IsBroken);
            }
            foreach (var model in defaultBrokenModels)
            {
                model.SetActive(IsBroken);
            }
        }
        
        public override void SetDefaultState()
        {
            IsActive = true;
        }
        
        public override void GenerateBreakdown(int percentBroke)
        {
            IsBroken = Random.Range(0, 100) >= percentBroke;
            TurnOnVisibleStatus();
        }
        
        public override void RepairElement()
        {
            IsBroken = false;
            isInspected = true;
            ActivateModel(true);
        }
        
        public override void TurnOnOffState(bool turnOn)
        {
            
        }
    }
}
