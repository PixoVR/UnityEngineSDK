using System;
using UnityEngine;

namespace Scripts.UI.UIPositioningSystem
{
    public interface IControlPointSignal
    {
        Transform ObserveTransform { get; }
        event Action<IControlPointSignal> OnDeactivate;
    }
}