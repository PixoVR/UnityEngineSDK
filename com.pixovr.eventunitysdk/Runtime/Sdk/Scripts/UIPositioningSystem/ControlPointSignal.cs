using System;
using UnityEngine;

namespace Scripts.UI.UIPositioningSystem
{
    public class ControlPointSignal: IControlPointSignal
    {
        public Transform ObserveTransform { get; private set; }
        public event Action<IControlPointSignal> OnDeactivate;

        public ControlPointSignal(Transform observeTransform)
        {
            ObserveTransform = observeTransform;
        }

        public void InvokeOnDeactivate()
        {
            OnDeactivate?.Invoke(this); 
        }
    }
}