using System;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
    public class RegisterItem : MonoBehaviour
    {
        [FormerlySerializedAs("itemId")] public ItemsEnum ItemId;
        [SerializeField] private int iDis;
        [SerializeField] private InteractableClass interactableClassItem;

        [SerializeField] public int itemSeek;
        [SerializeField] public bool setbyNum;

        private void OnValidate()
        {
            if (setbyNum)
            {
                setbyNum = false;
                
                ItemId = (ItemsEnum)itemSeek;
            }

            iDis = (int)ItemId;
        }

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
            if (ItemId >= 0)
            {
                Register(ItemId);
            }

            foreach (var item in interactableClassItem.StepsId)
            {
                //if (((int)item >= 0) && (item != ItemId))
                    if (item != ItemId)
                {
                    Register(item);
                }
            }
        }

        private void Register(ItemsEnum itemId)
        {
            if ((int)itemId==12)
            {
                ;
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