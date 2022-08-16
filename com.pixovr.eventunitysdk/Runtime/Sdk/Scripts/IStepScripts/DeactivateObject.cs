using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class DeactivateObject : IStep
    {
        public void StartStep(FunctionStruct functionStruct)
        {
            foreach (var obj in functionStruct.ItemsForDeactivate)
            {
                // obj.dictionaryOfItems
            }
        }
    }
}
