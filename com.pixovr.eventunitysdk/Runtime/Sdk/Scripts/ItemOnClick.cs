using System;
using PixoVR.Core;
using UnityEngine;

namespace PicoVR.Event
{
    public class ItemOnClick : MonoBehaviour
    {
        private ItemsEnum _item;

        private void OnDisable()
        {
            _item = GetComponent<RegisterItem>().itemId;
            EventBetter.Raise(new ClickItemEvent()
            {
                item = _item
            });

        }
    }
    
    [Serializable]
    public class ClickItemEvent
    {
        public ItemsEnum item;
    }
}
