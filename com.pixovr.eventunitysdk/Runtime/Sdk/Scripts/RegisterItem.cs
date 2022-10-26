using System;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
    public class RegisterItem : MonoBehaviour
    {
         private ItemsEnum ItemId;
        [SerializeField] private InteractableClass interactableClassItem;

        private void Start()
        {
            if (interactableClassItem == null)
            {
                interactableClassItem = GetComponent<InteractableClass>();
            }

            if (!StepManager.isListen)
            {
                EventBetter.Listen(this, (WaitStepManager msg) => { Register(); });
            }
            else
            {
                Register();
            }
        }

        private void Register()
        {
            ItemId = interactableClassItem.ItemId;
            if (ItemId >= 0)
            {
                Register(ItemId,interactableClassItem);
            }

            foreach (var item in interactableClassItem.StepsId)
            {
                if (item != ItemId)
                {
                    Register(item,interactableClassItem);
                }
            }
        }

        public void Register(ItemsEnum itemId,InteractableClass interactableClassItem)
        {
            if ((int)itemId<0)
            {
                return;
            }
            Debug.Log("ItemInformation X"+(int)itemId +" "+itemId, this);
            EventBetter.Raise(new ItemInformation()
            {
                Item = itemId,
                InteractableClass = interactableClassItem
            });
        }
    }
    
    [Serializable]
    public class ItemInformation
    {
        public ItemsEnum Item;
        public InteractableClass InteractableClass;
    }

    [Serializable]
    public class WaitStepManager
    {
        public bool IsStart;
    }
}