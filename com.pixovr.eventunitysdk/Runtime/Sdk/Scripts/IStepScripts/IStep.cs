using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public interface IStep
    {
        public void StartStep(StepItem stepItem, List<Interactable> interactables = null);
    }
}
