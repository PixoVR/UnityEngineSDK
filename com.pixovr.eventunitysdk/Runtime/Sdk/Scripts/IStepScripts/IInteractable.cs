using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public abstract class IInteractable
    {
        public abstract void Interactive(bool state);
        public abstract void Highlight(bool state);
        public abstract void Execute();
    }
}
