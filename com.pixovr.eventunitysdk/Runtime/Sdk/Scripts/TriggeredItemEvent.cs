using System;
using UnityEngine;

namespace PixoVR.Event
{
    [Serializable]
    public class TriggeredItemEvent
    {
        public ItemsEnum item;
        public bool isCorrect;
        public int variantState;
    }
}