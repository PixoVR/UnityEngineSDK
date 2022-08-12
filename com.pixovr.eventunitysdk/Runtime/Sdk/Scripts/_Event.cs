using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    [System.Serializable]
    public class Event
    {
        public enum Effect
        {
            GrableObject,
            GiveItemToPlayer,
            RemoveItemFromPlayerEquipment,
            GiveExperiencePoints,
            StartDialog,
            EndDialog,
            SpawnObject,
            TeleportPlayer,
            GiveQuest,
            RemoveQuest,
            IncrementActualStatusOfQuest,
            EnableOrDisableAnotherEvent
        }
        
        public string    eventName;
        public bool finished;         //is event finished?
        public bool isPlaying;        //is event playing?
    }
}
