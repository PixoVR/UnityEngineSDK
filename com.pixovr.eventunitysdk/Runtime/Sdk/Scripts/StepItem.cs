using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    [Serializable]
    public class StepItem
    {
        public string stepID;
        [Space] public List<StepFunction> functionsStep;
        public bool waitForUserAction;
        public List<string> nextSteps;
        public string voiceOverIDWrongAction;
    }
}