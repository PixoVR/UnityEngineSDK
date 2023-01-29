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
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _item
            });

        }

        public override void Interactive(bool state)
        {
            Debug.Log("Not Sure is this needed");
        }

        public override void Highlight(bool state, bool forceHighlighted)
        {
            Debug.Log("Not Sure is this needed");
        }

        public override void Execute()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = _item
            });
        }
    }
    

    
    
}
