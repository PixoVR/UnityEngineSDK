using System;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class ItemOnClick : InteractableClass
    {
        private ItemsEnum _item;

        private void OnDisable()
        {
          //  _item = GetComponent<RegisterItem>()._itemId;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _item
            });

        }

        public override void Interactive(bool state)
        {
            Debug.Log("Not Sure is this needed");
        }

        public override void Highlight(bool state)
        {
            Debug.Log("Not Sure is this needed");
        }

        public override void Execute()
        {
          //  _item = GetComponent<RegisterItem>()._itemId;
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _item
            });
        }
    }
    
    [Serializable]
    public class TriggeredItemEvent
    {
        public ItemsEnum item;
        public bool isCorrect;
        public int variantState;
    }
    
    
}
