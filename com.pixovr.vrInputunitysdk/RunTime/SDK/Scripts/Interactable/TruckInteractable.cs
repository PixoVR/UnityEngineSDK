using _Project.Scripts.InteractableObjects.Truck;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TruckInteractable : InteractableClass
    {
        [SerializeField] private TruckController _truckController;
        [SerializeField] private ParkingBrakeInteractable _parkingBrakeInteractable;
        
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
    }
}