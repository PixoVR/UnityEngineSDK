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

        [ContextMenu("Get Item by num")]
        private void GetItemByNumber()
        {
            ItemId = (ItemsEnum)itemSeek;
            iDis = (int)ItemId;
        }

        private void GetItemByNumber(int num)
        {
            itemSeek = num;
            GetItemByNumber();
        }
        /* public  void OnValidate()
         {
             iDis = (int)ItemId;
             Debug.Log("onvalidate "+ItemId);
         }*/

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
                Register(ItemId,interactableClassItem);
            }

            foreach (var item in interactableClassItem.StepsId)
            {
                //if (((int)item >= 0) && (item != ItemId))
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