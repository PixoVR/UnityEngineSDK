using System;
using PixoVR.Core;
using UnityEngine;

namespace PicoVR.Event
{
    public class RegisterItem : MonoBehaviour
    {
        [SerializeField] 
        public ItemsEnum itemId;        
        [SerializeField] 
        private Interactable interactableItem;

        private void Awake()
        {
            EventBetter.Raise(new ItemInformation()
            {
                item = itemId, interactable = interactableItem
            });
        }
    }

    [Serializable]
    public class ItemInformation
    {
        public ItemsEnum item;
        public Interactable interactable;
    }
}
