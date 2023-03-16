using PixoVR.Event;
using UnityEngine;


namespace PixoVR.Vrinput
{
    public class LaserToolController : InteractableClass
    {
        [SerializeField] private PointerSwitcher _pointerSwitcher;
        
        [SerializeField] private PointerFingerBender _pointerFingerBender;

        
        public override void Interactive(bool state)
        {
            IsActive = state;

            ActivateDeactivateLaser(state);
        }
        
        private void ActivateDeactivateLaser(bool state)
        {
            // if (state)
            // {
            //     _pointerSwitcher.EnablePointer();
            // }
            // else
            // {
            //     _pointerSwitcher.DisablePointer();
            // }
        }
    }
}
