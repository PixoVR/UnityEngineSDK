using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public interface IStep
    {
        public void StartStep(FunctionStruct functionStruct);
    }
}
