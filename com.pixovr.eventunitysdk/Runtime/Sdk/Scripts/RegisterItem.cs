using System;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
    public class RegisterItem : MonoBehaviour
    {
        [FormerlySerializedAs("itemId")] public ItemsEnum ItemId;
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
            interactableClassItem.ItemId = ItemId;
            Register(ItemId);
            foreach (var item in interactableClassItem.StepsId)
            {
                if (((int)item >= 0) && (item != ItemId))
                {
                    Register(item);
                }
            }
        }

        private void Register(ItemsEnum itemId)
        {
            Debug.Log("ItemInformation ", this);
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