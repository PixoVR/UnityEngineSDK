using System;
using System.Collections.Generic;
using PixoVR.Event.Attributes;
using UnityEngine;

namespace PixoVR.Event
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/Create Step", fileName = "Step", order = 2)]
    public class StepItemSO : ScriptableObject
    {
        [SerializeField] public string stepID;

        [Space] [SerializeField]
        public List<StepFunction> functionsStep;

        [SerializeField] public bool waitForUserAction;
        [SerializeField] public List<string> nextSteps;
        [SerializeField] public string voiceOverIDWrongAction;
    }
}