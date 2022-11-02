using System;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class GenerateBreakdown : IStep
    {
        public event Action OnFunctionFinished;
        
        public void StartStep(StepItem stepItem, StepFunction function, List<InteractableClass> interactables = null)
        {
            if (interactables == null) return;
            
            var stringsOfPercent = function.voiceOver.Split(new char[] { '#' });
            bool isOneForAll = stringsOfPercent.Length < interactables.Count;

            if (stringsOfPercent.Length < interactables.Count)
            {
                Debug.Log("You don't have enough parameters, the first one will be used for all!");
            }

            for (int i = 0; i < interactables.Count; i++)
            {
                int percents = isOneForAll ? Int32.Parse(stringsOfPercent[0]) : Int32.Parse(stringsOfPercent[i]);
                interactables[i].GenerateBreakdown(percents);
            }

            FunctionFinished();
        }

        public void FunctionFinished()
        {
            OnFunctionFinished?.Invoke();
            // EventBetter.Raise(new FunctionStatus()
            // {
            //     IsDone = true,
            //     TypeOfFunction = Function.GenerateBreakdown
            // });
        }
    }
}
