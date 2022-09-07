using System;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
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
                interactableClassItem = GetComponent<InteractableClass>();
            }

            if (!StepManager.isListen)
            {
                EventBetter.Listen(this, (WaitStepManager msg) =>
                {
                    Register();
                });
            }
            else
            {
                Register();
            }

        }
        private void Register()
        {
            interactableClassItem.ItemId = itemId;
            Register(itemId);
            foreach (var item in interactableClassItem.stepsId)
            {
                if (((int)item >= 0)&&(item!=itemId))
                {
                    Register(item);
                }
            }
        }

        private void Register(ItemsEnum itemId)
        {
            Debug.Log("ItemInformation " ,this);
            EventBetter.Raise(new ItemInformation()
            {
                item = itemId,
                interactableClass = interactableClassItem
            });
        }
    }



    [Serializable]
    public class ItemInformation
    {
        public ItemsEnum item;
        public InteractableClass interactableClass;
    }
    [Serializable]
    public class WaitStepManager
    {
        public bool isStart;
    }
}
