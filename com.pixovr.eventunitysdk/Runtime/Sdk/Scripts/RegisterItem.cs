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
            Debug.Log("ItemInformation " + gameObject.name);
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
