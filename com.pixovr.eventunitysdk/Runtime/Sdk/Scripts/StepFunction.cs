using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace PixoVR.Event
{
    [Serializable]
    public class StepFunction
    {
        [SerializeField] public Function function;

        [Space] [SerializeField] [CustomValueDrawer("DrawValueProperty")]
        public string value;

        
        [Space] [SerializeField] 
        public string [] additionalValues;
        
        [SerializeField] public List<ItemsEnum> itemsForAction; //view, take, highlight, activate
        [SerializeField] public bool waitForDone;
        [ReadOnly] public StepItemSO owner;
        public int GetFunctionId()
        {
            return (int) function;
        }
#if UNITY_EDITOR
        public string DrawValueProperty(string value, GUIContent label)
        {
            return FunctionValueDrawer.Draw(function, value, label, owner);
        }
#endif
    }
}