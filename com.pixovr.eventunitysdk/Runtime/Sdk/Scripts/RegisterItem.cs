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
        private InteractableClass interactableClassItem;

        private void Start()
        {
            if (interactableClassItem == null)
            {
                interactableClassItem=GetComponent<InteractableClass>();
            }
            EventBetter.Raise(new ItemInformation()
            {
                item = itemId, interactableClass = interactableClassItem
            });
        }
    }

    [Serializable]
    public class ItemInformation
    {
        public ItemsEnum item;
        public InteractableClass interactableClass;
    }
}
