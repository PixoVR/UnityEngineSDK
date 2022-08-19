using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

namespace PicoVR.Event
{
    public class ItemOnClick : MonoBehaviour
    {
        private ItemsEnum _item;
        private void Awake()
        {
        }

        private void OnDisable()
        {
            _item = GetComponent<RegisterItem>()._item;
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
