using _Project.Scripts.InteractableObjects.Truck;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TruckInteractable : InteractableClass
    {
        [SerializeField] private TruckController _truckController;
        [SerializeField] private ParkingBrakeInteractable _parkingBrakeInteractable;
        [SerializeField] private BrakePedalInteractable _brakePedalInteractable;

        public override void Awake()
        {
            base.Awake();
            _brakePedalInteractable._pedal.PedalPressed += Brake;
        }

        public override void TurnOnOffState(bool state)
        {
            if (state)
            {
           //     if ((_parkingBrakeInteractable.IsBroken && _parkingBrakeInteractable.IsPressed) 
           //         || !_parkingBrakeInteractable.IsPressed)
                {
                    _truckController.Move(5f, 2);
                }
            }
            else
            {
                _truckController.Brake(1);
            }
        }
        
        private void Brake()
        {
            if(!_brakePedalInteractable.IsBroken)
                _truckController.Brake(1);
        }
        
        private void OnEnable()
        {
            _brakePedalInteractable._pedal.PedalReleased += Brake;
        }
        
        private void OnDisable()
        {
            _brakePedalInteractable._pedal.PedalReleased -= Brake;
        }
        
        private void OnDestroy()
        {
            _brakePedalInteractable._pedal.PedalReleased -= Brake;
        }
    }
}